using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Blog.Models.Entities
{
    public class EntryEntity
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(250, ErrorMessage = "El campo {0} debe contener maximo {1}")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public required string Body { get; set; }

        [Unicode(false)]
        public string? FrontUrl { get; set; }

        public DateTime PublishDate { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public required string UserOwnerId { get; set; }
        public UserEntity? UserOwner { get; set; }
        public string? UserUpdateId { get; set; }
        public UserEntity? UserUpdate { get; set; }
        public bool Exists { get; set; }
        public List<CommentEntity> Comments { get; set; } = [];
    }
}
