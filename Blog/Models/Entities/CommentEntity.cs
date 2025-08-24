using System.ComponentModel.DataAnnotations;

namespace Blog.Models.Entities
{
    public class CommentEntity
    {
        public int Id { get; set; }
        public int EntryId { get; set; }
        public EntryEntity? Entry { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Body { get; set; }

        public DateTime PublishDate { get; set; }
        public string? UserId { get; set; }
        public UserEntity? User { get; set; }
        public bool Exists { get; set; }
        public int? Score { get; set; }
    }
}
