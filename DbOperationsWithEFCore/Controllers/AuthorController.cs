using DbOperationsWithEFCore.DATA;
using DbOperationsWithEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/Author")]
    [ApiController]
    public class AuthorController(AppDbContext appDbContext) : ControllerBase
    {
        //get all authors

        [HttpGet]
        public async Task<ActionResult<List<Author>>> GetAllAuthors()
        {
            var authurs = await appDbContext.Authors.ToListAsync();
            return Ok(authurs);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Author>> GetAuthorById([FromRoute] int id)
        {
            var author = await appDbContext.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<Author>> GetAuthorById([FromRoute] string name)
        {
            // var author = await appDbContext.Authors.Where(a => a.Name == name).SingleAsync(); // will return an exception if there is more than one author with the same name, so we can use SingleOrDefault instead of Single
            //var author = await appDbContext.Authors.Where(a => a.Name == name).SingleOrDefaultAsync(); // will return exception if there is more than one author with the same name
            //var author = await appDbContext.Authors.Where(a => a.Name == name).FirstAsync();// will return the first author with the given name, if there are more than one author with the same name, it will return the first one, if there is no author with the given name, it will throw an exception, so we can use FirstOrDefault instead of First
            var author = await appDbContext.Authors.Where(a => a.Name == name).FirstOrDefaultAsync(); // will return the first author with the given name, if there are more than one author with the same name, it will return the first one, if there is no author with the given name, it will return null
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        //add new author
        [HttpPost]
        public async Task<ActionResult> AddAuthor([FromBody] Author model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            var author = await appDbContext.Authors.AddAsync(model);
            await appDbContext.SaveChangesAsync();
            return Ok(author);
        }

        [HttpPost("bulk")]
        public async Task<ActionResult<List<Author>>> AddAuthorsInBulk([FromBody] List<Author> model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            var author = appDbContext.Authors.AddRangeAsync(model);
            await appDbContext.SaveChangesAsync();
            return Ok(model);

        }

        [HttpPost("all")]
        public async Task<ActionResult<List<Author>>> GetAllAuthorsByIds([FromBody] List<int> ids)
        {
            var authors = await appDbContext.Authors.Where(a => ids.Contains(a.Id))
                .Select(a => new { a.Id, a.Name, a.Email }).ToListAsync();
            return Ok(authors);
        }

        //update author details
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAuthor([FromRoute]int id,[FromBody] Author model)
        {
            var author = appDbContext.Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            author.Name = model.Name;
            author.Email = model.Email;
            await appDbContext.SaveChangesAsync();
            return Ok(author);
        }


        //update author details in sigle query
        [HttpPut("")]
        public async Task<ActionResult> UpdateAuthorInSigleQuery( [FromBody] Author model)
        {
           appDbContext.Authors.Update(model);
            await appDbContext.SaveChangesAsync();
            return Ok(model);
        }
        //delete author details

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAuthorById([FromRoute] int id) { 
          //var author  = await appDbContext.Authors.FirstOrDefaultAsync(x=>x.Id == id);
          //  if(author == null)
          //  {
          //      return NotFound();
          //  }

          //  appDbContext.Authors.Remove(author);
          //  await appDbContext.SaveChangesAsync();
          //  return Ok(author);

            var author = new Author { Id = id };
            appDbContext.Authors.Entry(author).State = EntityState.Deleted;
            await appDbContext.SaveChangesAsync();
            return Ok();
        }


        [HttpPatch("{bookId}/assign-author/{authorId}")]
        public async Task<ActionResult> AssignAuthor(int bookId, int authorId)
        {
            var book = await appDbContext.Books.FindAsync(bookId);
            if (book == null)
                return NotFound($"Book with ID {bookId} not found.");

            var authorExists = await appDbContext.Authors.AnyAsync(a => a.Id == authorId);
            if (!authorExists)
                return BadRequest($"Author with ID {authorId} does not exist.");

            book.AuthorId = authorId;
            await appDbContext.SaveChangesAsync();

            return Ok(new { message = "Author assigned successfully.", bookId, authorId });
        }

        [HttpPatch("assign-author-bulk/{authorId}")]
        public async Task<IActionResult> AssignAuthorBulk(int authorId)
        {
            var authorExists = await appDbContext.Authors.AnyAsync(a => a.Id == authorId);
            if (!authorExists)
                return BadRequest($"Author with ID {authorId} does not exist.");

            var books = await appDbContext.Books.Where(b => b.AuthorId == null).ToListAsync();
            if (!books.Any())
                return Ok("No books with missing AuthorId found.");

            books.ForEach(b => b.AuthorId = authorId);
            await appDbContext.SaveChangesAsync();

            return Ok(new { message = $"Author assigned to {books.Count} books.", authorId });
        }
    }
}
