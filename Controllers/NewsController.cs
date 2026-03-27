using Microsoft.AspNetCore.Mvc;
using FindJob.Models;
using FindJob.Data;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Controllers
{
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: News
        public IActionResult Index()
        {
            // Sử dụng dữ liệu cứng, view sẽ tự render
            return View();
        }

        public IActionResult Detail(int id)
        {
            // Sử dụng dữ liệu cứng, view sẽ tự render
            return View();
        }

        public async Task<IActionResult> Partial_LatestNews()
        {
            var latestNews = await _context.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreatedDate)
                .Take(5)
                .ToListAsync();

            return PartialView(latestNews);
        }

        public async Task<IActionResult> Partial_News_Home()
        {
            var items = await _context.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreatedDate)
                .Take(3)
                .ToListAsync();
            return PartialView(items);
        }
    }
}
