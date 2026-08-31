using AutoMapper;
using LibraryManagement.Dtos;
using LibraryManagement.Entity;

namespace LibraryManagement.Mapper
{
    public class LibraryProfile : Profile
    {
        public LibraryProfile()
        {
            CreateMap<BookDto, Book>();
            CreateMap<Book, BookDto>();
        }
    }
}