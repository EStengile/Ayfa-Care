using System;
using System.Configuration;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace AyfaCare.Web.Infrastructure
{
    /// <summary>
    /// Sends notification emails. Turned off by default; set Smtp:Enabled to true and fill in the
    /// Smtp:* settings (ideally in a git-ignored Web.secrets.config) to enable it.
    /// </summary>
    public static class EmailService
    {
        public static bool IsEnabled =>
            string.Equals(ConfigurationManager.AppSettings["Smtp:Enabled"], "true", StringComparison.OrdinalIgnoreCase);

        /// <summary>Returns true if the email was sent; false if email is disabled or sending failed.</summary>
        public static bool TrySend(string to, string subject, string body)
        {
            if (!IsEnabled || string.IsNullOrWhiteSpace(to)) return false;

            try
            {
                var settings = ConfigurationManager.AppSettings;
                int port = int.TryParse(settings["Smtp:Port"], out int p) ? p : 587;

                using (var client = new SmtpClient(settings["Smtp:Host"], port))
                using (var message = new MailMessage())
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(settings["Smtp:Username"], settings["Smtp:Password"]);

                    message.From = new MailAddress(settings["Smtp:From"], "AyfaCare");
                    message.To.Add(to);
                    message.Subject = subject;
                    message.Body = body;
                    client.Send(message);
                }
                return true;
            }
            catch (Exception ex) when (ex is SmtpException || ex is FormatException || ex is ArgumentException || ex is InvalidOperationException)
            {
                Trace.TraceWarning("AyfaCare: could not send email to {0}: {1}", to, ex.Message);
                return false;
            }
        }
    }
}
