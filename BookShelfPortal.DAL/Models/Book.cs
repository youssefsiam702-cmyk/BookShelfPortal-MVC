using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace BookShelfPortal.DAL.Models
{
    public class Book : BaseEntity
    {
        [Required(ErrorMessage = "Title is Required!")]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is Required!")]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        public string? ImageName { get; set; }

        // Navigational Property (Many-to-One with Author)
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        // Navigational Property (Many-to-Many with Borrower through Loan)
        public virtual ICollection<Loan> Loans { get; set; } = new Collection<Loan>();
    }
}
