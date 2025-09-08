using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppUTM.Data
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        [Required]
        public string Genre { get; set; } = string.Empty;
        [Required]
        public string Isbn { get; set; } = string.Empty; // Renamed from ISBN to Isbn for C# naming convention
        public string Dummy { get; set; } = string.Empty; // Dummy property to force model change
        public string Dummy2 { get; set; } = string.Empty; // Another dummy property to force model change
    }
}
