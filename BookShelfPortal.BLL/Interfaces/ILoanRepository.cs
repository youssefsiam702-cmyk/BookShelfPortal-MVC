using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Interfaces
{
    public interface ILoanRepository : IGenericRepository<Loan>
    {
        Task<IEnumerable<Loan>> GetAllAsync(string searchValue);
        Task<IEnumerable<Loan>> GetAllWithDetailsAsync();
        Task<Loan?> GetByIdWithDetailsAsync(int id);
    }
}
