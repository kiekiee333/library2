namespace library2.Requests
{
    public class CreateNewRent_Book
    {
        public int reader_ID { get; set; }
        public int book_ID { get; set; }
        public DateOnly start_date { get; set; }
        public DateOnly end_date { get; set; }
    }
}
