using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Route("shop")]
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StoreController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("")]
        public async Task<IActionResult> Index(
            string? search,
            int? catalogId,
            string? sort)
        {
            var products = _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Include(p => p.Images)
                .Include(p => p.Catalog)
                .Include(p => p.Reviews)
                .Where(p => p.Catalog.IsActive)
                .AsQueryable();

            // =========================
            // SEARCH
            // =========================
            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                    p.Name.Contains(search) ||
                    p.Description.Contains(search) ||
                    p.Catalog.Name.Contains(search));
            }


            // =========================
            // CATEGORY FILTER
            // =========================
            if (catalogId.HasValue)
            {
                products = products.Where(p =>
                    p.CatalogId == catalogId.Value);
            }


            // =========================
            // SORTING
            // =========================
            products = sort switch
            {
                "price-low" =>
                    products.OrderBy(p => p.Price),

                "price-high" =>
                    products.OrderByDescending(p => p.Price),

                _ =>
                    products.OrderByDescending(p => p.Id)
            };

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                ViewBag.UserWishlist = await _context.Wishlists
                    .Where(w => w.UserId == userId)
                    .Select(w => w.ProductId)
                    .ToListAsync();
            }
            else
            {
                ViewBag.UserWishlist = new List<int>();
            }

            // =========================
            // CATEGORIES
            // =========================
            var catalogs = await _context.Catalogs.Where(x=>x.IsActive)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Catalogs = catalogs;


            // =========================
            // SEARCH SUGGESTIONS
            // =========================

            var productNames = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => p.Name)
                .Distinct()
                .ToListAsync();


            var categoryNames = catalogs
                .Select(c => c.Name)
                .ToList();


            ViewBag.SearchSuggestions = productNames
                .Concat(categoryNames)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            

            // =========================
            // KEEP SELECTED VALUES
            // =========================

            ViewBag.Search = search;
            ViewBag.CatalogId = catalogId;
            ViewBag.Sort = sort;


            return View(await products.ToListAsync());
        }
    }
}