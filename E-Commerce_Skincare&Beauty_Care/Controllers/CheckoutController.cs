using E_Commerce_Skincare_Beauty_Care.Data;
using E_Commerce_Skincare_Beauty_Care.Extensions;
using E_Commerce_Skincare_Beauty_Care.Models;
using E_Commerce_Skincare_Beauty_Care.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Skincare_Beauty_Care.Controllers
{
    
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // نفس المفتاح المستخدم في CartController
        private const string CartSessionKey = "UserCart";


        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        [HttpGet]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey) ?? new ShoppingCart();


            ViewBag.Deliveries = _context.Deliveries.Where(x=>x.is_active).ToList();

            if (cart.Items == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Url.Action("Index", "Checkout") });

                // أو إذا كنت تستخدم Controller عادي لتسجيل الدخول:
                // return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            ViewBag.TotalAmount = cart.GrandTotal;
            return View(cart);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessOrder(
     string paymentMethod,
     int DeliveryId,
     string firstName,
     string lastName,
     string shippingAddress,
     string phoneNumber)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey);
            if (cart?.Items == null || !cart.Items.Any())
            {
                TempData["Error"] = "سلة المشتريات الخاصة بك فارغة.";
                return RedirectToAction("Index", "Cart");
            }

            // التحقق من صحة منطقة التوصيل
            var deliveryInfo = await _context.Deliveries.FirstOrDefaultAsync(d => d.Id == DeliveryId && d.is_active);
            if (deliveryInfo == null)
            {
                TempData["Error"] = "حدث خطأ: يرجى اختيار منطقة توصيل صالحة من القائمة.";
                return RedirectToAction("Index");
            }

            // حساب الإجمالي النهائي أمنياً في السيرفر
            decimal finalTotalAmount = cart.GrandTotal + deliveryInfo.charges;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var cartItem in cart.Items)
                {
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId);
                    if (product == null)
                    {
                        TempData["Error"] = $"المنتج {cartItem.ProductName} لم يعد متوفراً.";
                        return RedirectToAction("Index", "Cart");
                    }
                    if (cartItem.Quantity > product.StockQuantity)
                    {
                        TempData["Error"] = $"متوفر فقط {product.StockQuantity} من {product.Name}.";
                        return RedirectToAction("Index", "Cart");
                    }

                    product.StockQuantity -= cartItem.Quantity;
                    _context.Products.Update(product);
                }

                string fullName = $"{firstName} {lastName}".Trim();

                var order = new Order
                {
                    UserId = user.Id,
                    TotalAmount = finalTotalAmount,
                    PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? "Credit Card" : paymentMethod,
                    State = "Processing",
                    OrderDate = DateTime.Now,
                    GovernorateId = DeliveryId,

                    // حفظ بيانات الشحن للعميل (تأكد أن هذه الخصائص موجودة في موديل Order لديك، وإذا لم تكن موجودة أضفها!)
                    // Name = fullName,
                    // PhoneNumber = phoneNumber,
                    // Address = shippingAddress,

                    OrderItems = cart.Items.Select(ci => new OrderItem
                    {
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        PriceAtPurchase = ci.Price
                    }).ToList()
                };

                var sendNotification = new Notification
                {
                    UserId= user.Id,
                    Title = "تم استلام طلبك",
                    Message = "شكرا لاختيارك لنا تم استلام طلبك وجاري العمل عليه"
                };

                _context.Orders.Add(order);
                _context.Notifications.Add(sendNotification);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // إفراغ السلة بعد نجاح الطلب
                HttpContext.Session.Remove(CartSessionKey);

                return RedirectToAction("Confirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "حدث خطأ أثناء معالجة طلبك، يرجى المحاولة مرة أخرى.";
                return RedirectToAction("Index", "Cart");
            }
        }
        // =========================================
        // GET: /Checkout/Confirmation/5
        // =========================================
        public async Task<IActionResult> Confirmation(int id)
        {
            var user =
                await _userManager.GetUserAsync(User);


            if (user == null)
            {
                return Challenge();
            }


            var order =
                await _context.Orders

                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(
                        o => o.Id == id &&
                             o.UserId == user.Id);


            if (order == null)
            {
                return NotFound();
            }


            return View(order);
        }



        
        public async Task<IActionResult> Invoice(int id)
        {
            var user =
                await _userManager.GetUserAsync(User);


            if (user == null)
            {
                return Challenge();
            }


            var order =
                await _context.Orders

                    .Include(o => o.OrderItems)

                    .ThenInclude(oi => oi.Product)
                    .Include(x=>x.Delivery)

                    .FirstOrDefaultAsync(
                        o => o.Id == id &&
                             o.UserId == user.Id);


            if (order == null)
            {
                return NotFound();
            }


            return View(order);
        }



        // =========================================
        // GET: /Checkout/MyOrders
        // =========================================
        public async Task<IActionResult> MyOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            ViewBag.UserName = user?.Name ?? "مستخدم";
            ViewBag.UserEmail = user?.Email ?? "";


            var orders =
                await _context.Orders

                    .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.Images)
                    .Where(o =>
                        o.UserId == user.Id &&
                        o.State.ToLower() != "cart")

                    .OrderByDescending(o => o.OrderDate)

                    .ToListAsync();



            string displayName =
                $"{user.Name}".Trim();


            if (string.IsNullOrEmpty(displayName))
            {
                displayName =
                    !string.IsNullOrEmpty(user.UserName) &&
                    !user.UserName.Contains("@")

                        ? user.UserName

                        : user.Email?.Split('@')[0]
                          ?? "Customer";
            }


            ViewBag.UserName = displayName;


            return View(orders);
        }
    }
}