using System.ComponentModel.DataAnnotations;

namespace library2.Models
{
    public class Genre
    {
        [Key]
        public int genre_ID { get; set; }
        public string name { get; set; }
    }
}
