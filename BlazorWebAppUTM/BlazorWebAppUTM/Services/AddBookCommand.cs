namespace BlazorWebAppUTM.Services
{
    public class AddBookCommand
    {
        public string Title { get; }
        public string Author { get; }
        public string Isbn { get; }
        public DateTime PublishedDate { get; }

        public AddBookCommand(string title, string author, string isbn, DateTime publishedDate)
        {
            Title = title;
            Author = author;
            Isbn = isbn;
            PublishedDate = publishedDate;
        }
    }
}
