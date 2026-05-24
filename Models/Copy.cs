using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace bibliotekaAPI.Models
{
    public class Copy
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string code { get; set; } = string.Empty;

        [Required]
        public int bookId { get; set; }

        [ForeignKey("bookId")]
        public Book Book { get; set; } = null!;
    }
}
