using Domain.Common;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IBookRepository : IRepository<Book>
{
    Task<PagedResult<Book>> GetPagedAsync(int page, int pageSize);
    Task<Book?> GetByTitleAsync(string title);
    Task<Book?> GetByTitleExceptAsync(string title, long excludeId);
}
