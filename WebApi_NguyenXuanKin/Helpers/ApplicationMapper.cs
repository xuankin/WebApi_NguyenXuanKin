using System.Runtime;
using AutoMapper;

namespace WebApi_NguyenXuanKin.Helpers
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<Data.Book, Models.BookModel>().ReverseMap();
        }
    }
}
