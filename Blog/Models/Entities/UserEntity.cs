using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Blog.Models.Entities
{
    public class UserEntity: IdentityUser
    {
        [Required]
        public string Name { get; set; } = null!;
    }
}
