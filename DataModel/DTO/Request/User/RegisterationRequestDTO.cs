namespace DataModel.DTO.Request.User
{
    public class RegisterationRequestDTO
    {
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? Password { get; set; }
        public string? CodeName { get; set; }
        public string Platform { get; set; }
    }
}
