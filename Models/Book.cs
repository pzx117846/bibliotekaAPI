using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bibliotekaAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [MaxLength(255)]
        [Required]
        public string title { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int year { get; set; }

        [Required]
        public int authorId { get; set; }

        [ForeignKey("authorId")]
        public Author Author { get; set; } = null!;

        public ICollection<Copy> Copies { get; set; } = new List<Copy>();
    }
}
