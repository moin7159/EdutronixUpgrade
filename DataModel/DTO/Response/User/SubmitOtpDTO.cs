namespace DataModel.DTO.Response.User
{
    public class SubmitOtpDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string OTP_Key { get; set; }
        public string OTP { get; set; }
    }
}
