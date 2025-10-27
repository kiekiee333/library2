namespace library2.Requests
{
    public class CreateNewBook
    {
        public string title { get; set; }
        public DateOnly publication_year { get; set; }
        public string description { get; set; }
        public int number_copies { get; set; }
        public int author_ID { get; set; }
        public int genre_ID { get; set; }
    }
}

