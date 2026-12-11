using AutoMapper;

namespace BookShelfPortal.Helper
{
    public class LibraryProfile : Profile
    {
        public LibraryProfile()
        {
            CreateMap<Book, BookViewModel>().ReverseMap();
            CreateMap<Loan, LoanViewModel>().ReverseMap();
        }
    }
}
