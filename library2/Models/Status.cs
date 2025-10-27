using System.ComponentModel.DataAnnotations;

namespace library2.Models
{
    public class Status
    {
        [Key]
        public int status_ID { get; set; }
        public string name { get; set; }
    }
}
