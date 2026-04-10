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
            //var result = await appDbContext.Books.AsNoTracking().ToListAsync();

            //fetch data using navigational properties
            //var result =  await appDbContext.Books.Select(x => new
            //{
            //    x.Id,
            //    x.Title,
            //    x.Description,
            //    x.NoOfPages,
            //    x.IsActive,
            //    author = x.Author,
            //    language = x.Language

            //}).AsNoTracking().ToListAsync();

            //Eager Loading
            var result = await appDbContext.Books
                .Include(x=>x.Author)
                .AsNoTracking().ToListAsync();
            return Ok(result);
        }

        [HttpGet("languages")]
        public async Task<IActionResult> GetAllBookLanguages()
        {
            //Explicit Loading
            var book = await appDbContext.Books.AsNoTracking().FirstAsync();
            await appDbContext.Entry(book).Reference(x => x.Author).LoadAsync();
            await appDbContext.Entry(book).Reference(x => x.Language).LoadAsync();
            return Ok(book);

            // for collection method
            // var languages = await appDbContext.Languages.AsNoTracking().ToListAsync();
            // foreach (var language in languages)
            // {
            //     await appDbContext.Entry(language).Collection(x => x.Books).LoadAsync();
            // }
            //return Ok(languages); 

            //Lazy Loading
            //var book = await appDbContext.Books.AsNoTracking().FirstAsync();
            //var author = book.Author;
            //return Ok(author);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            var result = await appDbContext.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return Ok(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetBookByName([FromRoute] string name, [FromQuery] string? description)
        {
            var result = await appDbContext.Books.Where(x => x.Title == name && (string.IsNullOrEmpty(description) || x.Description == description)).AsNoTracking().ToListAsync();
            return Ok(result);
        }

        [HttpPost("all")]
        public async Task<IActionResult> GetAllBooksByIds([FromBody] List<int> ids)
        {
            var result = await appDbContext.Books.Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.Title, x.Description, x.NoOfPages, x.IsActive, x.CreatedOn }).AsNoTracking().ToListAsync();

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

        //update book
        [HttpPut("{bookId}")]
        public async Task<IActionResult> UpdateBook([FromRoute] int bookId, [FromBody] Book book)
        {
            var result = await appDbContext.Books.FirstOrDefaultAsync(x => x.Id == bookId);
            if (result == null)
            {
                return NotFound();
            }

            result.Title = book.Title;
            result.Description = book.Description;

            await appDbContext.SaveChangesAsync();
            return Ok(result);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateBookWithSingleQuery([FromBody] Book book)
        {

            appDbContext.Books.Update(book);
            await appDbContext.SaveChangesAsync();
            return Ok(book);
        }

        [HttpPut("bulk")]
        public async Task<IActionResult> UpdateBookInBulk()
        {

            await appDbContext.Books.Where(x => x.NoOfPages == 100)
                .ExecuteUpdateAsync(x => x.SetProperty(b => b.Description, "Updated Book Description")
           .SetProperty(b => b.Title, p => p.Title + " " + "Updated2"));
            return Ok();
        }

        //delete book
        [HttpDelete("{bookId}")]
        public async Task<IActionResult> DeleteBookById([FromRoute] int bookId)
        {
            //var result = await appDbContext.Books.FirstOrDefaultAsync(x => x.Id == bookId);
            //if (result == null)
            //{
            //    return NotFound();
            //}
            //appDbContext.Books.Remove(result);
            //await appDbContext.SaveChangesAsync();

            //new way of delete
             var book = new Book { Id = bookId };
            appDbContext.Entry(book).State = EntityState.Deleted;
            await appDbContext.SaveChangesAsync();
            return Ok();
        }

        //bulk delete 
        [HttpDelete("bulk")]
        public async Task<IActionResult> DeleteBooksInBulk()
        {
            //deleted all books
            //var books = await appDbContext.Books.ToListAsync();
            //appDbContext.Books.RemoveRange(books);
            //await appDbContext.SaveChangesAsync();

            //delete books after filtering
            // var books = await appDbContext.Books.Where(x => x.Id>25).ToListAsync();
            // appDbContext.RemoveRange(books);
            //var deletedRecord= await appDbContext.SaveChangesAsync();
            //return Ok(deletedRecord);

            var books = await appDbContext.Books.Where(x => x.Id>30).ExecuteDeleteAsync();
            return Ok();
        }

        //take ids from body
        [HttpDelete("all")]
        public async Task<IActionResult> DeleteAllBooksByID([FromBody ] List<int> ids)
        {
            var books = await appDbContext.Books.Where(x => ids.Contains(x.Id)).ToListAsync();
            appDbContext.RemoveRange(books);
            await appDbContext.SaveChangesAsync();
            return Ok();
        }
    }
} 
