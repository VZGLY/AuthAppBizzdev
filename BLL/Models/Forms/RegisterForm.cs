using System.ComponentModel.DataAnnotations;

namespace BLL.Models.Forms
{
    public class RegisterForm
    {
        [EmailAddress]
        [Required]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [RegularExpression("^(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$")]
        [MaxLength(50)]
        public string? Password { get; set; }

        [Required]
        [MaxLength(50)]
        public string? RoleName { get; set; }
    }
}
