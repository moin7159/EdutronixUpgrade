namespace DataModel.DTO.Request.User
{
    public class ConfirmChangeReqDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string OTP_Key { get; set; }
        public string OTP { get; set; }
        public string Contact_key { get; set; }
    }
}
