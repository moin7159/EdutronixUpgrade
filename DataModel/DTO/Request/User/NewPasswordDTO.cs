namespace DataModel.DTO.Request.User
{
    public class NewPasswordDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string OTP_Key { get; set; }
        public string OTP { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
