using bibliotekaAPI.Models;
using System.Globalization;

namespace bibliotekaAPI.DTOs
{
    public class ShowCopy
    {
        public int Id { get; set; }
        
        public string code { get; set; } = string.Empty;

        public ShowBook? Book { get; set; }

        public ShowCopy() { }

        public ShowCopy(Copy copy)
        {
            Id = copy.Id;
            code = copy.code;

            Book = copy.Book != null ? new ShowBook(copy.Book) : null;
        }
    }
}
