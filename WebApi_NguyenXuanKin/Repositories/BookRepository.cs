using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApi_NguyenXuanKin.Data;
using WebApi_NguyenXuanKin.Models;

namespace WebApi_NguyenXuanKin.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookStoreContext _context;
        private readonly IMapper _mapper;

        public BookRepository(BookStoreContext context ,IMapper mapper) {
            _context = context;
            _mapper= mapper;
        }
        public async Task<int> AddBookAsync(BookModel book)
        {
            var newBook = _mapper.Map<Book>(book);
            await _context.Books!.AddAsync(newBook);
            await _context.SaveChangesAsync();
            return newBook.Id;
        }

        public async Task DeleteBookAsync(int id)
        {
            var delete = await _context.Books!.FindAsync(id);
            if (delete != null)
            {
                _context.Books!.Remove(delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BookModel>> GetAllBooksAsync()
        {
            var books = await _context.Books!.ToListAsync();  
            return _mapper.Map<IEnumerable<BookModel>>(books);

        }

        public async Task<BookModel> GetBookByIdAsync(int id)
        {
            var book = await _context.Books!.FindAsync(id);
            return _mapper.Map<BookModel>(book);
        }

        public async Task UpdateBookAsync(int id, BookModel book)
        {
            if(id== book.Id)
            {
                var updatebook = _mapper.Map<Book>(book);
                _context.Books!.Update(updatebook);
                await _context.SaveChangesAsync();
            }
            
        }
    }
}
