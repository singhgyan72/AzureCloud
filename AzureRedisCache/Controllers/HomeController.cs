using AzureRedisCache.Data;
using AzureRedisCache.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Text.Json;

namespace AzureRedisCache.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IDistributedCache _distributedCache;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IDistributedCache distributedCache)
        {
            _logger = logger;
            _context = context;
            _distributedCache = distributedCache;
        }

        public IActionResult Index()
        {
            List<Category> categories = new();
            var cachedCategories = _distributedCache.GetString("categories");

            if (!string.IsNullOrEmpty(cachedCategories))
            {
                categories = JsonSerializer.Deserialize<List<Category>>(cachedCategories);
            }
            else
            {
                categories = _context.Category.ToList();
                DistributedCacheEntryOptions options = new()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                };
                _distributedCache.SetString("categories", JsonSerializer.Serialize(categories), options);
            }
            return View(categories);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
