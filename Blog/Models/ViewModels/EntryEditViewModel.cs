using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Blog.Models.ViewModels
{
    public class EntryEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public required string Body { get; set; }

        [DisplayName("Imagen de Portada")]
        public IFormFile? FrontImage { get; set; }

        public string? CurrentFrontImage { get; set; }
        public bool RemoveImage { get; set; }

        public string? IAFrontImage { get; set; }  
    }
}
