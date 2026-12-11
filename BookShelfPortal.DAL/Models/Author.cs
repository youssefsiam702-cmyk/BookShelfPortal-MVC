using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace BookShelfPortal.DAL.Models
{
    public class Author : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required!")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Birth Date")]
        public DateTime BirthDate { get; set; }

        // Navigational Property (One-to-Many with Book)
        public virtual ICollection<Book> Books { get; set; } = new Collection<Book>();
    }
}
