using WebApi_NguyenXuanKin.Data;
using WebApi_NguyenXuanKin.Models;

namespace WebApi_NguyenXuanKin.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<BookModel>> GetAllBooksAsync();
        Task<BookModel> GetBookByIdAsync(int id);
        Task<int> AddBookAsync(BookModel book);
        Task UpdateBookAsync(int id, BookModel book);
        Task DeleteBookAsync(int id);
    }
}
