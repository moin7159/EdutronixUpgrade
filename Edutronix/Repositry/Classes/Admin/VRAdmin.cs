using DataAccess.MSSQL_Data;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Admin;

namespace Edutronix.Repositry.Classes.Admin
{
    public class VRAdmin : IVRAdmin
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        public VRAdmin(ApplicationDbContext db)
        {
            _db = db;
        }
    }
}
