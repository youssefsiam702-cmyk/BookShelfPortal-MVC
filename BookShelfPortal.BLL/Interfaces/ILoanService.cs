using BookShelfPortal.BLL.Models;
using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Interfaces
{
    public interface ILoanService
    {
        Task<Result<PaginatedList<Loan>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize);
        Task<Result<Loan>> GetByIdAsync(int id);
        Task<Result<Loan>> CreateAsync(Loan loan);
        Task<Result<Loan>> UpdateAsync(Loan loan);
        Task<Result<Loan>> DeleteAsync(int id);
    }
}
