using System.ComponentModel.DataAnnotations;

namespace ReGan.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Имя пользователя")]
        public string? Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string? Password { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
