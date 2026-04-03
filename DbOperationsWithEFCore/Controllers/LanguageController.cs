using DbOperationsWithEFCore.DATA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController(AppDbContext _context) : ControllerBase
    {
       

        [HttpGet]
        public async Task<IActionResult> GetAllLanguages()
        {
            var reasult = await _context.Languages.AsNoTracking().ToListAsync();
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
