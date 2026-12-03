

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using E_Commerce_Skincare_Beauty_Care.Models;
using Microsoft.AspNetCore.Authorization;
using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.ViewModels;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Diagnostics;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;


        public AdminController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var last30days = DateTime.Now.AddDays(-30);
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCatalogs= await _context.Catalogs.CountAsync();
            ViewBag.TotalNewOrders = await _context.Orders.Where(x => x.OrderDate >= last30days).CountAsync();
            ViewBag.TotalNewUsers = await _context.Users.Where(x => x.CreatedAt >= last30days).CountAsync();


            ViewBag.TotalRevenue = await _context.Orders
                .Where(o => o.State != "Cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
            ViewBag.TotalNewRevenue = await _context.Orders
               .Where(o => o.State != "Cancelled" && o.OrderDate>=last30days)
               .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Delivery)
                .OrderByDescending(o => o.OrderDate)
                .Take(5) 
                .ToListAsync();

            return View(recentOrders);
        }

        public async Task<IActionResult> users(int? pageNumber,string? searchString)
        {
            int pageSize = 15;
            int page = pageNumber ?? 1;

            IQueryable<ApplicationUser> allUsers =_userManager.Users.AsNoTracking().OrderBy(x=>x.CreatedAt);

            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles.Add(user.Id, roles);
            }
            if (!String.IsNullOrEmpty(searchString))
            {
                allUsers= allUsers.Where(x=>x.Name.Contains(searchString));
            }

            ViewBag.UserRoles = userRoles;
            var model = await PagedList<ApplicationUser>.CreateAsync(allUsers, page, pageSize);

            return View(model);
        }

        // GET: Admin/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ApplicationUser updatedUser)
        {
            if (id != updatedUser.Id)
            {
                return NotFound();
            }

            
            var userInDb = await _userManager.FindByIdAsync(id);
            if (userInDb == null)
            {
                return NotFound();
            }

            userInDb.Name = updatedUser.Name;
            userInDb.Address = updatedUser.Address;
            userInDb.IsActive = updatedUser.IsActive;

            // حفظ التعديلات
            var result = await _userManager.UpdateAsync(userInDb);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(users));
            }

            // في حال وجود أخطاء، قم بعرضها
            foreach (var error in result.Errors)
            {
                TempData["error"] = error;
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(updatedUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = !user.IsActive;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["info"] =user.Name+(user.IsActive?" أصبح نشط": " أصبح غير نشط");
                return RedirectToAction(nameof(users));
            }

            return BadRequest("حدث خطأ أثناء تحديث حالة المستخدم.");
        }

        public async Task<IActionResult> CustomerDetails(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound();

            // جلب الطلبيات
            var orders = await _context.Orders
                .Where(o => o.UserId == id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // جلب الإشعارات المرسلة له
            var notifications = await _context.Notifications
                .Where(n => n.UserId == id)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            // جلب قائمة الرغبات (تأكد من اسم الجدول/الموديل لديك)
            var wishlists = await _context.Wishlists
                .Include(w => w.Product)
                .Where(w => w.UserId == id)
                .ToListAsync();

            // جلب التقييمات التي كتبها
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Where(r => r.UserId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var viewModel = new CustomerProfileViewModel
            {
                User = user,
                Orders = orders,
                Notifications = notifications,
                Wishlists = wishlists,
                Reviews = reviews,
                TotalOrders = orders.Count,
                TotalSpent = orders.Where(o => o.State != "Cancelled").Sum(o => o.TotalAmount)
            };

            return View(viewModel);
        }
    }
}