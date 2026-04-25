using System.ComponentModel.DataAnnotations;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Library.Models
{
//    •	BorrowId: Unique identifier
//•	BorrowDate: Automatically assigned at creation
//•	ReturnDate: Nullable until book is returned 
//•	Status: Enum(Borrowed, Returned, Late)
//•	BookId: Foreign key → Book 
//•	MemberId: Foreign key → Member

    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime ?ReturnDate { get; set; }
        public string Status { get; set; }
        public int BookId { get; set; }
        public Book ?Book { get; set; }
        public int MemberId { get; set; }
        public Member ?Member { get; set; }
    }
}
