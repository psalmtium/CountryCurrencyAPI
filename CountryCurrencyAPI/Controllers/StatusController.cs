using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CountryCurrencyAPI.Data;

namespace CountryCurrencyAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StatusController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatusController(AppDbContext context)
        {
            _context = context;
        }

        // GET /status
        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetStatus()
        {
            var metadata = await _context.RefreshMetadata.FirstOrDefaultAsync();

            if (metadata == null)
            {
                return Ok(new
                {
                    total_countries = 0,
                    last_refreshed_at = (string)null
                });
            }

            return Ok(new
            {
                total_countries = metadata.TotalCountries,
                last_refreshed_at = metadata.LastRefreshedAt.ToString("o")
            });
        }
    }
}