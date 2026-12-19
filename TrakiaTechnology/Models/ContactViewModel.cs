using System.ComponentModel.DataAnnotations;

namespace TrakiaTechnology.Models
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Company { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(30)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        [StringLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your message.")]
        [StringLength(3000, MinimumLength = 10,
            ErrorMessage = "Your message must be between 10 and 3000 characters.")]
        public string Message { get; set; } = string.Empty;
    }
}