using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppUTM.Data
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Genre { get; set; }
        [Required]
        public string Isbn { get; set; } // Renamed from ISBN to Isbn for C# naming convention
        public string Dummy { get; set; } // Dummy property to force model change
        public string Dummy2 { get; set; } // Another dummy property to force model change
    }
}
