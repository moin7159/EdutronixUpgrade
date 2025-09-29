namespace DataModel.Model.VRDevice
{
    public class Device_Master
    {
        public int DeviceId { get; set; }
        public Guid UniqueId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int SCHOOL_ID { get; set; }
        public string Name { get; set; }
        public string Manufacturar { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public string LastSeen { get; set; }
        public string Token { get; set; }
        public string ClientId { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsOnline { get; set; }
    }
}
