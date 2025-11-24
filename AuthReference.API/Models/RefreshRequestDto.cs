using System.ComponentModel.DataAnnotations;

namespace AuthReference.API.Models
{
    public class RefreshRequestDto
    {
        [Required]
        public string RefreshToken { get; set; }= string.Empty;
    }
}
