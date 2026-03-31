using DbOperationsWithEFCore.DATA;
using DbOperationsWithEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController(AppDbContext appDbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var result = await appDbContext.Books.ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            var result = await appDbContext.Books.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetBookByName([FromRoute] string name, [FromQuery] string? description)
        {
            var result = await appDbContext.Books.Where(x => x.Title == name && (string.IsNullOrEmpty(description) || x.Description == description)).ToListAsync();
            return Ok(result);
        }

        [HttpPost("all")]
        public async Task<IActionResult> GetAllBooksByIds([FromBody] List<int> ids)
        {
            var result = await appDbContext.Books.Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.Title, x.Description, x.NoOfPages, x.IsActive, x.CreatedOn }).ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddNewBook([FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest();
            }

            appDbContext.Books.Add(book);
            await appDbContext.SaveChangesAsync();
            return Ok(book);
        }

        // bulk book insert
        [HttpPost("bulk")]
        public async Task<IActionResult> AddNewBooks([FromBody] List<Book> books)
        {
            if (books == null || !books.Any())
            {
                return BadRequest();
            }
            appDbContext.Books.AddRange(books);
            await appDbContext.SaveChangesAsync();
            return Ok(books);
        }
    }
} 
