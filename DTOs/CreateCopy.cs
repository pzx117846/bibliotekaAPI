using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace bibliotekaAPI.DTOs
{
    public class CreateCopy
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string code { get; set; } = string.Empty;

        [Required]
        public int bookId { get; set; }
    }
}
