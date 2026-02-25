using System.ComponentModel.DataAnnotations;

namespace BLL.Models.Forms
{
    public class LoginForm
    {
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Password { get; set; }
    }
}
