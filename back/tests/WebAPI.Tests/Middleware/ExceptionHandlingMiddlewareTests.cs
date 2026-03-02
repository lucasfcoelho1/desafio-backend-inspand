using System.Net;
using System.Text;
using System.Text.Json;
using Application.Common.Exceptions;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NSubstitute;
using WebAPI.Middleware;
using Xunit;

namespace WebAPI.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    private static HttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<string> ReadResponseBody(HttpContext context)
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(context.Response.Body);
        return await reader.ReadToEndAsync();
    }

    [Fact]
    public async Task InvokeAsync_WhenValidationException_Returns400WithProblemDetails()
    {
        var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new ValidationException("Validation failed", new[] { new FluentValidation.Results.ValidationFailure("Title", "Title is required") }),
            logger);

        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        context.Response.ContentType.Should().Contain("application/json");

        var body = await ReadResponseBody(context);
        body.Should().Contain("errors");
        body.Should().Contain("Title");
        body.Should().Contain("Title is required");
    }

    [Fact]
    public async Task InvokeAsync_WhenDuplicateBookTitleException_Returns409WithProblemDetails()
    {
        var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new DuplicateBookTitleException(),
            logger);

        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.Conflict);
        context.Response.ContentType.Should().Contain("application/json");

        var body = await ReadResponseBody(context);
        body.Should().Contain("Conflict");
        body.Should().Contain("A book with this title already exists");
    }

    [Fact]
    public async Task InvokeAsync_WhenInvalidOperationException_Returns400WithProblemDetails()
    {
        var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new InvalidOperationException("Invalid operation"),
            logger);

        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        context.Response.ContentType.Should().Contain("application/json");

        var body = await ReadResponseBody(context);
        body.Should().Contain("Invalid operation");
    }

    [Fact]
    public async Task InvokeAsync_WhenGenericException_Returns500WithProblemDetails()
    {
        var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new Exception("Unexpected error"),
            logger);

        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        context.Response.ContentType.Should().Contain("application/json");

        var body = await ReadResponseBody(context);
        body.Should().Contain("An unexpected error occurred");
    }

    [Fact]
    public async Task InvokeAsync_WhenNoException_CallsNextAndReturns200()
    {
        var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
        var nextCalled = false;
        RequestDelegate next = context =>
        {
            nextCalled = true;
            context.Response.StatusCode = 200;
            return Task.CompletedTask;
        };

        var middleware = new ExceptionHandlingMiddleware(next, logger);
        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        nextCalled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(200);
    }
}
