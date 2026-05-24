using System.ComponentModel.DataAnnotations;

namespace bibliotekaAPI.Models
{
    public class Author
    {
        public int Id { get; set; }
        
        [MaxLength(255)]
        [Required]
        public string first_name { get; set; } = string.Empty;

        [Required]
        public string last_name { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
