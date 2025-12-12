namespace DataModel.Model.RFID
{
    public class RFIDDevice
    {
        public int DeviceId { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string UniqueID { get; set; }
        public string ClientId { get; set; }
        public string Name { get; set; }
        public string Board { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool Enabled { get; set; } = true;
    }
}
