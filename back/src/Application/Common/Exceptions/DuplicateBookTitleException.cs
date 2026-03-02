namespace Application.Common.Exceptions;

public class DuplicateBookTitleException : Exception
{
    public DuplicateBookTitleException()
        : base("A book with this title already exists.")
    {
    }

    public DuplicateBookTitleException(string message)
        : base(message)
    {
    }
}
