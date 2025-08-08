

namespace DataModel.Model.User
{
    public class User_Login
    {
        public string USER_ID { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string EMAIL { get; set; }
        public string CONTACT { get; set; }
        public string? PASSWORD { get; set; }
        public bool MOBILE_VERIFIED { get; set; }
        public string? STATUS { get; set; }
        public string? ROLE { get; set; }
        public string? TOKEN { get; set; }
        public bool CHANGE_PASSWORD { get; set; }
    }
}
