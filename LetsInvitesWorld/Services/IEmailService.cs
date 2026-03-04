namespace LetsInvitesWorld.Services
{
    public interface IEmailService
    {
        Task SendWithAttachmentAsync(string to, string subject, string body, string filePath);
        Task SendWithAttachmentAsync(string to, string subject, string body, byte[] fileBytes, string fileName);
    }
}
