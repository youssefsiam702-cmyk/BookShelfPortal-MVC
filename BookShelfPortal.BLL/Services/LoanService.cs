using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.BLL.Models;
using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Services
{
    public sealed class LoanService : ILoanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoanService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Loan>> CreateAsync(Loan loan)
        {
            await _unitOfWork.Loans.CreateAsync(loan);
            await _unitOfWork.SaveChangesAsync();
            return Result<Loan>.Success(loan);
        }

        public async Task<Result<Loan>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Loans.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Loan>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var loans = string.IsNullOrWhiteSpace(searchValue)
                ? await _unitOfWork.Loans.GetAllWithDetailsAsync()
                : await _unitOfWork.Loans.GetAllAsync(searchValue);

            var paginatedList = PaginatedList<Loan>.Create(loans, pageIndex, pageSize);

            return Result<PaginatedList<Loan>>.Success(paginatedList);
        }

        public async Task<Result<Loan>> GetByIdAsync(int id)
        {
            var loan = await _unitOfWork.Loans.GetByIdWithDetailsAsync(id);
            return loan is null ? Result<Loan>.Failure("Loan is not found.") : Result<Loan>.Success(loan);
        }

        public async Task<Result<Loan>> UpdateAsync(Loan loan)
        {
            _unitOfWork.Loans.Update(loan);
            await _unitOfWork.SaveChangesAsync();
            return Result<Loan>.Success(loan);
        }
    }
}
