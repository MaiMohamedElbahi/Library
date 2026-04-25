using System.ComponentModel.DataAnnotations;
using System.Xml;

namespace Library.Models
{
    //    •	BookId: Unique identifier
    //•	Title: Required, 2–100 characters 
    //•	Author: Required, max 60 characters 
    //•	Category: Required(e.g., Science, Novel, History)
    //•	PublishedDate: Valid date
    //•	TotalCopies: Minimum 1 
    //•	AvailableCopies: Cannot exceed TotalCopies and cannot be negative

    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; }
        [StringLength(60)]
        public string Author { get; set; }
        [Required]
        public string Category { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime PublishedDate { get; set; }
        [Range(1, int.MaxValue)]
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }

        public List<Borrow>? Borrow { get; set; }


    }
}
