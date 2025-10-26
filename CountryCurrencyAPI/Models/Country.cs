using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CountryCurrencyAPI.Models
{
    public class Country
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Capital { get; set; }

        public string? Region { get; set; }

        [Required]
        public long Population { get; set; }

        public string? CurrencyCode { get; set; }

        public decimal? ExchangeRate { get; set; }

        public decimal? EstimatedGdp { get; set; }

        public string? FlagUrl { get; set; }

        public DateTime LastRefreshedAt { get; set; }
    }

    public class RefreshMetadata
    {
        [Key]
        public int Id { get; set; }

        public int TotalCountries { get; set; }

        public DateTime LastRefreshedAt { get; set; }
    }
}