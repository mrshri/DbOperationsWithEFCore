using DbOperationsWithEFCore.DATA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/language")]
    [ApiController]
    public class LanguageController(AppDbContext _context) : ControllerBase
    {
       

        [HttpGet]
        public async Task<IActionResult> GetAllLanguages()
        {
            //var reasult = await _context.Languages.AsNoTracking().ToListAsync();
            //using Eager Loading
            var reasult = await _context.Languages
                .Include(x => x.Books)
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.Description,
                    books = x.Books.
                    Select(b => new { b.Id, b.Title, b.Description, b.NoOfPages, b.IsActive, b.CreatedOn })
                })
                .ToListAsync();
            return Ok(reasult);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLanguageById(int id)
        {
            var reasult = await _context.Languages.Where(x => x.Id == id).AsNoTracking().FirstOrDefaultAsync();
            return Ok(reasult);
        }
    }
}
