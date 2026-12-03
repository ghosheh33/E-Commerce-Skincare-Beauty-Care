using System;
using System.Collections.Generic;
using System.IO; 
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting; 
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.AspNetCore.Authorization;
using E_Commerce_Skincare_Beauty_Care.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Policy;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Products
        public async Task<IActionResult> Index(int? pageNumber,string? searchString ,string fillter)
        {
            int pageSize = 15;
            int page = pageNumber ?? 1;

            ViewData["CurrentFilter"] = searchString;

            IQueryable<Product> productsQuery = _context.Products
                .Include(p => p.Catalog)
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchString));
            }
            var productsList = await productsQuery.ToListAsync();

            int totalProducts = productsList.Count;

            ViewData["TotalCount"] = totalProducts;
            ViewData["ShowingFrom"] = totalProducts > 0 ? 1 : 0;
            ViewData["ShowingTo"] = totalProducts;

            var model = await PagedList<Product>.CreateAsync(productsQuery, page, pageSize);

            return View(model);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Catalog)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["CatalogId"] = new SelectList(_context.Catalogs, "Id", "Name");
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
               
                _context.Add(product);
                await _context.SaveChangesAsync();

                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                if (product.MainImage != null)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + product.MainImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.MainImage.CopyToAsync(fileStream);
                    }

                    _context.ProductImages.Add(new ProductImage
                    {
                        ProductId = product.Id,
                        ImageUrl = "/images/products/" + uniqueFileName,
                        IsMainImage = true
                    });
                }

                if (product.SecondaryImages != null && product.SecondaryImages.Count > 0)
                {
                    foreach (var file in product.SecondaryImages)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        _context.ProductImages.Add(new ProductImage
                        {
                            ProductId = product.Id,
                            ImageUrl = "/images/products/" + uniqueFileName,
                            IsMainImage = false
                        });
                    }
                }
               

                await _context.SaveChangesAsync();
                TempData["Success"] = "تم أضافة المنتج بنجاح!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["CatalogId"] = new SelectList(_context.Catalogs, "Id", "Name", product.CatalogId);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Images) 
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            ViewData["CatalogId"] = new SelectList(_context.Catalogs, "Id", "Name", product.CatalogId);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product,string? Url)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
               
                try
                {
                    var existingProduct = await _context.Products
                        .Include(p => p.Images)
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (existingProduct == null) return NotFound();

                    existingProduct.Name = product.Name;
                    existingProduct.Price = product.Price;
                    existingProduct.Description = product.Description;
                    existingProduct.StockQuantity = product.StockQuantity;
                    existingProduct.IsActive = product.IsActive;
                    existingProduct.CatalogId = product.CatalogId;

                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    if (product.MainImage != null)
                    {
                        var oldMainImage = existingProduct.Images.FirstOrDefault(i => i.IsMainImage);
                        if (oldMainImage != null)
                        {
                            _context.ProductImages.Remove(oldMainImage);

                            string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, oldMainImage.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + product.MainImage.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await product.MainImage.CopyToAsync(fileStream);
                        }

                        _context.ProductImages.Add(new ProductImage
                        {
                            ProductId = existingProduct.Id,
                            ImageUrl = "/images/products/" + uniqueFileName,
                            IsMainImage = true
                        });
                    }

                    if (product.SecondaryImages != null && product.SecondaryImages.Count > 0)
                    {
                        foreach (var file in product.SecondaryImages)
                        {
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            _context.ProductImages.Add(new ProductImage
                            {
                                ProductId = existingProduct.Id,
                                ImageUrl = "/images/products/" + uniqueFileName,
                                IsMainImage = false
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تعديل المنتج بنجاح!";
                    if (Url == "Details")
                    {
                        return RedirectToAction("index", "Details", new { id = id });
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    else throw;
                }
            }

            ViewData["CatalogId"] = new SelectList(_context.Catalogs, "Id", "Name", product.CatalogId);
            return View(product);
        }
        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Catalog)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderItems)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // التحقق هل المنتج مرتبط بطلبات سابقة
            if (product.OrderItems != null && product.OrderItems.Any())
            {
                TempData["Error"] = "عذراً، لا يمكن حذف هذا المنتج لأنه مرتبطة بطلبات عملاء سابقة. يمكنك إخفاؤه بدلاً من ذلك.";
                return RedirectToAction(nameof(Index));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم حذف المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }
        private bool ProductExists(int id)
        {
            return (_context.Products?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}