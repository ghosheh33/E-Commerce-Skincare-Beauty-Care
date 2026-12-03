using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Skincare_Beauty_Care.Models
{
    public class SiteSettings
    {
        public int Id { get; set; }

        // =========================
        // General
        // =========================

        [Required]
        [MaxLength(100)]
        public string SiteName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? SiteLogo { get; set; }
        [MaxLength(500)]
        public string? Favicon { get; set; }

        
        public int? MianProduct { get; set; }

        [MaxLength(250)]
        public string? Location { get; set; }

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "JD";


        // =========================
        // Contact
        // =========================

        [Phone]
        [MaxLength(30)]
        public string? SupportPhone { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string? SupportEmail { get; set; }


        // =========================
        // Tax & Shipping
        // =========================

        [Precision(5, 2)]
        [Range(0, 100)]
        public decimal Tax { get; set; }

        [Precision(18, 2)]
        [Range(0, double.MaxValue)]
        public decimal FreeShippingMinimum { get; set; }

        [Precision(18, 2)]
        [Range(0, double.MaxValue)]
        public decimal ShippingFee { get; set; }

        [Precision(18, 2)]
        [Range(0, double.MaxValue)]
        public decimal MinimumOrderAmount { get; set; }


        // =========================
        // Social Media
        // =========================

        [Url]
        [MaxLength(500)]
        public string? Instagram { get; set; }

        [Url]
        [MaxLength(500)]
        public string? Facebook { get; set; }

        [Url]
        [MaxLength(500)]
        public string? Tiktok { get; set; }

        [Url]
        [MaxLength(500)]
        public string? Youtube { get; set; }


        // =========================
        // Pages
        // =========================

        public string? PrivacyPolicy { get; set; }

        public string? TermsAndConditions { get; set; }

        public string? AboutUs { get; set; }

        public string? ShippingPolicy { get; set; }

        public string? ReturnPolicy { get; set; }


        // =========================
        // SEO
        // =========================

        [MaxLength(70)]
        public string? MetaTitle { get; set; }

        [MaxLength(160)]
        public string? MetaDescription { get; set; }

        [MaxLength(70)]
        public string? OgTitle { get; set; }

        [MaxLength(200)]
        public string? OgDescription { get; set; }

        [Url]
        [MaxLength(500)]
        public string? OgImage { get; set; }

        [MaxLength(70)]
        public string? TwitterTitle { get; set; }

        [MaxLength(200)]
        public string? TwitterDescription { get; set; }

        [Url]
        [MaxLength(500)]
        public string? TwitterImage { get; set; }

        [Url]
        [MaxLength(500)]
        public string? CanonicalUrl { get; set; }

        public bool AllowIndexing { get; set; } = true;

        public bool AllowFollowing { get; set; } = true;


        // =========================
        // Search Engine Verification
        // =========================

        [MaxLength(500)]
        public string? GoogleVerification { get; set; }

        [MaxLength(500)]
        public string? BingVerification { get; set; }


        // =========================
        // Analytics
        // =========================

        [MaxLength(100)]
        public string? GoogleAnalyticsId { get; set; }

        [MaxLength(100)]
        public string? GoogleTagManagerId { get; set; }
    }
}
