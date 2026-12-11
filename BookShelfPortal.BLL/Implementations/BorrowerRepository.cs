using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.DAL.Data;
using BookShelfPortal.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BookShelfPortal.BLL.Implementations
{
    public class BorrowerRepository : GenericRepository<Borrower>, IBorrowerRepository
    {
        public BorrowerRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Borrower>> GetAllAsync(string name)
            => await _dbSet.Where(br => br.Name.ToUpper().Contains(name.ToUpper())).ToListAsync();
    }
}
