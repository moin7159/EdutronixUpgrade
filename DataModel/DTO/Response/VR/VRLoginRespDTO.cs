namespace DataModel.DTO.Response.VR
{
    public class VRLoginRespDTO
    {
        public Guid UniqueId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public string Token { get; set; }
        public string Status { get; set; }
        public string? ROLE { get; set; }
    }
}
