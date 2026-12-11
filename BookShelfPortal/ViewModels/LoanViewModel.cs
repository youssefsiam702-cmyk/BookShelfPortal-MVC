using System.ComponentModel.DataAnnotations;

namespace BookShelfPortal.ViewModels
{
    public class LoanViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Book")]
        [Required(ErrorMessage = "Please select a Book!")]
        public int? BookId { get; set; }
        public Book? Book { get; set; }

        [Display(Name = "Borrower")]
        [Required(ErrorMessage = "Please select a Borrower!")]
        public int? BorrowerId { get; set; }
        public Borrower? Borrower { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Loan Date")]
        [Required(ErrorMessage = "Loan Date is Required!")]
        public DateTime LoanDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }
    }
}
