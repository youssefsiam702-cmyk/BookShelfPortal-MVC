using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Interfaces
{
    public interface IBorrowerRepository : IGenericRepository<Borrower>
    {
        Task<IEnumerable<Borrower>> GetAllAsync(string name);
    }
}
