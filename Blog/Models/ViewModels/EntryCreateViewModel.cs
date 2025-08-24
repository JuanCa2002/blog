using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Blog.Models.ViewModels
{
    public class EntryCreateViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DisplayName("Titulo")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DisplayName("Cuerpo")]
        public required string Body { get; set; }

        [DisplayName("Imagen Portada")]
        public IFormFile? FrontImage { get; set; }

        public string? IAFrontImage { get; set; }
    }
}
