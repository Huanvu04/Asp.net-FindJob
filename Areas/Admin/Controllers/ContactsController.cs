using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(ApplicationDbContext context, ILogger<ContactsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Contacts
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            // Vì không còn lưu vào database, hiển thị thông báo
            // Thông tin liên hệ được gửi trực tiếp qua email đến Aleyphuc@gmail.com
            try
            {
                // Kiểm tra xem có bảng Contacts không (nếu có thể query được)
                var hasTable = false;
                try
                {
                    var testQuery = _context.Contacts.Take(1);
                    await testQuery.AnyAsync();
                    hasTable = true;
                }
                catch
                {
                    hasTable = false;
                }

                if (hasTable)
                {
                    var query = _context.Contacts.AsQueryable();

                    if (!string.IsNullOrEmpty(keyword))
                    {
                        query = query.Where(c => c.Name!.Contains(keyword) || c.Email!.Contains(keyword));
                    }

                    var pageSize = 20;
                    var totalContacts = await query.CountAsync();
                    var contacts = await query
                        .OrderByDescending(c => c.CreatedDate)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

                    ViewBag.Keyword = keyword;
                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = (int)Math.Ceiling(totalContacts / (double)pageSize);
                    ViewBag.TotalContacts = totalContacts;

                    return View(contacts);
                }
                else
                {
                    // Không có bảng, hiển thị thông báo
                    ViewBag.Keyword = keyword;
                    ViewBag.CurrentPage = 1;
                    ViewBag.TotalPages = 1;
                    ViewBag.TotalContacts = 0;
                    ViewBag.Message = "Thông tin liên hệ được gửi trực tiếp qua email đến: Aleyphuc@gmail.com";
                    return View(new List<Contact>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading contacts");
                ViewBag.Keyword = keyword;
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 1;
                ViewBag.TotalContacts = 0;
                ViewBag.Message = "Thông tin liên hệ được gửi trực tiếp qua email đến: Aleyphuc@gmail.com";
                return View(new List<Contact>());
            }
        }

        // GET: Admin/Contacts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contact = await _context.Contacts.FirstOrDefaultAsync(m => m.Id == id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        // POST: Admin/Contacts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}