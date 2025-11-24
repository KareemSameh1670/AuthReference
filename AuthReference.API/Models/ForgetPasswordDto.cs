using System.ComponentModel.DataAnnotations;

namespace AuthReference.API.Models
{
    public class ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }=string.Empty;
    }
}
