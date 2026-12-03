using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.Models;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SiteSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SiteSettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SiteSettings
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (_context.SiteSettings == null)
            {
                return Problem("Entity set 'ApplicationDbContext.SiteSettings' is null.");
            }

            var siteSetting = await _context.SiteSettings.FirstOrDefaultAsync();

            ViewData["ProductsId"] = new SelectList(_context.Products.Where(x=>x.IsActive), "Id", "Name");

            if (siteSetting == null)
            {
                return NotFound("لم يتم العثور على إعدادات الموقع.");
            }

            return View(siteSetting);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            int id,
            [Bind("Id,SiteName,Location,Currency,SupportPhone,SupportEmail,Tax,FreeShippingMinimum,ShippingFee,MinimumOrderAmount,Instagram,Facebook,Tiktok,Youtube,PrivacyPolicy,TermsAndConditions,AboutUs,ShippingPolicy,ReturnPolicy,MianProduct,MetaTitle,MetaDescription,OgTitle,OgDescription,TwitterTitle,TwitterDescription,CanonicalUrl,AllowIndexing,AllowFollowing,GoogleVerification,BingVerification,GoogleAnalyticsId,GoogleTagManagerId")] SiteSettings siteSettings,
            IFormFile? SiteLogoFile,
            IFormFile? FaviconFile,
            IFormFile? OgImageFile,
            IFormFile? TwitterImageFile,
            [FromServices] IWebHostEnvironment? env)
        {
            if (id != siteSettings.Id)
            {
                return NotFound();
            }

            // جلب الإعدادات القديمة من قاعدة البيانات حتى لا تُمحى أسماء الصور إذا لم يقم المستخدم برفع صورة جديدة
            var existingSettings = await _context.SiteSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (existingSettings == null)
            {
                return NotFound();
            }
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR5555: {error.ErrorMessage}");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    string uploadsFolder = Path.Combine(env.WebRootPath, "images", "settings");

                    // التأكد من وجود مجلد الحفظ
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // --- 1. حفظ صورة الـ Logo ---
                    if (SiteLogoFile != null && SiteLogoFile.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + SiteLogoFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await SiteLogoFile.CopyToAsync(fileStream);
                        }
                        siteSettings.SiteLogo = "/images/settings/" + uniqueFileName; // تحديث المسار
                    }
                    else
                    {
                        // إذا لم يتم رفع ملف جديد، احتفظ بالمسار القديم
                        siteSettings.SiteLogo = existingSettings.SiteLogo;
                    }

                    // --- 2. حفظ صورة الـ Favicon ---
                    if (FaviconFile != null && FaviconFile.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + FaviconFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await FaviconFile.CopyToAsync(fileStream);
                        }
                        siteSettings.Favicon = "/images/settings/" + uniqueFileName;
                    }
                    else
                    {
                        siteSettings.Favicon = existingSettings.Favicon;
                    }

                    // --- 3. حفظ صورة OgImage ---
                    if (OgImageFile != null && OgImageFile.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + OgImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await OgImageFile.CopyToAsync(fileStream);
                        }
                        siteSettings.OgImage = "/images/settings/" + uniqueFileName;
                    }
                    else
                    {
                        siteSettings.OgImage = existingSettings.OgImage;
                    }

                    // --- 4. حفظ صورة TwitterImage ---
                    if (TwitterImageFile != null && TwitterImageFile.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + TwitterImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await TwitterImageFile.CopyToAsync(fileStream);
                        }
                        siteSettings.TwitterImage = "/images/settings/" + uniqueFileName;
                    }
                    else
                    {
                        siteSettings.TwitterImage = existingSettings.TwitterImage;
                    }

                    // تنفيذ التحديث
                    _context.Update(siteSettings);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "تم تحديث إعدادات الموقع بنجاح!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SiteSettingsExists(siteSettings.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(siteSettings);
        }
        private bool SiteSettingsExists(int id)
        {
            return (_context.SiteSettings?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
