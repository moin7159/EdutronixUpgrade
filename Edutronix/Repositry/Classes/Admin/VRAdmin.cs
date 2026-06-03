using DataAccess.MSSQL_Data;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Admin;

namespace Edutronix.Repositry.Classes.Admin
{
    public class VRAdmin : IVRAdmin
    {
        private readonly ApplicationDbContext _db;
        protected DataReturn _data;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public VRAdmin(ApplicationDbContext db)
        {
            _db = db;
            _data = new();
        }
    }
}
