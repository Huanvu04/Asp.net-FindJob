using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "Employer")]
    public class CompanyImagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CompanyImagesController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CompanyImagesController(ApplicationDbContext context, ILogger<CompanyImagesController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        private string GetUserId() => User.Identity?.Name ?? "";

        // GET: Employer/CompanyImages
        public async Task<IActionResult> Index(int? companyId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            // Lấy company của user này
            Company? company = null;
            if (companyId.HasValue)
            {
                company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CompanyID == companyId && (c.CreatedBy == user.Id || c.CreatedBy == userId));
            }
            else
            {
                // Lấy company đầu tiên của user
                company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CreatedBy == user.Id || c.CreatedBy == userId);
            }

            if (company == null)
            {
                TempData["ErrorMessage"] = "Bạn chưa có công ty. Vui lòng tạo công ty trước.";
                return RedirectToAction("Index", "Companies");
            }

            var images = await _context.CompanyImages
                .Where(ci => ci.CompanyID == company.CompanyID)
                .OrderByDescending(ci => ci.IsDefault)
                .ThenByDescending(ci => ci.CreatedDate)
                .ToListAsync();

            ViewBag.Company = company;
            return View(images);
        }

        // POST: Employer/CompanyImages/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(int companyId, IFormFile image, bool isDefault = false)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyID == companyId);

            if (company == null)
            {
                return NotFound();
            }

            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "companies");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                // Nếu set làm mặc định, bỏ default của các image khác
                if (isDefault)
                {
                    var existingDefaults = await _context.CompanyImages
                        .Where(ci => ci.CompanyID == companyId && ci.IsDefault)
                        .ToListAsync();
                    foreach (var img in existingDefaults)
                    {
                        img.IsDefault = false;
                    }
                }

                var companyImage = new CompanyImage
                {
                    CompanyID = companyId,
                    JobID = 0, // Tạm thời set = 0, sau khi chạy script SQL sẽ set thành null
                    ImageURL = $"/uploads/companies/{uniqueFileName}",
                    IsDefault = isDefault,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId
                };

                _context.CompanyImages.Add(companyImage);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Upload hình ảnh thành công!";
            }

            return RedirectToAction(nameof(Index), new { companyId });
        }

        // POST: Employer/CompanyImages/SetDefault
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id, int companyId)
        {
            // Bỏ default của tất cả images
            var allImages = await _context.CompanyImages
                .Where(ci => ci.CompanyID == companyId)
                .ToListAsync();

            foreach (var img in allImages)
            {
                img.IsDefault = img.CompanyImageID == id;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã đặt làm logo mặc định!";
            return RedirectToAction(nameof(Index), new { companyId });
        }

        // POST: Employer/CompanyImages/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int companyId)
        {
            var image = await _context.CompanyImages.FindAsync(id);
            if (image != null)
            {
                // Xóa file
                if (!string.IsNullOrEmpty(image.ImageURL))
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, image.ImageURL.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.CompanyImages.Remove(image);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa hình ảnh thành công!";
            }

            return RedirectToAction(nameof(Index), new { companyId });
        }
    }
}