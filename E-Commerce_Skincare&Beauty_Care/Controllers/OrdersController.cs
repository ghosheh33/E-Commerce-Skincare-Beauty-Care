using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.AspNetCore.Authorization;
using E_Commerce_Skincare_Beauty_Care.Models;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string? searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var Orders =await _context.Orders.Include(o => o.User).Include(x=>x.Delivery).OrderByDescending(x => x.OrderDate).ToListAsync();

            if (!String.IsNullOrEmpty(searchString))
            {
                Orders= Orders.Where(x=>x.User.Name.Contains(searchString)|| (x.Id+"").Contains(searchString)).ToList();
            }

            return View(Orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.User).Include(o => o.OrderItems).ThenInclude(x=>x.Product).ThenInclude(x=>x.Images)
                .Include(x=>x.Delivery)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", order.UserId);
            ViewData["GovernorateId"] = new SelectList(_context.Deliveries, "Id", "Name", order.GovernorateId);
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Details", new { id = id });
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", order.UserId);
            ViewData["GovernorateId"] = new SelectList(_context.Deliveries, "Id", "Name", order.GovernorateId);
            return View(order);
        }

       
        private bool OrderExists(int id)
        {
          return (_context.Orders?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateState(int id, string state)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return Json(new { success = false, message = "Order not found" });
            }

            order.State = state;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Status updated successfully" });
        }




    }
}
