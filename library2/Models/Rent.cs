using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace library2.Models
{
    public class Rent
    {
        [Key]
        public int rent_ID { get; set; }
        public DateOnly start_date { get; set; }
        public DateOnly end_date { get; set; }

        [Required]
        [ForeignKey("Status")]
        public int status_ID { get; set; }
        public Status Status { get; set; }

        [Required]
        [ForeignKey("Reader")]
        public int reader_ID { get; set; }
        public Reader Reader { get; set; }

        [Required]
        [ForeignKey("Book")]
        public int book_ID { get; set; }
        public Book Book { get; set; }
    }
}
