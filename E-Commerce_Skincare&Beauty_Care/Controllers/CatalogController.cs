using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Route("categories")]
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /categories
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var catalogs = await _context.Catalogs.Where(x=>x.IsActive)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(catalogs);
        }
    }
}