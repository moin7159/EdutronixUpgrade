namespace DataModel.Model.User
{
    public class RFIDUser
    {
        public int Id { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string USER_ID { get; set; }
        public string RF_ID { get; set; }
        public int Access_level { get; set; }
        public Guid AddedBy { get; set; }
        public string Status { get; set; }

    }
}
