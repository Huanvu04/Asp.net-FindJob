using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ApplicationDbContext context, ILogger<CategoriesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Categories
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            // Hiển thị JobCategories (ngành nghề) thay vì Categories
            var query = _context.JobCategories.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.CategoryName.Contains(keyword) || (c.Alias != null && c.Alias.Contains(keyword)));
            }

            // Hiển thị tất cả nếu ít hơn 100 items, không cần pagination
            var totalCategories = await query.CountAsync();
            // Nếu <= 100 items, hiển thị tất cả không cần pagination
            var pageSize = totalCategories > 0 && totalCategories <= 100 ? totalCategories : (totalCategories > 100 ? 100 : 50);
            
            var jobCategories = totalCategories > 0 
                ? await query
                    .Include(jc => jc.Jobs)
                    .OrderBy(c => c.CategoryName) // Sắp xếp theo tên để dễ xem
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync()
                : new List<JobCategory>();

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalCategories > 100 ? (int)Math.Ceiling(totalCategories / 100.0) : 1; // Chỉ pagination nếu > 100
            ViewBag.TotalCategories = totalCategories;

            return View(jobCategories);
        }

        // GET: Admin/Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobCategory = await _context.JobCategories
                .Include(jc => jc.Jobs)
                .FirstOrDefaultAsync(m => m.JobCategoryID == id);

            if (jobCategory == null)
            {
                return NotFound();
            }

            return View(jobCategory);
        }

        // GET: Admin/Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryName,Alias,Icon,IsActive")] JobCategory jobCategory)
        {
            if (ModelState.IsValid)
            {
                jobCategory.CreatedDate = DateTime.Now;
                jobCategory.CreatedBy = User.Identity?.Name;
                jobCategory.IsActive = jobCategory.IsActive;

                _context.JobCategories.Add(jobCategory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Tạo ngành nghề thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(jobCategory);
        }

        // GET: Admin/Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobCategory = await _context.JobCategories.FindAsync(id);
            if (jobCategory == null)
            {
                return NotFound();
            }

            return View(jobCategory);
        }

        // POST: Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JobCategoryID,CategoryName,Alias,Icon,IsActive,CreatedDate,CreatedBy")] JobCategory jobCategory)
        {
            if (id != jobCategory.JobCategoryID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    jobCategory.ModifiedDate = DateTime.Now;
                    jobCategory.ModifiedBy = User.Identity?.Name;

                    _context.Update(jobCategory);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật ngành nghề thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobCategoryExists(jobCategory.JobCategoryID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(jobCategory);
        }

        // GET: Admin/Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobCategory = await _context.JobCategories
                .Include(jc => jc.Jobs)
                .FirstOrDefaultAsync(m => m.JobCategoryID == id);

            if (jobCategory == null)
            {
                return NotFound();
            }

            return View(jobCategory);
        }

        // POST: Admin/Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobCategory = await _context.JobCategories.FindAsync(id);
            if (jobCategory != null)
            {
                // Kiểm tra xem có việc làm nào đang sử dụng ngành nghề này không
                var jobsUsingCategory = await _context.Jobs.AnyAsync(j => j.JobCategoryID == id);
                if (jobsUsingCategory)
                {
                    TempData["ErrorMessage"] = "Không thể xóa ngành nghề này vì đang có việc làm sử dụng. Vui lòng xóa hoặc cập nhật các việc làm liên quan trước.";
                    return RedirectToAction(nameof(Index));
                }

                _context.JobCategories.Remove(jobCategory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa ngành nghề thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool JobCategoryExists(int id)
        {
            return _context.JobCategories.Any(e => e.JobCategoryID == id);
        }
    }
}