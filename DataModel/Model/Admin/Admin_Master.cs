namespace DataModel.Model.Admin
{
    public class Admin_Master
    {
        public int ADMIN_ID { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? Photo { get; set; }
    }
}
