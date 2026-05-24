using bibliotekaAPI.Models;

namespace bibliotekaAPI.DTOs
{
    public class ShowBook
    {
        public int Id { get; set; }

        public string title { get; set; } = string.Empty;

        public int year { get; set; }

        public ShowAuthor? Author { get; set; }

        public ShowBook() { }

        public ShowBook(Book book)
        {
            Id = book.Id;
            title = book.title;
            year = book.year;

            Author = book.Author != null ? new ShowAuthor(book.Author) : null;
        }
    }
}
