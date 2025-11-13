using Microsoft.AspNetCore.Mvc;

namespace WasmApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            // Simulate product lookup - only IDs 1-5 exist
            if (id >= 1 && id <= 5)
            {
                return Ok(new { Id = id, Name = $"Product {id}", Price = id * 10.50 });
            }
            
            // Return 404 for non-existent products
            return NotFound(new { Message = $"Product with ID {id} not found" });
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Product 1", Price = 10.50 },
                new { Id = 2, Name = "Product 2", Price = 21.00 },
                new { Id = 3, Name = "Product 3", Price = 31.50 },
                new { Id = 4, Name = "Product 4", Price = 42.00 },
                new { Id = 5, Name = "Product 5", Price = 52.50 }
            };
            
            return Ok(products);
        }
    }
}
