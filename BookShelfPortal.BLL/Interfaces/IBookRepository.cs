using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Interfaces
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<IEnumerable<Book>> GetAllAsync(string title);
        Task<IEnumerable<Book>> GetAllWithAuthorAsync();
        Task<Book?> GetByIdWithAuthorAsync(int id);
    }
}
