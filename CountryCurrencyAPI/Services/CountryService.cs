using CountryCurrencyAPI.Data;
using CountryCurrencyAPI.DTOs;
using CountryCurrencyAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CountryCurrencyAPI.Services
{
    public class CountryService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;

        public CountryService(HttpClient httpClient, AppDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task<(bool success, string error)> RefreshCountriesAsync()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // Fetch countries
                string countriesResponse;
                try
                {
                    countriesResponse = await _httpClient.GetStringAsync(
                        "https://restcountries.com/v2/all?fields=name,capital,region,population,flag,currencies");
                }
                catch (Exception ex)
                {
                    return (false, $"Could not fetch data from RestCountries API: {ex.Message}");
                }

                List<CountryApiResponse> countries;
                try
                {
                    countries = JsonSerializer.Deserialize<List<CountryApiResponse>>(countriesResponse, options);
                }
                catch (Exception ex)
                {
                    return (false, $"Failed to parse countries data: {ex.Message}");
                }

                if (countries == null || countries.Count == 0)
                {
                    return (false, "No countries data returned from API");
                }

                // Fetch exchange rates
                string ratesResponse;
                try
                {
                    ratesResponse = await _httpClient.GetStringAsync(
                        "https://open.er-api.com/v6/latest/USD");
                }
                catch (Exception ex)
                {
                    return (false, $"Could not fetch data from Exchange Rates API: {ex.Message}");
                }

                ExchangeRateResponse exchangeRates;
                try
                {
                    exchangeRates = JsonSerializer.Deserialize<ExchangeRateResponse>(ratesResponse, options);
                }
                catch (Exception ex)
                {
                    return (false, $"Failed to parse exchange rates: {ex.Message}. Response: {ratesResponse?.Substring(0, Math.Min(200, ratesResponse?.Length ?? 0))}");
                }

                if (exchangeRates?.Rates == null)
                {
                    return (false, "No exchange rates returned from API");
                }

                // Process each country
                var random = new Random();
                var processedCount = 0;

                foreach (var countryData in countries)
                {
                    if (string.IsNullOrEmpty(countryData.Name))
                        continue;

                    // Get first currency or null
                    var currencyCode = countryData.Currencies?.FirstOrDefault()?.Code;

                    // Get exchange rate
                    decimal? exchangeRate = null;
                    if (!string.IsNullOrEmpty(currencyCode) &&
                        exchangeRates.Rates.ContainsKey(currencyCode))
                    {
                        exchangeRate = exchangeRates.Rates[currencyCode];
                    }

                    // Calculate GDP
                    decimal? estimatedGdp = null;
                    if (exchangeRate.HasValue && exchangeRate.Value > 0)
                    {
                        var multiplier = random.Next(1000, 2001);
                        estimatedGdp = (countryData.Population * multiplier) / exchangeRate.Value;
                    }
                    else if (string.IsNullOrEmpty(currencyCode))
                    {
                        estimatedGdp = 0;
                    }

                    // Find existing country (case-insensitive)
                    var existing = await _context.Countries
                        .FirstOrDefaultAsync(c => c.Name.ToLower() == countryData.Name.ToLower());

                    if (existing != null)
                    {
                        // Update existing
                        existing.Capital = countryData.Capital;
                        existing.Region = countryData.Region;
                        existing.Population = countryData.Population;
                        existing.CurrencyCode = currencyCode;
                        existing.ExchangeRate = exchangeRate;
                        existing.EstimatedGdp = estimatedGdp;
                        existing.FlagUrl = countryData.Flag;
                        existing.LastRefreshedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // Insert new
                        var country = new Country
                        {
                            Name = countryData.Name,
                            Capital = countryData.Capital,
                            Region = countryData.Region,
                            Population = countryData.Population,
                            CurrencyCode = currencyCode,
                            ExchangeRate = exchangeRate,
                            EstimatedGdp = estimatedGdp,
                            FlagUrl = countryData.Flag,
                            LastRefreshedAt = DateTime.UtcNow
                        };

                        _context.Countries.Add(country);
                    }

                    processedCount++;
                }

                // Update metadata
                var metadata = await _context.RefreshMetadata.FirstOrDefaultAsync();
                if (metadata == null)
                {
                    metadata = new RefreshMetadata
                    {
                        TotalCountries = processedCount,
                        LastRefreshedAt = DateTime.UtcNow
                    };
                    _context.RefreshMetadata.Add(metadata);
                }
                else
                {
                    metadata.TotalCountries = processedCount;
                    metadata.LastRefreshedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Internal error: {ex.Message}");
            }
        }
    }
}