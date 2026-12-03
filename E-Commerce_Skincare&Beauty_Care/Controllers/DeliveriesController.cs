using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.Models;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    public class DeliveriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeliveriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            return _context.Deliveries != null ?
                View(await _context.Deliveries.OrderBy(x=>x.Name).ToListAsync()) :
                Problem("Entity set 'ApplicationDbContext.Deliveries' is null.");
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,charges,is_active")] Delivery delivery)
        {
            ModelState.Remove("Id");

            if (ModelState.IsValid)
            {
                _context.Add(delivery);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تمت إضافة المنطقة بنجاح.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "تعذرت الإضافة: تأكدي من إدخال اسم المنطقة ورسوم التوصيل بشكل صحيح.";
            return RedirectToAction(nameof(Index));
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,charges,is_active")] Delivery delivery)
        {
            if (id != delivery.Id)
            {
                TempData["Error"] = "حدث خطأ في مطابقة معرّف المنطقة.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(delivery);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تعديل بيانات المنطقة بنجاح.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeliveryExists(delivery.Id))
                    {
                        TempData["Error"] = "المنطقة غير موجودة في النظام.";
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "البيانات المدخلة غير صالحة.";
            return RedirectToAction(nameof(Index));
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Deliveries == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Deliveries' is null.");
            }

            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery != null)
            {
                _context.Deliveries.Remove(delivery);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف المنطقة بنجاح.";
            }
            else
            {
                TempData["Error"] = "لم يتم العثور على المنطقة المطلوب حذفها.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DeliveryExists(int id)
        {
            return (_context.Deliveries?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}