using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "Candidate")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProfileController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(ApplicationDbContext context, ILogger<ProfileController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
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

        // GET: Candidate/Profile
        public async Task<IActionResult> Index()
        {
            _logger.LogDebug("Profile GET - Starting...");
            try
            {
                var userId = await GetUserIdAsync();
                _logger.LogDebug("Profile GET - UserId: {UserId}", userId ?? "NULL");
                
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("Profile GET - User not authenticated");
                    TempData["ErrorMessage"] = "Bạn chưa đăng nhập. Vui lòng đăng nhập lại.";
                    return RedirectToAction("Login", "Account", new { area = "" });
                }

                _logger.LogDebug("Profile GET - Looking for applicant with UserId: {UserId}", userId);
                var applicant = await _context.Applicants
                    .FirstOrDefaultAsync(a => a.UserId == userId);

                if (applicant == null)
                {
                    _logger.LogInformation("Profile GET - Applicant not found, creating new one for UserId: {UserId}", userId);
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                    if (user == null)
                    {
                        _logger.LogError("Profile GET - User not found in database. UserId: {UserId}", userId);
                        TempData["ErrorMessage"] = "Không tìm thấy thông tin người dùng.";
                        return RedirectToAction("Login", "Account", new { area = "" });
                    }

                    // Create new applicant profile
                    try
                    {
                        applicant = new Applicant
                        {
                            UserId = user.Id,
                            Email = user.Email ?? "",
                            FullName = user.FullName ?? user.UserName ?? "",
                            PhoneNumber = user.Phone ?? "",
                            IsActive = true,
                            CreatedDate = DateTime.Now,
                            CreatedBy = User.Identity?.Name
                        };
                        
                        _logger.LogDebug("Profile GET - Adding applicant to context. UserId: {UserId}, Email: {Email}", user.Id, applicant.Email);
                        _context.Applicants.Add(applicant);
                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation("Profile GET - Created new applicant profile. UserId: {UserId}, ApplicantID: {ApplicantID}", user.Id, applicant.ApplicantID);
                        TempData["SuccessMessage"] = "Hồ sơ của bạn đã được tạo. Vui lòng cập nhật thông tin.";
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Profile GET - Error creating applicant profile. UserId: {UserId}, Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
                            user.Id, ex.Message, ex.StackTrace);
                        TempData["ErrorMessage"] = $"Lỗi khi tạo hồ sơ: {ex.Message}";
                        applicant = null;
                    }
                }
                else
                {
                    _logger.LogDebug("Profile GET - Found existing applicant. ApplicantID: {ApplicantID}", applicant.ApplicantID);
                }

                return View(applicant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Profile GET - Unhandled exception. Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
                    ex.Message, ex.StackTrace);
                TempData["ErrorMessage"] = $"Có lỗi xảy ra khi tải hồ sơ: {ex.Message}";
                return RedirectToAction("Index", "Dashboard");
            }
        }

        // POST: Candidate/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        [DisableRequestSizeLimit] // Disable request size limit, validation sẽ xử lý trong code
        public async Task<IActionResult> Index([Bind("ApplicantID,FullName,Email,PhoneNumber,CVFilePath,CoverLetter,UserId")] Applicant applicant, IFormFile? cvFile)
        {
            try
            {
                _logger.LogDebug("Profile POST - Starting. ApplicantID: {ApplicantID}, HasCVFile: {HasCVFile}, ContentLength: {ContentLength}", 
                    applicant?.ApplicantID ?? 0, cvFile != null, Request.ContentLength ?? 0);

                var userId = await GetUserIdAsync();
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("Profile POST - User not authenticated");
                    TempData["ErrorMessage"] = "Bạn chưa đăng nhập. Vui lòng đăng nhập lại.";
                    return RedirectToAction("Login", "Account", new { area = "" });
                }

                // Re-assign UserId from current user
                applicant.UserId = userId;
                _logger.LogDebug("Profile POST - UserId: {UserId}", userId);

                if (ModelState.IsValid)
                {
                    var existingApplicant = await _context.Applicants
                        .FirstOrDefaultAsync(a => a.ApplicantID == applicant.ApplicantID && a.UserId == userId);

                    if (existingApplicant != null)
                    {
                        _logger.LogDebug("Profile POST - Found existing applicant: {ApplicantID}", existingApplicant.ApplicantID);
                        
                        // Handle CV file upload - lưu vào folder
                        if (cvFile != null)
                        {
                            // Kiểm tra file có dữ liệu không
                            if (cvFile.Length == 0)
                            {
                                _logger.LogWarning("Profile POST - Empty file uploaded. FileName: {FileName}", cvFile.FileName);
                                TempData["ErrorMessage"] = "File rỗng. Vui lòng chọn file khác.";
                                return View(applicant);
                            }

                            _logger.LogDebug("Profile POST - Processing CV file upload. FileName: {FileName}, FileSize: {FileSize} bytes ({FileSizeMB} MB)", 
                                cvFile.FileName, cvFile.Length, Math.Round(cvFile.Length / (1024.0 * 1024.0), 2));

                            // Validate file type
                            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                            var fileExtension = Path.GetExtension(cvFile.FileName).ToLowerInvariant();
                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                _logger.LogWarning("Profile POST - Invalid file type. FileName: {FileName}, Extension: {Extension}, AllowedExtensions: {AllowedExtensions}", 
                                    cvFile.FileName, fileExtension, string.Join(", ", allowedExtensions));
                                ModelState.AddModelError("cvFile", "Chỉ chấp nhận file PDF, DOC hoặc DOCX");
                                TempData["ErrorMessage"] = "Chỉ chấp nhận file PDF, DOC hoặc DOCX";
                                return View(applicant);
                            }

                            // Validate file size (max 10MB)
                            const long maxFileSize = 10 * 1024 * 1024; // 10MB
                            if (cvFile.Length > maxFileSize)
                            {
                                var fileSizeMB = Math.Round(cvFile.Length / (1024.0 * 1024.0), 2);
                                _logger.LogWarning("Profile POST - File size exceeds limit. FileName: {FileName}, FileSize: {FileSize} bytes ({FileSizeMB} MB), MaxSize: {MaxSizeMB} MB", 
                                    cvFile.FileName, cvFile.Length, fileSizeMB, maxFileSize / (1024.0 * 1024.0));
                                ModelState.AddModelError("cvFile", $"File không được vượt quá 10MB. Kích thước file hiện tại: {fileSizeMB} MB");
                                TempData["ErrorMessage"] = $"File không được vượt quá 10MB. Kích thước file hiện tại: {fileSizeMB} MB";
                                return View(applicant);
                            }

                            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "cvs");
                            if (!Directory.Exists(uploadsFolder))
                            {
                                Directory.CreateDirectory(uploadsFolder);
                            }

                            // Xóa file CV cũ nếu có
                            if (!string.IsNullOrEmpty(existingApplicant.CVFilePath))
                            {
                                var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, existingApplicant.CVFilePath.TrimStart('/'));
                                if (System.IO.File.Exists(oldFilePath))
                                {
                                    try
                                    {
                                        System.IO.File.Delete(oldFilePath);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogWarning(ex, "Could not delete old CV file: {FilePath}", oldFilePath);
                                    }
                                }
                            }

                            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            _logger.LogDebug("Profile POST - Saving CV file. FileName: {FileName}, UniqueFileName: {UniqueFileName}, FilePath: {FilePath}", 
                                cvFile.FileName, uniqueFileName, filePath);

                            try
                            {
                                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true))
                                {
                                    await cvFile.CopyToAsync(fileStream);
                                    await fileStream.FlushAsync();
                                }

                                existingApplicant.CVFilePath = $"/uploads/cvs/{uniqueFileName}";
                                _logger.LogInformation("Profile POST - CV file uploaded successfully. FileName: {FileName}, SavedPath: {SavedPath}", 
                                    cvFile.FileName, existingApplicant.CVFilePath);
                            }
                            catch (IOException ioEx)
                            {
                                _logger.LogError(ioEx, "Profile POST - IO Error saving CV file. FileName: {FileName}, FilePath: {FilePath}", 
                                    cvFile.FileName, filePath);
                                TempData["ErrorMessage"] = "Lỗi khi lưu file. Vui lòng thử lại.";
                                return View(applicant);
                            }
                            catch (UnauthorizedAccessException authEx)
                            {
                                _logger.LogError(authEx, "Profile POST - Access denied saving CV file. FileName: {FileName}, FilePath: {FilePath}", 
                                    cvFile.FileName, filePath);
                                TempData["ErrorMessage"] = "Không có quyền ghi file. Vui lòng liên hệ quản trị viên.";
                                return View(applicant);
                            }
                            catch (Exception fileEx)
                            {
                                _logger.LogError(fileEx, "Profile POST - Unexpected error saving CV file. FileName: {FileName}, FilePath: {FilePath}, Exception: {ExceptionMessage}", 
                                    cvFile.FileName, filePath, fileEx.Message);
                                TempData["ErrorMessage"] = $"Lỗi khi lưu file: {fileEx.Message}";
                                return View(applicant);
                            }
                        }

                        // Cập nhật thông tin
                        existingApplicant.FullName = applicant.FullName ?? existingApplicant.FullName;
                        existingApplicant.Email = applicant.Email ?? existingApplicant.Email;
                        existingApplicant.PhoneNumber = applicant.PhoneNumber ?? existingApplicant.PhoneNumber;
                        existingApplicant.CoverLetter = applicant.CoverLetter ?? existingApplicant.CoverLetter;
                        existingApplicant.ModifiedDate = DateTime.Now;
                        existingApplicant.ModifiedBy = User.Identity?.Name;

                        _logger.LogDebug("Profile POST - Updating applicant. ApplicantID: {ApplicantID}, FullName: {FullName}, Email: {Email}, HasCoverLetter: {HasCoverLetter}, CoverLetterLength: {CoverLetterLength}", 
                            existingApplicant.ApplicantID, existingApplicant.FullName, existingApplicant.Email, 
                            !string.IsNullOrEmpty(existingApplicant.CoverLetter), existingApplicant.CoverLetter?.Length ?? 0);

                        try
                        {
                            _context.Update(existingApplicant);
                            await _context.SaveChangesAsync();

                            _logger.LogInformation("Profile POST - Profile updated successfully for ApplicantID: {ApplicantID}", existingApplicant.ApplicantID);
                            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                            return RedirectToAction(nameof(Index));
                        }
                        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException concurrencyEx)
                        {
                            _logger.LogError(concurrencyEx, "Profile POST - Concurrency error. ApplicantID: {ApplicantID}", existingApplicant.ApplicantID);
                            TempData["ErrorMessage"] = "Dữ liệu đã bị thay đổi bởi người khác. Vui lòng tải lại trang và thử lại.";
                            
                            // Reload applicant data for view
                            var reloadUserId = await GetUserIdAsync();
                            var reloadApplicant = await _context.Applicants
                                .AsNoTracking()
                                .FirstOrDefaultAsync(a => a.UserId == reloadUserId);
                            return View(reloadApplicant ?? applicant);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Profile POST - Applicant not found. ApplicantID: {ApplicantID}, UserId: {UserId}", 
                            applicant.ApplicantID, userId);
                        TempData["ErrorMessage"] = "Không tìm thấy hồ sơ của bạn. Vui lòng thử lại.";
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    _logger.LogWarning("Profile POST - ModelState invalid. Errors: {Errors}", errors);
                    TempData["ErrorMessage"] = "Vui lòng kiểm tra lại thông tin đã nhập: " + errors;
                }
            }
            catch (Microsoft.AspNetCore.Http.BadHttpRequestException ex) when (ex.Message.Contains("Request body too large"))
            {
                _logger.LogError(ex, "Profile POST - Request body too large. ApplicantID: {ApplicantID}, ContentLength: {ContentLength}", 
                    applicant?.ApplicantID ?? 0, Request.ContentLength);
                TempData["ErrorMessage"] = "File quá lớn! Kích thước tối đa là 10MB. Vui lòng chọn file nhỏ hơn.";
                
                // Reload applicant data for view
                var reloadUserId = await GetUserIdAsync();
                var reloadApplicant = await _context.Applicants
                    .FirstOrDefaultAsync(a => a.UserId == reloadUserId);
                return View(reloadApplicant ?? applicant);
            }
            catch (System.IO.IOException ioEx)
            {
                _logger.LogError(ioEx, "Profile POST - IO Error updating applicant profile. ApplicantID: {ApplicantID}, Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
                    applicant?.ApplicantID ?? 0, ioEx.Message, ioEx.StackTrace);
                TempData["ErrorMessage"] = "Lỗi đọc/ghi file. Vui lòng thử lại.";
                
                // Reload applicant data for view
                var reloadUserId = await GetUserIdAsync();
                var reloadApplicant = await _context.Applicants
                    .FirstOrDefaultAsync(a => a.UserId == reloadUserId);
                return View(reloadApplicant ?? applicant);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                var errorMsg = $"Lỗi khi lưu vào database: {dbEx.InnerException?.Message ?? dbEx.Message}";
                _logger.LogError(dbEx, "Profile POST - Database update error. ApplicantID: {ApplicantID}, Error: {Error}", 
                    applicant?.ApplicantID ?? 0, errorMsg);
                TempData["ErrorMessage"] = errorMsg;
                TempData["ErrorDetails"] = dbEx.InnerException?.Message ?? dbEx.Message; // Để hiển thị trong alert
            }
            catch (Exception ex)
            {
                var errorMsg = $"Có lỗi xảy ra khi cập nhật hồ sơ: {ex.Message}";
                _logger.LogError(ex, "Profile POST - Error updating applicant profile. ApplicantID: {ApplicantID}, ExceptionType: {ExceptionType}, Error: {Error}", 
                    applicant?.ApplicantID ?? 0, ex.GetType().Name, errorMsg);
                TempData["ErrorMessage"] = errorMsg;
                TempData["ErrorDetails"] = ex.Message; // Để hiển thị trong alert
            }

            // Reload applicant data for view
            var userIdForView = await GetUserIdAsync();
            var applicantForView = await _context.Applicants
                .FirstOrDefaultAsync(a => a.UserId == userIdForView);
            
            if (applicantForView != null)
            {
                // Update with form data
                applicantForView.FullName = applicant.FullName;
                applicantForView.Email = applicant.Email;
                applicantForView.PhoneNumber = applicant.PhoneNumber;
                applicantForView.CoverLetter = applicant.CoverLetter;
            }

            return View(applicantForView ?? applicant);
        }
    }
}