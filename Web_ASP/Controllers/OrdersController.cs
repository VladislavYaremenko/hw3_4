using Microsoft.AspNetCore.Mvc;
using Web_ASP.Models;

namespace Web_ASP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static List<Order> Orders = new()
        {
            new Order { Id = 1, Number = "A100", Total = 2500, CreatedAt = DateTime.Now },
            new Order { Id = 2, Number = "B200", Total = 1800, CreatedAt = DateTime.Now },
            new Order { Id = 3, Number = "C300", Total = 3200, CreatedAt = DateTime.Now }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(Orders);

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            return order is null ? NotFound("Order not found") : Ok(order);
        }

        [HttpPost]
        public IActionResult Create(OrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Number) || dto.Total <= 0)
                return BadRequest("Invalid order data");

            var order = new Order
            {
                Id = Orders.Max(o => o.Id) + 1,
                Number = dto.Number,
                Total = dto.Total,
                CreatedAt = DateTime.Now
            };

            Orders.Add(order);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, OrderDto dto)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return NotFound("Order not found");

            if (string.IsNullOrWhiteSpace(dto.Number) || dto.Total <= 0)
                return BadRequest("Invalid order data");

            order.Number = dto.Number;
            order.Total = dto.Total;

            return Ok(order);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return NotFound("Order not found");

            Orders.Remove(order);
            return NoContent();
        }

        [HttpGet("search")]
        public IActionResult Search(string? number, decimal? minTotal)
        {
            if (string.IsNullOrWhiteSpace(number))
                return BadRequest("number is required");

            var query = Orders.Where(o =>
                o.Number.Contains(number, StringComparison.OrdinalIgnoreCase));

            if (minTotal.HasValue)
                query = query.Where(o => o.Total >= minTotal.Value);

            return Ok(query.ToList());
        }
    }
}
