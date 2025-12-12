namespace DataModel.DTO.Request.User
{
    public class ChangeContactDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string NewContact { get; set; }
        public string Password { get; set; }
    }
}
