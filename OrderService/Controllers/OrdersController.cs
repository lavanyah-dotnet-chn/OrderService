using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new();
        private readonly ProductApiClient _productClient;
        private static int _nextId = 1;

        public OrdersController(ProductApiClient productClient)
        {
            _productClient = productClient;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll() => Ok(_orders);

        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] CreateOrderRequest request)
        {
            // 1) Fetch product details from ProductService
            var product = await _productClient.GetProductByIdAsync(request.ProductId);
            if (product == null) return BadRequest($"Product with id {request.ProductId} not found in ProductService.");

            // 2) Calculate total price
            var total = product.Price * request.Quantity;

            // 3) Create and store order in-memory
            var order = new Order
            {
                Id = _nextId++,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                TotalPrice = total
            };
            _orders.Add(order);

            return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
        }
    }
}
