using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.DAL.Data;
using BookShelfPortal.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BookShelfPortal.BLL.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Book>> GetAllAsync(string title)
            => await _dbSet.Include(b => b.Author)
                           .Where(b => b.Title.ToUpper().Contains(title.ToUpper()) || b.ISBN.ToUpper().Contains(title.ToUpper()))
                           .ToListAsync();

        public async Task<IEnumerable<Book>> GetAllWithAuthorAsync()
            => await _dbSet.Include(b => b.Author).ToListAsync();

        public async Task<Book?> GetByIdWithAuthorAsync(int id)
            => await _dbSet.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
    }
}
