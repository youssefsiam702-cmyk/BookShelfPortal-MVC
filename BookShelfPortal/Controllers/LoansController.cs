using AutoMapper;
using BookShelfPortal.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookShelfPortal.Controllers
{
    public class LoansController : Controller
    {
        private const int PageSize = 10;
        private readonly ILoanService _loanService;
        private readonly IBookService _bookService;
        private readonly IBorrowerService _borrowerService;
        private readonly IMapper _mapper;

        public LoansController(ILoanService loanService, IBookService bookService, IBorrowerService borrowerService, IMapper mapper)
        {
            _loanService = loanService;
            _bookService = bookService;
            _borrowerService = borrowerService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _loanService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            var loans = _mapper.Map<IEnumerable<LoanViewModel>>(result.Data);
            var model = PaginatedList<LoanViewModel>.CreateFromPage(loans, result.Data.TotalCount, pageIndex, PageSize);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new LoanViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoanViewModel loanVM)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(loanVM);
            }

            var loan = _mapper.Map<Loan>(loanVM);
            var result = await _loanService.CreateAsync(loan);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await PopulateDropdownsAsync();
                return View(loanVM);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await LoanControllerHandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await LoanControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, LoanViewModel loanVM)
        {
            if (id != loanVM.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var loan = _mapper.Map<Loan>(loanVM);
                var result = await _loanService.UpdateAsync(loan);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync();
            return View(loanVM);
        }

        public async Task<IActionResult> Delete(int? id)
            => await LoanControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _loanService.DeleteAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var books = (await _bookService.GetAllAsync(null, 1, int.MaxValue)).Data
                        ?? PaginatedList<Book>.Create(Enumerable.Empty<Book>(), 1, 1);
            var borrowers = (await _borrowerService.GetAllAsync(null, 1, int.MaxValue)).Data
                            ?? PaginatedList<Borrower>.Create(Enumerable.Empty<Borrower>(), 1, 1);

            ViewBag.Books = new SelectList(books, "Id", "Title");
            ViewBag.Borrowers = new SelectList(borrowers, "Id", "Name");
        }

        private async Task<IActionResult> LoanControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            if (viewName == nameof(Edit))
                await PopulateDropdownsAsync();

            var result = await _loanService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var loanVM = _mapper.Map<LoanViewModel>(result.Data);

            return View(viewName, loanVM);
        }
    }
}
