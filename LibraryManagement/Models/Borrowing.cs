using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Borrowing
    {
        public int Id { get; set; }


        [Required]
        public string MemberId { get; set; } 


        [Required]
        public int BookId { get; set; } 


        public DateTime BorrowDate { get; set; }


        public DateTime? ReturnDate { get; set; }
    }
}
