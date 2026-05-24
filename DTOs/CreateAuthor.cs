using System.ComponentModel.DataAnnotations;

namespace bibliotekaAPI.DTOs
{
    public class CreateAuthor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string first_name { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string last_name { get; set; } = string.Empty;
    }
}
