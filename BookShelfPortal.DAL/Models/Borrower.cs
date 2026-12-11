using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace BookShelfPortal.DAL.Models
{
    public class Borrower : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required!")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Membership Date")]
        public DateTime MembershipDate { get; set; }

        // Navigational Property (Many-to-Many with Book through Loan)
        public virtual ICollection<Loan> Loans { get; set; } = new Collection<Loan>();
    }
}
