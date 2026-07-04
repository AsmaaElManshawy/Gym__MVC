using System.ComponentModel.DataAnnotations;

namespace GymSystem.BLL.ViewModels.LoginVMs
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
