using System.ComponentModel.DataAnnotations;

namespace Blog.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage = "El campo {0} debe ser un correo electronico valido")]
        [Display(Name = "Correo Electronico")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Recuerdame")]
        public bool Rememberme { get; set; }

        public string? ReturnUrl { get; set; }  
    }
}
