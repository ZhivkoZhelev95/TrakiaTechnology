using TrakiaTechnology.Models;

namespace TrakiaTechnology.Services
{
    public interface IEmailService
    {
        Task<bool> SendContactEmailAsync(ContactViewModel model);
    }
}
