using System.ComponentModel.DataAnnotations;

namespace library2.Models
{
    public class Author
    {
        [Key]
        public int author_ID { get; set; }
        public string last_name { get; set; }
        public string first_name { get; set; }
        public DateOnly date_of_birth { get; set; }
        public DateOnly date_of_death { get; set; }
    }
}
