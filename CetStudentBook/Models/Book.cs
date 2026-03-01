using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CetStudentBook.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Book Title")]
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Author { get; set; }

        [DisplayName("Publish Date")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        [DisplayName("Page Count")]
        [Required]
        [Range(1, 10000)]
        public int PageCount { get; set; }

        [DisplayName("Second Hand")]
        [Required]
        public bool IsSecondHand { get; set; }
    }
}