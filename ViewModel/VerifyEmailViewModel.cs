using System.ComponentModel.DataAnnotations;

namespace UserRoles.ViewModel
{
    public class VerifyEmailViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
    }
}
