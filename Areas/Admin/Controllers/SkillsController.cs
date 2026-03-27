using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SkillsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SkillsController> _logger;

        public SkillsController(ApplicationDbContext context, ILogger<SkillsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Skills
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            // Lấy danh sách skills từ JobSkills, loại bỏ trùng
            var allJobSkills = await _context.JobSkills
                .Where(js => !string.IsNullOrEmpty(js.JobSkillName))
                .Select(js => js.JobSkillName)
                .Distinct()
                .ToListAsync();

            var query = allJobSkills.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s!.Contains(keyword));
            }

            var pageSize = 50;
            var totalSkills = query.Count();
            var skills = query
                .OrderBy(s => s)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Đếm số lượng job sử dụng mỗi skill
            var skillUsageCount = new Dictionary<string, int>();
            foreach (var skill in skills)
            {
                var count = await _context.JobSkills.CountAsync(js => js.JobSkillName == skill);
                skillUsageCount[skill] = count;
            }

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalSkills / (double)pageSize);
            ViewBag.TotalSkills = totalSkills;
            ViewBag.SkillUsageCount = skillUsageCount;

            return View(skills);
        }

        // POST: Admin/Skills/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string skillName)
        {
            if (string.IsNullOrEmpty(skillName))
            {
                return BadRequest();
            }

            var jobSkills = await _context.JobSkills
                .Where(js => js.JobSkillName == skillName)
                .ToListAsync();

            if (jobSkills.Any())
            {
                _context.JobSkills.RemoveRange(jobSkills);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Đã xóa kỹ năng thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}