using BookShelfPortal.BLL.Models;
using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Interfaces
{
    public interface IBorrowerService
    {
        Task<Result<PaginatedList<Borrower>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize);
        Task<Result<Borrower>> GetByIdAsync(int id);
        Task<Result<Borrower>> CreateAsync(Borrower borrower);
        Task<Result<Borrower>> UpdateAsync(Borrower borrower);
        Task<Result<Borrower>> DeleteAsync(int id);
    }
}
