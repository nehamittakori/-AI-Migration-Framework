using System;
using System.Diagnostics;
using System.Net.Mail;
using System.Threading;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static email helper with inline throttling, debug logging, and swallowed exceptions.
    public static class EmailHelper
    {
        public static bool SendEmail(string to, string subject, string body)
        {
            try
            {
                // LEGACY PATTERN: Fixed sleep used as rate limiting.
                Thread.Sleep(100);

                var smtpServer = ConfigHelper.GetSetting("SmtpServer");

                using (var message = new MailMessage())
                {
                    message.To.Add(to);
                    message.Subject = subject;
                    message.Body = body;

                    Debug.WriteLine("LEGACY PATTERN: Pretending to send email via SMTP server: " + smtpServer);
                    Debug.WriteLine("LEGACY PATTERN: Email send skipped in proof-of-concept implementation.");
                }

                return true;
            }
            catch (Exception ex)
            {
                // LEGACY PATTERN: Swallowing exceptions after debug logging.
                Debug.WriteLine("LEGACY PATTERN: Email send failed: " + ex.Message);
                return false;
            }
        }
    }
}
