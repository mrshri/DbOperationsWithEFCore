using DbOperationsWithEFCore.DATA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.Controllers
{
    [Route("api/Currencies")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurrencyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrencies()
        {
            var result = await _context.Currencies.AsNoTracking().ToListAsync();
            return Ok(result);

        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCurrencyById([FromRoute] int id)
        {

            var result = await _context.Currencies.Where(x => x.Id == id).AsNoTracking().FirstOrDefaultAsync();
            return Ok(result);
        }

        //[HttpGet("{name}")]
        //public async Task<IActionResult> GetCurrencyByName([FromRoute] string name, [FromQuery] string? description)
        //{

        //    var result = await _context.Currencies.FirstOrDefaultAsync(x => x.Title == name
        //    &&(string.IsNullOrEmpty(description) || x.Description == description));
        //    return Ok(result);
        //}
        //get multiple data with same name or description
        [HttpGet("{name}")]
        public async Task<IActionResult> GetCurrencyByName([FromRoute] string name, [FromQuery] string? description)
        {

            var result = await _context.Currencies.Where(x => x.Title == name
            && (string.IsNullOrEmpty(description) || x.Description == description)).AsNoTracking().ToListAsync();
            return Ok(result);
        }
        //select specific columns
        [HttpPost("all")]
        public async Task<IActionResult> GetAllCurrenciesByIds([FromBody] List<int> ids)
        {
            var result = await _context.Currencies.Where(x => ids.Contains(x.Id))
                .Select(x => new {x.Id, x.Title, x.Description }).AsNoTracking().ToListAsync();

            return Ok(result);
        }
        //bulk insert

    }
}
