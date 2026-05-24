using bibliotekaAPI.Models;

namespace bibliotekaAPI.DTOs
{
    public class ShowAuthor
    {
        public int Id { get; set; }

        public string first_name { get; set; } = string.Empty;

        public string last_name { get; set; } = string.Empty;

        public ShowAuthor() { }

        public ShowAuthor(Author author)
        {
            Id = author.Id;
            first_name = author.first_name;
            last_name = author.last_name;
        }
    }
}
