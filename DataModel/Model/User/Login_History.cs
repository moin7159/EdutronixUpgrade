namespace DataModel.Model.User
{
    public class Login_History
    {
        public int Id { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string USER_ID { get; set; }
        public string LoginDate { get; set; }
        public string LoginTime { get; set; }
        public string LogoutDate { get; set; }
        public string LogoutTime { get; set; }
        public string Plaform { get; set; }
        public string Browser { get; set; }
        public string RequestIp { get; set; }
    }
}
