using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace library2.Models
{
    public class Book
    {
        [Key]
        public int book_ID { get; set; }
        public string title { get; set; }
        public DateOnly publication_year { get; set; }
        public string description { get; set; }
        public int number_copies { get; set; }

        [Required]
        [ForeignKey("Author")]
        public int author_ID { get; set; }
        public Author Author { get; set; }

        [Required]
        [ForeignKey("Genre")]
        public int genre_ID { get; set; }
        public Genre Genre { get; set; }
    }
}
