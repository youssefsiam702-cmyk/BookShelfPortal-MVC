using BookShelfPortal.BLL.Interfaces;
using BookShelfPortal.BLL.Models;
using BookShelfPortal.DAL.Models;

namespace BookShelfPortal.BLL.Services
{
    public sealed class BorrowerService : IBorrowerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowerService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Borrower>> CreateAsync(Borrower borrower)
        {
            await _unitOfWork.Borrowers.CreateAsync(borrower);
            await _unitOfWork.SaveChangesAsync();
            return Result<Borrower>.Success(borrower);
        }

        public async Task<Result<Borrower>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Borrowers.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Borrower>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var borrowers = string.IsNullOrWhiteSpace(searchValue)
                ? await _unitOfWork.Borrowers.GetAllAsync()
                : await _unitOfWork.Borrowers.GetAllAsync(searchValue);

            var paginatedList = PaginatedList<Borrower>.Create(borrowers, pageIndex, pageSize);

            return Result<PaginatedList<Borrower>>.Success(paginatedList);
        }

        public async Task<Result<Borrower>> GetByIdAsync(int id)
        {
            var borrower = await _unitOfWork.Borrowers.GetAsync(id);
            return borrower is null ? Result<Borrower>.Failure("Borrower is not found.") : Result<Borrower>.Success(borrower);
        }

        public async Task<Result<Borrower>> UpdateAsync(Borrower borrower)
        {
            _unitOfWork.Borrowers.Update(borrower);
            await _unitOfWork.SaveChangesAsync();
            return Result<Borrower>.Success(borrower);
        }
    }
}
