namespace DataModel.DTO.Request.User
{
    public class Code_Master
    {
        public int CODE_ID { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string? CodeName { get; set; }
        public string? Role { get; set; }
        public string? CreatedDate { get; set; }
        public string? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
