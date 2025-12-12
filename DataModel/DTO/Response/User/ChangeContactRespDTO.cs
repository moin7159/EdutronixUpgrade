namespace DataModel.DTO.Response.User
{
    public class ChangeContactRespDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string OTP_Key { get; set; }
        public string Contact_key { get; set; }
    }
}
