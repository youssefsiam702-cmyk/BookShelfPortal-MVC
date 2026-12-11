using System.ComponentModel.DataAnnotations;

namespace BookShelfPortal.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is Required!")]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is Required!")]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }

        [Display(Name = "Author")]
        [Required(ErrorMessage = "Please select an Author!")]
        public int? AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}
