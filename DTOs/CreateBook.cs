using System.ComponentModel.DataAnnotations;

namespace bibliotekaAPI.DTOs
{
    public class CreateBook
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string title { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        public int year { get; set; }

        [Required]
        public int authorId { get; set; }
    }
}
