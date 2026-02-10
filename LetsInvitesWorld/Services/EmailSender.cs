using Microsoft.AspNetCore.Identity.UI.Services;


namespace LetsInvitesWorld.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // No-op (or log it)
            return Task.CompletedTask;
        }
    }
}
