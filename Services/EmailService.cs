using System.Net;
using System.Net.Mail;
using FinalBank.Services;
using FinalBank.Services.Abstract;


namespace FinalBank.Services
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "babalialimehdi10@gmail.com";
        private readonly string _smtpPassword = "aruu txpi gvxj kmcs";

        public async Task SendOTPEmail(string email, string otp)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Security");
                var toAddress = new MailAddress(email);

                string subject = "Bank Security Code - OTP";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .otp-code {{ font-size: 32px; font-weight: bold; color: #007bff; text-align: center; margin: 20px 0; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .warning {{ color: #dc3545; font-weight: bold; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Bank Security Code</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>Your One-Time Password (OTP) for account verification is:</p>
            <div class='otp-code'>{otp}</div>
            <p class='warning'>This OTP is valid for 30 minutes. Please do not share it with anyone.</p>
            <p>If you did not request this code, please ignore this email or contact our support immediately.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
            <p>This is an automated message, please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"OTP email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending OTP email: {ex.Message}");
                Console.WriteLine($"OTP Code for {email}: {otp}");
            }
        }

        public async Task SendWelcomeEmail(string email, string name)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Welcome Team");
                var toAddress = new MailAddress(email);

                string subject = "Welcome to Bank Management System";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Welcome to Our Bank!</h2>
        </div>
        <div class='content'>
            <p>Dear {name},</p>
            <p>Welcome to Bank Management System! We're thrilled to have you as our customer.</p>
            <p>With your new account, you can:</p>
            <ul>
                <li>Manage multiple bank accounts</li>
                <li>Transfer money securely</li>
                <li>View transaction history</li>
                <li>Apply for loans and investments</li>
                <li>And much more!</li>
            </ul>
            <p>If you have any questions, please don't hesitate to contact our support team.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Welcome email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending welcome email: {ex.Message}");
            }
        }

        public async Task SendPasswordChangedEmail(string email)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Security");
                var toAddress = new MailAddress(email);

                string subject = "Password Changed Successfully";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #ffc107; color: #333; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .warning {{ color: #dc3545; font-weight: bold; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Password Updated</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>Your password has been successfully changed.</p>
            <p class='warning'>If you did not make this change, please contact our support immediately.</p>
            <p>For security reasons, we recommend using a strong, unique password and enabling two-factor authentication.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Password change email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending password change email: {ex.Message}");
            }
        }

        public async Task SendTransactionAlert(string email, string transactionDetails)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Transactions");
                var toAddress = new MailAddress(email);

                string subject = "Transaction Alert";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #17a2b8; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .info-box {{ background-color: #e9ecef; padding: 15px; border-radius: 5px; margin: 15px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Transaction Notification</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>A new transaction has been made on your account:</p>
            <div class='info-box'>
                {transactionDetails}
            </div>
            <p>If you did not authorize this transaction, please contact us immediately.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Transaction alert sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending transaction alert: {ex.Message}");
            }
        }

        public async Task SendLoanApprovalEmail(string email, string loanDetails)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Loans");
                var toAddress = new MailAddress(email);

                string subject = "Loan Application Update";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .loan-details {{ background-color: #d4edda; padding: 15px; border-radius: 5px; margin: 15px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Loan Application Approved</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>We are pleased to inform you that your loan application has been approved!</p>
            <div class='loan-details'>
                {loanDetails}
            </div>
            <p>Congratulations! The funds will be transferred to your account shortly.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Loan approval email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending loan approval email: {ex.Message}");
            }
        }

        public async Task SendAccountCreatedEmail(string email, string accountNumber, string accountType)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Accounts");
                var toAddress = new MailAddress(email);

                string subject = "New Account Created";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .account-info {{ background-color: #e9ecef; padding: 15px; border-radius: 5px; margin: 15px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>New Account Created</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>Your new bank account has been successfully created:</p>
            <div class='account-info'>
                <p><strong>Account Number:</strong> {accountNumber}</p>
                <p><strong>Account Type:</strong> {accountType}</p>
                <p><strong>Opening Date:</strong> {DateTime.Now:dd.MM.yyyy}</p>
            </div>
            <p>You can now start using your new account for transactions.</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Account creation email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending account creation email: {ex.Message}");
            }
        }

        public async Task SendTransferConfirmation(string email, string fromAccount, string toAccount, decimal amount)
        {
            try
            {
                var fromAddress = new MailAddress(_smtpUsername, "Bank Transfers");
                var toAddress = new MailAddress(email);

                string subject = "Transfer Confirmation";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #17a2b8; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f8f9fa; padding: 30px; }}
        .footer {{ background-color: #343a40; color: white; padding: 15px; text-align: center; font-size: 12px; }}
        .transfer-details {{ background-color: #e9ecef; padding: 15px; border-radius: 5px; margin: 15px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>Transfer Completed</h2>
        </div>
        <div class='content'>
            <p>Dear Customer,</p>
            <p>Your transfer has been successfully processed:</p>
            <div class='transfer-details'>
                <p><strong>From Account:</strong> {fromAccount}</p>
                <p><strong>To Account:</strong> {toAccount}</p>
                <p><strong>Amount:</strong> {amount:C}</p>
                <p><strong>Date:</strong> {DateTime.Now:dd.MM.yyyy HH:mm}</p>
                <p><strong>Status:</strong> Completed</p>
            </div>
            <p>Thank you for banking with us!</p>
        </div>
        <div class='footer'>
            <p>© 2024 Bank Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

                using (var smtp = new SmtpClient
                {
                    Host = _smtpServer,
                    Port = _smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, _smtpPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }

                Console.WriteLine($"Transfer confirmation email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending transfer confirmation: {ex.Message}");
            }
        }
    }
}