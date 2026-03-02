using Domain.Common;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IBookRepository : IRepository<Book>
{
    Task<PagedResult<Book>> GetPagedAsync(int page, int pageSize);
}
