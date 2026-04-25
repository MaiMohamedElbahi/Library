using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Xml;

namespace Library.Models
{
//    •	MemberId: Unique identifier
//•	Name: Required, max 50 characters 
//•	Email: Required, must follow valid email format, unique 
//•	PhoneNumber: Optional, must follow phone format
//•	MembershipDate: Automatically assigned
//•	MaxBooksAllowed: Default = 3, range(1–5)

    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required]
        [StringLength(50, MinimumLength =1)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string ?PhoneNumber { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.Now;
        [Range(1,5)]
        public int MaxBooksAllowed { get; set; } = 3;

        public List<Borrow>? Borrow { get; set; }
    }
}
