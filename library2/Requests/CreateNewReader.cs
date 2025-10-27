namespace library2.Requests
{
    public class CreateNewReader
    {
        public string last_name { get; set; }
        public string first_name { get; set; }
        public DateOnly date_of_birth { get; set; }
        public string contact_information { get; set; }
    }
}
