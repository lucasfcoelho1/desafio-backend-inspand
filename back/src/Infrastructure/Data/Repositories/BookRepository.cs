using Domain.Common;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(SqlDbContext context) : base(context) { }

    public async Task<PagedResult<Book>> GetPagedAsync(int page, int pageSize)
    {
        var query = DbSet.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, totalCount);
    }

    public async Task<Book?> GetByTitleAsync(string title)
        => await DbSet.AsNoTracking().FirstOrDefaultAsync(b => b.Title == title);

    public async Task<Book?> GetByTitleExceptAsync(string title, long excludeId)
        => await DbSet.AsNoTracking().FirstOrDefaultAsync(b => b.Title == title && b.Id != excludeId);
}
