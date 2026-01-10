namespace DataModel.Model.RFID
{
    public class RFIDLogs
    {
        public int Id { get; set; }
        public Guid LOGIN_ID { get; set; }
        public int UserRFID { get; set; }
        public int DeviceId { get; set; }
        public DateTime ScanTime { get; set; }

    }
}
