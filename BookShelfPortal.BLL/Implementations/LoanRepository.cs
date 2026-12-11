using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.DAL.Data;
using BookShelfPortal.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BookShelfPortal.BLL.Implementations
{
    public class LoanRepository : GenericRepository<Loan>, ILoanRepository
    {
        public LoanRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Loan>> GetAllAsync(string searchValue)
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .Where(l => l.Book.Title.ToUpper().Contains(searchValue.ToUpper())
                                    || l.Borrower.Name.ToUpper().Contains(searchValue.ToUpper()))
                           .ToListAsync();

        public async Task<IEnumerable<Loan>> GetAllWithDetailsAsync()
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .ToListAsync();

        public async Task<Loan?> GetByIdWithDetailsAsync(int id)
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .FirstOrDefaultAsync(l => l.Id == id);
    }
}
