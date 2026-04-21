using System.ComponentModel.DataAnnotations;

namespace ProjetoDBZ.Models
{
    public class Character
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "The Name field is required.")]
        [MaxLength(50, ErrorMessage = "The Name field must be less than 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Type field is required.")]
        [MaxLength(50, ErrorMessage = "The Type field must be less than 50 characters.")]
        public string Type { get; set; } = string.Empty;
    }
}
