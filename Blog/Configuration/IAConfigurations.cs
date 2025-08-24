using System.ComponentModel.DataAnnotations;

namespace Blog.Configuration
{
    public class IAConfigurations
    {
        public const string section = "IAConfigurations";

        [Required]
        public required string TextModel { get; set; }

        [Required]
        public required string ImageModel { get; set; }

        [Required]
        public required string FeelingsModel { get; set; }

        [Required]
        public required string OpenAIKey { get; set; }


    }
}
