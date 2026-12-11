using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.DAL.Data;
using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Implementations
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
