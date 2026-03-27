using FindJob.Data;
using FindJob.Models;
using FindJob.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FindJob.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "Candidate")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationsController> _logger;
        private readonly NotificationService? _notificationService;
        private readonly EmailService? _emailService;

        public ApplicationsController(ApplicationDbContext context, ILogger<ApplicationsController> logger, IServiceProvider serviceProvider)
        {
            _context = context;
            _logger = logger;
            _notificationService = serviceProvider.GetService<NotificationService>();
            _emailService = serviceProvider.GetService<EmailService>();
        }

        private async Task<string> GetUserIdAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
                return string.Empty;

            var userName = User.Identity.Name;
            if (string.IsNullOrEmpty(userName))
                return string.Empty;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            return user?.Id ?? string.Empty;
        }

        // GET: Candidate/Applications/Apply
        [HttpGet]
        public async Task<IActionResult> Apply(int? jobId)
        {
            if (jobId == null)
            {
                return NotFound();
            }

            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .FirstOrDefaultAsync(j => j.JobID == jobId && j.IsActive && j.IsNow && j.EndDate >= DateTime.Now);

            if (job == null)
            {
                return NotFound("Việc làm không tồn tại hoặc đã hết hạn.");
            }

            var applicant = await _context.Applicants
                .FirstOrDefaultAsync(a => a.UserId == user.Id);

            if (applicant == null)
            {
                TempData["ErrorMessage"] = "Vui lòng hoàn thiện hồ sơ của bạn trước khi ứng tuyển.";
                return RedirectToAction("Index", "Profile");
            }

            // Kiểm tra đã ứng tuyển chưa
            var existingApplication = await _context.JobApplications
                .FirstOrDefaultAsync(ja => ja.JobID == jobId && ja.ApplicantID == applicant.ApplicantID);

            if (existingApplication != null)
            {
                TempData["WarningMessage"] = "Bạn đã ứng tuyển việc làm này rồi.";
                return RedirectToAction("Details", "Jobs", new { area = "", id = jobId });
            }

            ViewBag.Job = job;
            ViewBag.Applicant = applicant;

            return View();
        }

        // POST: Candidate/Applications/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, string? coverLetter)
        {
            try
            {
                _logger.LogDebug("Apply POST - JobID: {JobId}, CoverLetter length: {CoverLetterLength}", 
                    jobId, coverLetter?.Length ?? 0);

                var userId = await GetUserIdAsync();
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("Apply POST - User not authenticated");
                    return Unauthorized();
                }

                var job = await _context.Jobs
                    .Include(j => j.Company)
                    .Include(j => j.Location)
                    .Include(j => j.Salary)
                    .FirstOrDefaultAsync(j => j.JobID == jobId && j.IsActive && j.IsNow && j.EndDate >= DateTime.Now);

                if (job == null)
                {
                    _logger.LogWarning("Apply POST - Job not found or expired. JobID: {JobId}", jobId);
                    TempData["ErrorMessage"] = "Việc làm không tồn tại hoặc đã hết hạn.";
                    return RedirectToAction("Index", "Jobs", new { area = "" });
                }

                var applicant = await _context.Applicants
                    .Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.UserId == userId);

                if (applicant == null)
                {
                    _logger.LogWarning("Apply POST - Applicant not found for UserId: {UserId}", userId);
                    TempData["ErrorMessage"] = "Vui lòng hoàn thiện hồ sơ của bạn trước khi ứng tuyển.";
                    return RedirectToAction("Index", "Profile");
                }

                // Kiểm tra CV có tồn tại không
                if (string.IsNullOrEmpty(applicant.CVFilePath))
                {
                    _logger.LogWarning("Apply POST - CV not found for ApplicantID: {ApplicantID}", applicant.ApplicantID);
                    TempData["ErrorMessage"] = "Vui lòng tải CV lên trước khi ứng tuyển.";
                    return RedirectToAction("Index", "Profile");
                }

                // Kiểm tra đã ứng tuyển chưa
                var existingApplication = await _context.JobApplications
                    .FirstOrDefaultAsync(ja => ja.JobID == jobId && ja.ApplicantID == applicant.ApplicantID);

                if (existingApplication != null)
                {
                    _logger.LogInformation("Apply POST - Already applied. JobID: {JobId}, ApplicantID: {ApplicantID}", 
                        jobId, applicant.ApplicantID);
                    TempData["WarningMessage"] = "Bạn đã ứng tuyển việc làm này rồi.";
                    return RedirectToAction("Details", "Jobs", new { area = "", id = jobId });
                }

                // Tạo application mới
                var application = new JobApplication
                {
                    JobID = jobId,
                    ApplicantID = applicant.ApplicantID,
                    CoverLetter = coverLetter ?? applicant.CoverLetter,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name
                };

                _context.JobApplications.Add(application);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Application created successfully. JobApplicationID: {JobApplicationID}, JobID: {JobId}, ApplicantID: {ApplicantID}", 
                    application.JobApplicationID, jobId, applicant.ApplicantID);

                // Gửi thông báo cho nhà tuyển dụng (Company)
                if (job.UserId != null && _notificationService != null)
                {
                    try
                    {
                        await _notificationService.NotifyJobApplicationAsync(
                            job.UserId,
                            application.JobApplicationID,
                            applicant.FullName ?? applicant.Email ?? "Ứng viên",
                            job.JobTitle
                        );
                        _logger.LogDebug("Notification sent to employer for application: {JobApplicationID}", application.JobApplicationID);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending notification to employer for application: {JobApplicationID}", application.JobApplicationID);
                        // Không throw exception, vì application đã được tạo thành công
                    }
                }

                // Gửi thông báo cho ứng viên (User)
                if (_notificationService != null && applicant.UserId != null)
                {
                    try
                    {
                        await _notificationService.CreateNotificationAsync(
                            applicant.UserId,
                            "Ứng tuyển thành công",
                            $"Bạn đã ứng tuyển thành công cho vị trí {job.JobTitle} tại {job.Company?.CompanyName ?? "Công ty"}",
                            "Application",
                            application.JobApplicationID,
                            "JobApplication"
                        );
                        _logger.LogDebug("Notification sent to candidate for application: {JobApplicationID}", application.JobApplicationID);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending notification to candidate for application: {JobApplicationID}", application.JobApplicationID);
                        // Không throw exception, vì application đã được tạo thành công
                    }
                }

                // Gửi email thông báo cho ứng viên
                if (_emailService != null && applicant.User?.Email != null)
                {
                    try
                    {
                        var applicationDetailsUrl = Url.Action("Details", "Applications", new { area = "Candidate", id = application.JobApplicationID }, Request.Scheme);
                        await _emailService.SendApplicationSuccessEmailAsync(
                            applicant.User.Email,
                            applicant.FullName ?? applicant.User.UserName ?? "Ứng viên",
                            job.JobTitle,
                            job.Company?.CompanyName ?? "Công ty",
                            job.Location?.LocationName ?? "",
                            job.Salary?.SalaryRange ?? "Thỏa thuận",
                            application.JobApplicationID,
                            application.CreatedDate ?? DateTime.Now,
                            applicationDetailsUrl
                        );
                        _logger.LogInformation("Application success email sent to candidate: {Email}, ApplicationID: {JobApplicationID}", 
                            applicant.User.Email, application.JobApplicationID);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending application success email to candidate: {Email}, ApplicationID: {JobApplicationID}", 
                            applicant.User.Email, application.JobApplicationID);
                        // Không throw exception, vì application đã được tạo thành công
                    }
                }

                // Gửi email thông báo cho nhà tuyển dụng (nếu có email)
                if (job.UserId != null && _emailService != null)
                {
                    try
                    {
                        var employer = await _context.Users.FirstOrDefaultAsync(u => u.Id == job.UserId);
                        if (employer != null && !string.IsNullOrEmpty(employer.Email))
                        {
                            var employerApplicationDetailsUrl = Url.Action("Details", "Applications", new { area = "Employer", id = application.JobApplicationID }, Request.Scheme);
                            await _emailService.SendNewApplicationNotificationToEmployerAsync(
                                employer.Email,
                                employer.FullName ?? employer.UserName ?? "Nhà tuyển dụng",
                                applicant.FullName ?? applicant.Email ?? "Ứng viên",
                                applicant.Email ?? "",
                                applicant.PhoneNumber ?? "",
                                job.JobTitle,
                                job.Company?.CompanyName ?? "Công ty",
                                application.JobApplicationID,
                                application.CreatedDate ?? DateTime.Now,
                                application.CoverLetter,
                                employerApplicationDetailsUrl
                            );
                            _logger.LogInformation("New application notification email sent to employer: {Email}, ApplicationID: {JobApplicationID}", 
                                employer.Email, application.JobApplicationID);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending new application notification email to employer, ApplicationID: {JobApplicationID}", 
                            application.JobApplicationID);
                        // Không throw exception, vì application đã được tạo thành công
                    }
                }

                TempData["SuccessMessage"] = "Nộp hồ sơ thành công! Email xác nhận đã được gửi đến hộp thư của bạn.";
                return RedirectToAction("Details", new { id = application.JobApplicationID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Apply POST. JobID: {JobId}, StackTrace: {StackTrace}, InnerException: {InnerException}", 
                    jobId, ex.StackTrace, ex.InnerException?.Message);
                TempData["ErrorMessage"] = $"Có lỗi xảy ra khi nộp hồ sơ: {ex.Message}";
                return RedirectToAction("Index", "Jobs", new { area = "" });
            }
        }

        // GET: Candidate/Applications
        public async Task<IActionResult> Index()
        {
            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var applicant = await _context.Applicants
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (applicant == null)
            {
                return View(new List<JobApplication>());
            }

            var applications = await _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Location)
                .Where(ja => ja.ApplicantID == applicant.ApplicantID)
                .OrderByDescending(ja => ja.CreatedDate)
                .ToListAsync();

            return View(applications);
        }

        // GET: Candidate/Applications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var applicant = await _context.Applicants
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (applicant == null)
            {
                return NotFound();
            }

            var application = await _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Location)
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Salary)
                .Include(ja => ja.Applicant)
                .FirstOrDefaultAsync(m => m.JobApplicationID == id && m.ApplicantID == applicant.ApplicantID);

            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }
    }
}