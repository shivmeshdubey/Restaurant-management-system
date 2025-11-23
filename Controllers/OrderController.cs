using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TequilasRestaurant.Data;
using TequilasRestaurant.Models;

namespace TequilasRestaurant.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private Repository<Product> _products;
        private Repository<Order> _orders;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            _products = new Repository<Product>(context);
            _orders = new Repository<Order>(context);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            //ViewBag.Products = await _products.GetAllAsync();

            //Retrieve or create an OrderViewModel from session or other state management
            var model = HttpContext?.Session?.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                OrderItems = new List<OrderViewModelItem>(),
                Products = await _products.GetAllAsync()
            };


            return View(model);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddItem(int prodId, int prodQty)
        {
            var product = await _context.Products.FindAsync(prodId);
            if (product == null || prodQty <= 0)
            {
                return BadRequest("Invalid product or quantity.");
            }
            var model = HttpContext?.Session?.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                OrderItems = new List<OrderViewModelItem>(),
                Products = await _products.GetAllAsync()
            };
            var existingItem = model.OrderItems.FirstOrDefault(i => i.ProductId == prodId);
            if (existingItem != null)
            {
                existingItem.Quantity += prodQty;
            }
            else
            {
                model.OrderItems.Add(new OrderViewModelItem
                {
                    ProductId = prodId,
                    Quantity = prodQty,
                    ProductName = product.Name,
                    Price = product.Price
                });
            }
            //update total amount
            model.TotalAmount = model.OrderItems.Sum(i => i.Price * i.Quantity);
            // Save the updated model back to session
            HttpContext?.Session?.Set("OrderViewModel", model);
            return RedirectToAction("Create", model);
        }

        //cart....
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Cart()
        {
            //Retrieve the OrderViewModel from session or other state management
            var model = HttpContext?.Session?.Get<OrderViewModel>("OrderViewModel");
            if (model == null || model.OrderItems.Count == 0)
            {
                return RedirectToAction("Create");
            }
            return View(model);
        }
        //Placed Order...
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PlaceOrder()
        {
            //Retrieve the OrderViewModel from session or other state management
            var model = HttpContext?.Session?.Get<OrderViewModel>("OrderViewModel");
            if (model == null || model.OrderItems.Count == 0)
            {
                return RedirectToAction("Create");
            }
            // Create a new Order entity
            var order = new Order
            {
                UserID = _userManager.GetUserId(User),
                TotalAmount = model.TotalAmount,
                OrderDate = DateTime.Now
            };
            // Add OrderItems to the Order
            foreach (var item in model.OrderItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }
            // Save the order to the database
            await _orders.AddAsync(order);
            await _context.SaveChangesAsync();
            // Clear the session or reset the OrderViewModel
            HttpContext?.Session?.Remove("OrderViewModel");
            return RedirectToAction("ViewOrders");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ViewOrders()
        {
            // Retrieve the user's orders
            var userId = _userManager.GetUserId(User);
            var orders = await _orders.GetAllByIdAsync(userId, "UserID",new QueryOptions<Order>
            {
                Includes = "OrderItems.Product"
            });
            var userOrders = orders.Where(o => o.UserID == userId).ToList();
            return View(userOrders);
        }
    }
}
