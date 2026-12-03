using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Skincare_Beauty_Care.Data;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    public class SitemapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SitemapController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("sitemap.xml")]
        public async Task<IActionResult> Index()
        {
            // بناء نص الـ XML
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

            // 1. إضافة الصفحات الثابتة (Static Pages)
            var staticPages = new[]
            {
                new { Url = Url.Action("Index", "Home", null, Request.Scheme), Priority = "1.0", ChangeFreq = "daily" },
                new { Url = Url.Action("About", "Home", null, Request.Scheme), Priority = "0.8", ChangeFreq = "monthly" },
                new { Url = Url.Action("Index", "Store", null, Request.Scheme), Priority = "0.9", ChangeFreq = "daily" },
                new { Url = Url.Action("Index", "Catalog", null, Request.Scheme), Priority = "0.9", ChangeFreq = "weekly" }
            };

            foreach (var page in staticPages)
            {
                sb.AppendLine("  <url>");
                sb.AppendLine($"    <loc>{page.Url}</loc>");
                sb.AppendLine($"    <changefreq>{page.ChangeFreq}</changefreq>");
                sb.AppendLine($"    <priority>{page.Priority}</priority>");
                sb.AppendLine("  </url>");
            }

            // 2. إضافة روابط المنتجات الديناميكية (Dynamic Products)
            // نجلب فقط المنتجات المفعلة أو التي لها كمية
            var products = await _context.Products
                .Select(p => new { p.Id }) 
                .ToListAsync();

            foreach (var product in products)
            {
                var productUrl = Url.Action("Details", "Store", new { id = product.Id }, Request.Scheme);

                sb.AppendLine("  <url>");
                sb.AppendLine($"    <loc>{productUrl}</loc>");
                sb.AppendLine($"    <lastmod>{DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")}</lastmod>");
                sb.AppendLine($"    <changefreq>weekly</changefreq>");
                sb.AppendLine($"    <priority>0.8</priority>");
                sb.AppendLine("  </url>");
            }

            // 3. إضافة روابط الأقسام (Catalogs)
            var catalogs = await _context.Catalogs
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var catalogId in catalogs)
            {
                var catalogUrl = Url.Action("Products", "Catalog", new { id = catalogId }, Request.Scheme);

                sb.AppendLine("  <url>");
                sb.AppendLine($"    <loc>{catalogUrl}</loc>");
                sb.AppendLine($"    <changefreq>weekly</changefreq>");
                sb.AppendLine($"    <priority>0.7</priority>");
                sb.AppendLine("  </url>");
            }

            sb.AppendLine("</urlset>");

            // إرجاع النتيجة كـ ملف XML بدلاً من صفحة HTML
            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }
    }
}