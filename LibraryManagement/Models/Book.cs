using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "ISBN must be 10 or 13 digits")]
        public string ISBN { get; set; }

        [Range(1000, 9999, ErrorMessage = "Enter a valid year (4 digits)")]
        public int PublishedYear { get; set; }

        [Range(1, 1000, ErrorMessage = "Available copies must be at least 1")]
        public int AvailableCopies { get; set; }
    }
}
