using DbOperationsWithEFCore.DATA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LanguageController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLanguages()
        {
            var reasult = await _context.Languages.ToListAsync();
            return Ok(reasult);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLanguageById(int id)
        {
            var reasult = await _context.Languages.Where(x => x.Id == id).FirstOrDefaultAsync();
            return Ok(reasult);
        }
    }
}
