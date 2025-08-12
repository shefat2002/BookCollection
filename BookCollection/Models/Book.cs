using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookCollection.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "You must enter a title.")]
        [StringLength(100, ErrorMessage = "The title cannot exceed 100 characters.")]
        public string Title { get; set; }
        [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters.")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "You must enter the author name.")]
        [StringLength(25, ErrorMessage = "The author name cannot exceed 25 characters.")]
        public string Author { get; set; }
        [Required(ErrorMessage = "You must enter a price.")]
        [Range(10.00, 1000.00, ErrorMessage = "The price must be between 10.00৳ and 1000.00৳.")]
        public decimal Price { get; set; }

        public DateOnly PublishedDate { get; set; }
        public string? CoverImagePath { get; set; }
        [NotMapped]
        public IFormFile? CoverImage { get; set; }

    }
}
