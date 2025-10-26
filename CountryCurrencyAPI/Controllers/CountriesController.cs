using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CountryCurrencyAPI.Data;
using CountryCurrencyAPI.Models;
using CountryCurrencyAPI.Services;

namespace CountryCurrencyAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CountryService _countryService;
        private readonly ImageService _imageService;

        public CountriesController(
            AppDbContext context,
            CountryService countryService,
            ImageService imageService)
        {
            _context = context;
            _countryService = countryService;
            _imageService = imageService;
        }

        // POST /countries/refresh
        [HttpPost("refresh")]
        [Produces("application/json")]
        public async Task<IActionResult> RefreshCountries()
        {
            var (success, error) = await _countryService.RefreshCountriesAsync();

            if (!success)
            {
                return StatusCode(503, new
                {
                    error = "External data source unavailable",
                    details = error
                });
            }

            // Generate summary image
            try
            {
                await _imageService.GenerateSummaryImageAsync();
            }
            catch (Exception ex)
            {
                // Log error but don't fail the request
                Console.WriteLine($"Failed to generate image: {ex.Message}");
            }

            var metadata = await _context.RefreshMetadata.FirstOrDefaultAsync();

            return Ok(new
            {
                message = "Countries refreshed successfully",
                total_countries = metadata?.TotalCountries ?? 0,
                last_refreshed_at = metadata?.LastRefreshedAt.ToString("o")
            });
        }

        // GET /countries
        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetCountries(
            [FromQuery] string? region,
            [FromQuery] string? currency,
            [FromQuery] string? sort)
        {
            var query = _context.Countries.AsQueryable();

            // Filter by region
            if (!string.IsNullOrEmpty(region))
            {
                query = query.Where(c => c.Region != null &&
                    c.Region.ToLower() == region.ToLower());
            }

            // Filter by currency
            if (!string.IsNullOrEmpty(currency))
            {
                query = query.Where(c => c.CurrencyCode != null &&
                    c.CurrencyCode.ToLower() == currency.ToLower());
            }

            // Sorting
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {
                    case "gdp_desc":
                        query = query.OrderByDescending(c => c.EstimatedGdp);
                        break;
                    case "gdp_asc":
                        query = query.OrderBy(c => c.EstimatedGdp);
                        break;
                    case "population_desc":
                        query = query.OrderByDescending(c => c.Population);
                        break;
                    case "population_asc":
                        query = query.OrderBy(c => c.Population);
                        break;
                    case "name_asc":
                        query = query.OrderBy(c => c.Name);
                        break;
                    case "name_desc":
                        query = query.OrderByDescending(c => c.Name);
                        break;
                    default:
                        query = query.OrderBy(c => c.Name);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(c => c.Name);
            }

            var countries = await query.ToListAsync();

            return Ok(countries.Select(c => new
            {
                id = c.Id,
                name = c.Name,
                capital = c.Capital,
                region = c.Region,
                population = c.Population,
                currency_code = c.CurrencyCode,
                exchange_rate = c.ExchangeRate,
                estimated_gdp = c.EstimatedGdp,
                flag_url = c.FlagUrl,
                last_refreshed_at = c.LastRefreshedAt.ToString("o")
            }));
        }

        // GET /countries/:name
        [HttpGet("{name}")]
        [Produces("application/json")]
        public async Task<IActionResult> GetCountry(string name)
        {
            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

            if (country == null)
            {
                return NotFound(new { error = "Country not found" });
            }

            return Ok(new
            {
                id = country.Id,
                name = country.Name,
                capital = country.Capital,
                region = country.Region,
                population = country.Population,
                currency_code = country.CurrencyCode,
                exchange_rate = country.ExchangeRate,
                estimated_gdp = country.EstimatedGdp,
                flag_url = country.FlagUrl,
                last_refreshed_at = country.LastRefreshedAt.ToString("o")
            });
        }

        // DELETE /countries/:name
        [HttpDelete("{name}")]
        public async Task<IActionResult> DeleteCountry(string name)
        {
            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

            if (country == null)
            {
                return NotFound(new { error = "Country not found" });
            }

            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET /countries/image
        [HttpGet("image")]
        public IActionResult GetSummaryImage()
        {
            if (!_imageService.ImageExists())
            {
                return NotFound(new { error = "Summary image not found" });
            }

            var imageBytes = _imageService.GetImage();
            return File(imageBytes, "image/png");
        }
    }
}