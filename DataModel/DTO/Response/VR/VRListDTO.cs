namespace DataModel.DTO.Response.VR
{
    public class VRListDTO
    {
        public Guid UniqueId { get; set; }
        public string UserName { get; set; }
        public string SchoolName { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public string LastSeen { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsOnline { get; set; }
    }
}
