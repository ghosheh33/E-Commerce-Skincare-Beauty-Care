using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace E_Commerce_Skincare_Beauty_Care.ViewComponents
{
    public class NotificationsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsViewComponent(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                if (user != null)
                {
                    // جلب أحدث 5 إشعارات خاصة بهذا العميل أو الإشعارات العامة
                    var notifications = await _context.Notifications
                        .Where(n =>(n.UserId == user.Id || n.UserId == null)&& n.IsRead==false)
                        .OrderByDescending(n => n.CreatedAt)
                        .Take(5)
                        .ToListAsync();

                    return View(notifications);
                }
            }

            // إرجاع قائمة فارغة إذا لم يكن مسجلاً
            return View(new List<Notification>());
        }
    }
}