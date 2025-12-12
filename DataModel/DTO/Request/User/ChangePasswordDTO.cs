namespace DataModel.DTO.Request.User
{
    public class ChangePasswordDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
