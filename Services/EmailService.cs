using System.Net;
using System.Net.Mail;
using System.Text;

namespace FindJob.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        private SmtpClient GetSmtpClient()
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var smtpUsername = _configuration["EmailSettings:Username"] ?? "";
            var smtpPassword = _configuration["EmailSettings:Password"] ?? "";

            var client = new SmtpClient(smtpServer, smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(smtpUsername, smtpPassword)
            };

            return client;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@findjob.com";
                var fromName = _configuration["EmailSettings:FromName"] ?? "FindJob";

                using (var client = GetSmtpClient())
                {
                    var message = new MailMessage
                    {
                        From = new MailAddress(fromEmail, fromName),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = isHtml,
                        BodyEncoding = Encoding.UTF8,
                        SubjectEncoding = Encoding.UTF8
                    };

                    message.To.Add(toEmail);
                    await client.SendMailAsync(message);
                }

                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending email to {toEmail}");
                throw;
            }
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var subject = "Đặt lại mật khẩu - TimViecPlus";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Đặt lại mật khẩu</h2>
                    <p>Xin chào,</p>
                    <p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản của mình.</p>
                    <p>Vui lòng nhấp vào liên kết sau để đặt lại mật khẩu:</p>
                    <p><a href='{resetLink}' style='background-color: #2563eb; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block;'>Đặt lại mật khẩu</a></p>
                    <p>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>
                    <p>Trân trọng,<br/>Đội ngũ TimViecPlus</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailConfirmationEmailAsync(string toEmail, string confirmationLink)
        {
            var subject = "Xác thực email - TimViecPlus";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Xác thực email của bạn</h2>
                    <p>Xin chào,</p>
                    <p>Cảm ơn bạn đã đăng ký tài khoản tạiTimViecPlus.</p>
                    <p>Vui lòng nhấp vào liên kết sau để xác thực email của bạn:</p>
                    <p><a href='{confirmationLink}' style='background-color: #2563eb; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block;'>Xác thực email</a></p>
                    <p>Nếu bạn không đăng ký tài khoản này, vui lòng bỏ qua email này.</p>
                    <p>Trân trọng,<br/>Đội ngũ TimViecPlus</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendContactEmailAsync(string fromName, string fromEmail, string message)
        {
            const string adminEmail = "Aleyphuc@gmail.com";
            var subject = $"Liên hệ từ TimViecPlus - {fromName}";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                        <h2 style='color: #2563eb; border-bottom: 2px solid #2563eb; padding-bottom: 10px;'>Thông tin liên hệ mới</h2>
                        
                        <div style='margin: 20px 0;'>
                            <p><strong>Họ và tên:</strong> {fromName}</p>
                            <p><strong>Email:</strong> <a href='mailto:{fromEmail}'>{fromEmail}</a></p>
                            <p><strong>Thời gian:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
                        </div>
                        
                        <div style='margin: 20px 0; padding: 15px; background-color: #f8f9fa; border-radius: 5px;'>
                            <h3 style='color: #2563eb; margin-top: 0;'>Nội dung:</h3>
                            <p style='white-space: pre-wrap;'>{message}</p>
                        </div>
                        
                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; color: #666; font-size: 12px;'>
                            <p>Email này được gửi tự động từ hệ thống TimViecPlus.</p>
                            <p>Vui lòng trả lời trực tiếp đến: <a href='mailto:{fromEmail}'>{fromEmail}</a></p>
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(adminEmail, subject, body);
        }

        public async Task SendApplicationSuccessEmailAsync(
            string toEmail, 
            string candidateName, 
            string jobTitle, 
            string companyName, 
            string location, 
            string salary, 
            int applicationId, 
            DateTime applicationDate,
            string? applicationDetailsUrl = null)
        {
            var subject = $"Ứng tuyển thành công - {jobTitle}";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; background-color: #ffffff;'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #2563eb; margin: 0;'>🎉 Ứng tuyển thành công!</h1>
                        </div>
                        
                        <div style='background: linear-gradient(135deg, #10b981 0%, #059669 100%); color: white; padding: 20px; border-radius: 8px; margin-bottom: 25px;'>
                            <h2 style='margin: 0 0 10px 0; font-size: 24px;'>Xin chào {candidateName},</h2>
                            <p style='margin: 0; font-size: 16px;'>Hồ sơ ứng tuyển của bạn đã được gửi thành công!</p>
                        </div>

                        <div style='background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 25px;'>
                            <h3 style='color: #2563eb; margin-top: 0; border-bottom: 2px solid #2563eb; padding-bottom: 10px;'>Thông tin việc làm</h3>
                            <table style='width: 100%; border-collapse: collapse;'>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold; width: 150px;'>Vị trí:</td>
                                    <td style='padding: 8px 0;'>{jobTitle}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Công ty:</td>
                                    <td style='padding: 8px 0;'>{companyName}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Địa điểm:</td>
                                    <td style='padding: 8px 0;'>{location}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Mức lương:</td>
                                    <td style='padding: 8px 0;'>{salary}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Ngày ứng tuyển:</td>
                                    <td style='padding: 8px 0;'>{applicationDate:dd/MM/yyyy HH:mm}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Mã hồ sơ:</td>
                                    <td style='padding: 8px 0;'><strong>#{applicationId}</strong></td>
                                </tr>
                            </table>
                        </div>

                        <div style='background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin-bottom: 25px; border-radius: 4px;'>
                            <p style='margin: 0; color: #856404;'>
                                <strong>📌 Lưu ý:</strong> Nhà tuyển dụng sẽ xem xét hồ sơ của bạn và liên hệ lại trong thời gian sớm nhất. 
                                Vui lòng kiểm tra email và điện thoại thường xuyên.
                            </p>
                        </div>

                        {(string.IsNullOrWhiteSpace(applicationDetailsUrl) ? "" : $@"
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{applicationDetailsUrl}' style='background-color: #2563eb; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; display: inline-block; font-weight: bold;'>
                                Xem chi tiết hồ sơ ứng tuyển
                            </a>
                        </div>
                        ")}

                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #e0e0e0; color: #666; font-size: 12px; text-align: center;'>
                            <p style='margin: 5px 0;'>Email này được gửi tự động từ hệ thống TimViecPlus.</p>
                            <p style='margin: 5px 0;'>Nếu bạn có thắc mắc, vui lòng liên hệ với chúng tôi.</p>
                            <p style='margin: 10px 0 0 0;'>Trân trọng,<br/><strong>Đội ngũ TimViecPlus</strong></p>
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendNewApplicationNotificationToEmployerAsync(
            string toEmail,
            string employerName,
            string candidateName,
            string candidateEmail,
            string candidatePhone,
            string jobTitle,
            string companyName,
            int applicationId,
            DateTime applicationDate,
            string? coverLetter,
            string? applicationDetailsUrl = null)
        {
            var subject = $"Hồ sơ ứng tuyển mới - {jobTitle}";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; background-color: #ffffff;'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #2563eb; margin: 0;'>📧 Hồ sơ ứng tuyển mới</h1>
                        </div>
                        
                        <div style='background: linear-gradient(135deg, #2563eb 0%, #1e40af 100%); color: white; padding: 20px; border-radius: 8px; margin-bottom: 25px;'>
                            <h2 style='margin: 0 0 10px 0; font-size: 24px;'>Xin chào {employerName},</h2>
                            <p style='margin: 0; font-size: 16px;'>Bạn có một hồ sơ ứng tuyển mới cho vị trí <strong>{jobTitle}</strong></p>
                        </div>

                        <div style='background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 25px;'>
                            <h3 style='color: #2563eb; margin-top: 0; border-bottom: 2px solid #2563eb; padding-bottom: 10px;'>Thông tin ứng viên</h3>
                            <table style='width: 100%; border-collapse: collapse;'>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold; width: 150px;'>Họ và tên:</td>
                                    <td style='padding: 8px 0;'><strong>{candidateName}</strong></td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Email:</td>
                                    <td style='padding: 8px 0;'><a href='mailto:{candidateEmail}'>{candidateEmail}</a></td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Số điện thoại:</td>
                                    <td style='padding: 8px 0;'>{candidatePhone}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Vị trí ứng tuyển:</td>
                                    <td style='padding: 8px 0;'>{jobTitle}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Công ty:</td>
                                    <td style='padding: 8px 0;'>{companyName}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Ngày ứng tuyển:</td>
                                    <td style='padding: 8px 0;'>{applicationDate:dd/MM/yyyy HH:mm}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold;'>Mã hồ sơ:</td>
                                    <td style='padding: 8px 0;'><strong>#{applicationId}</strong></td>
                                </tr>
                            </table>
                        </div>

                        {(string.IsNullOrWhiteSpace(coverLetter) ? "" : $@"
                        <div style='background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin-bottom: 25px; border-radius: 4px;'>
                            <h3 style='color: #856404; margin-top: 0;'>Thư xin việc:</h3>
                            <p style='margin: 0; color: #856404; white-space: pre-wrap;'>{coverLetter}</p>
                        </div>
                        ")}

                        {(string.IsNullOrWhiteSpace(applicationDetailsUrl) ? "" : $@"
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{applicationDetailsUrl}' style='background-color: #10b981; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; display: inline-block; font-weight: bold;'>
                                Xem chi tiết hồ sơ ứng tuyển
                            </a>
                        </div>
                        ")}

                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #e0e0e0; color: #666; font-size: 12px; text-align: center;'>
                            <p style='margin: 5px 0;'>Email này được gửi tự động từ hệ thống TimViecPlus.</p>
                            <p style='margin: 5px 0;'>Vui lòng đăng nhập vào hệ thống để xem và quản lý hồ sơ ứng tuyển.</p>
                            <p style='margin: 10px 0 0 0;'>Trân trọng,<br/><strong>Đội ngũ TimViecPlus</strong></p>
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}