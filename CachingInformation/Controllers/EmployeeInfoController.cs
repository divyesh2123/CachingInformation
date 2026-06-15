using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CachingInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeInfoController : ControllerBase
    {
        private readonly IMemoryCache _cache;
        public EmployeeInfoController(IMemoryCache cache) {

            _cache = cache;

        }

        [HttpGet("product/{id}")]
        public IActionResult GetProduct(int id)
        {
            string cacheKey = $"product_{id}";

            if (!_cache.TryGetValue(cacheKey, out Product product))
            {
                // Simulate DB call
                product = new Product
                {
                    Id = id,
                    Name = $"Product {id}",
                    Price = 100 + id
                };

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                };

                _cache.Set(cacheKey, product, cacheOptions);

                return Ok(new
                {
                    Source = "Database",
                    Data = product
                });
            }

            return Ok(new
            {
                Source = "Cache",
                Data = product
            });
        }


        [HttpGet]
        [ResponseCache(Duration = 60)]
        public IActionResult Get()
        {
            return Ok(new
            {
                Time = DateTime.Now
            });
        }
    }

    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
