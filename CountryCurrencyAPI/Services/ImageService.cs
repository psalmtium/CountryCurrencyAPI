using SkiaSharp;
using CountryCurrencyAPI.Models;
using Microsoft.EntityFrameworkCore;
using CountryCurrencyAPI.Data;

namespace CountryCurrencyAPI.Services
{
    public class ImageService
    {
        private readonly AppDbContext _context;
        private const string ImagePath = "cache/summary.png";

        public ImageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task GenerateSummaryImageAsync()
        {
            // Get data
            var metadata = await _context.RefreshMetadata.FirstOrDefaultAsync();
            var topCountries = await _context.Countries
                .Where(c => c.EstimatedGdp != null)
                .OrderByDescending(c => c.EstimatedGdp)
                .Take(5)
                .ToListAsync();

            // Create image
            var width = 800;
            var height = 600;

            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;

            // Background
            canvas.Clear(SKColors.White);

            // Title
            using var titlePaint = new SKPaint
            {
                Color = SKColors.Black,
                TextSize = 32,
                IsAntialias = true,
                Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
            };

            canvas.DrawText("Country Summary Report", 50, 60, titlePaint);

            // Total countries
            using var textPaint = new SKPaint
            {
                Color = SKColors.Black,
                TextSize = 20,
                IsAntialias = true
            };

            var totalText = $"Total Countries: {metadata?.TotalCountries ?? 0}";
            canvas.DrawText(totalText, 50, 120, textPaint);

            var dateText = $"Last Refreshed: {metadata?.LastRefreshedAt:yyyy-MM-dd HH:mm:ss} UTC";
            canvas.DrawText(dateText, 50, 150, textPaint);

            // Top 5 countries
            canvas.DrawText("Top 5 Countries by GDP:", 50, 200, titlePaint);

            var y = 240;
            var rank = 1;
            foreach (var country in topCountries)
            {
                var text = $"{rank}. {country.Name}: ${country.EstimatedGdp:N2}";
                canvas.DrawText(text, 70, y, textPaint);
                y += 40;
                rank++;
            }

            // Save image
            Directory.CreateDirectory("cache");
            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.OpenWrite(ImagePath);
            data.SaveTo(stream);
        }

        public bool ImageExists()
        {
            return File.Exists(ImagePath);
        }

        public byte[] GetImage()
        {
            return File.ReadAllBytes(ImagePath);
        }
    }
}