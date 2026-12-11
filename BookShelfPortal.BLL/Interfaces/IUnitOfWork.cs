namespace BookShelfPortal.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        IAuthorRepository Authors { get; }
        IBookRepository Books { get; }
        IBorrowerRepository Borrowers { get; }
        ILoanRepository Loans { get; }
        Task<int> SaveChangesAsync();
    }
}
