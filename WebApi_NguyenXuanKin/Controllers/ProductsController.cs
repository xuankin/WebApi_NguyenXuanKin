using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_NguyenXuanKin.Repositories;

namespace WebApi_NguyenXuanKin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IBookRepository repo;

        public ProductsController(IBookRepository bookRepository)
        {
            repo = bookRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            try
            {
                var books = await repo.GetAllBooksAsync();
                return Ok(books);
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

           
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var book = await repo.GetBookByIdAsync(id);
                return book == null ? NotFound() : Ok(book);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddBook(Models.BookModel book)
        {
            try
            {
                var bookId = await repo.AddBookAsync(book);
                return CreatedAtAction(nameof(GetById), new { controller = "Products",id= bookId  }, bookId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Models.BookModel book)
        {
            try
            {
                await repo.UpdateBookAsync(id, book);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                await repo.DeleteBookAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
