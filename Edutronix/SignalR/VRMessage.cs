using DataAccess.MSSQL_Data;
using DataModel.Model.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Edutronix.SignalR
{
    [Authorize]
    public class VRMessage : Hub
    {
        private readonly ApplicationDbContext _db;
        private string secretKey;
        protected DataReturn _data;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        string date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
        string time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("hh:mm tt");


        public VRMessage(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
            _data = new();
        }

        [Authorize]
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            var id = Context.ConnectionId.ToString();
            if (user?.Identity?.IsAuthenticated == true)
            {
                string? role = user.FindFirst(ClaimTypes.Role)?.Value;
                Guid? LOGIN_ID = Guid.Parse(user.FindFirst(c => c.Type == "LOGIN_ID")?.Value);
                string? USER_ID = user.FindFirst(c => c.Type == "USER_ID")?.Value;

                if (role == "VRHeadset")
                {
                    string? SerialNumber = user.FindFirst(c => c.Type == "SerialNumber")?.Value;

                    var vrFromDb = await _db.device_Masters.FirstOrDefaultAsync(u => u.SerialNumber == SerialNumber);

                    vrFromDb.LastSeen = date + "_" + time;
                    vrFromDb.IsAssigned = false;
                    vrFromDb.IsOnline = true;
                    vrFromDb.ClientId = id;

                    await _db.SaveChangesAsync();

                    await Clients.Caller.SendAsync("ReceiveMessage", "SERVER", $"Welcome {USER_ID}");

                    List<string> teacherList = await _db.teacher_Masters.Where(m => m.SCHOOL_ID == vrFromDb.SCHOOL_ID && m.VRMode == true && m.Status == "ACTIVE").Select(m => m.LOGIN_ID.ToString().ToLower()).ToListAsync();

                    await Clients.Users(teacherList).SendAsync("ReceiveMessage", "SERVER", $"VR:- {USER_ID} is Online");

                }

                else
                {
                    var teacherFromDb = await _db.teacher_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LOGIN_ID);
                    teacherFromDb.VRMode = true;
                    await _db.SaveChangesAsync();
                    await Clients.Caller.SendAsync("ReceiveMessage", "SERVER", $"Welcome {USER_ID}");
                }

            }
            else
            {
                Console.WriteLine("Unauthenticated connection attempt");
            }

            await base.OnConnectedAsync();
        }

        [Authorize]
        public async Task SendMessage(string user, string message)
        {

            var id = Context.ConnectionId.ToString();
            await Clients.Others.SendAsync("ReceiveMessage", user, message);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = Context.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                string? role = user.FindFirst(ClaimTypes.Role)?.Value;
                Guid? LOGIN_ID = Guid.Parse(user.FindFirst(c => c.Type == "LOGIN_ID")?.Value);
                string? USER_ID = user.FindFirst(c => c.Type == "USER_ID")?.Value;

                if (role == "VRHeadset")
                {
                    string? SerialNumber = user.FindFirst(c => c.Type == "SerialNumber")?.Value;

                    var vrFromDb = await _db.device_Masters.FirstOrDefaultAsync(u => u.SerialNumber == SerialNumber);

                    vrFromDb.LastSeen = date + "_" + time;
                    vrFromDb.IsAssigned = false;
                    vrFromDb.IsOnline = false;
                    vrFromDb.ClientId = "";

                    await _db.SaveChangesAsync();

                    List<string> teacherList = await _db.teacher_Masters.Where(m => m.SCHOOL_ID == vrFromDb.SCHOOL_ID && m.VRMode == true && m.Status == "ACTIVE").Select(m => m.LOGIN_ID.ToString().ToLower()).ToListAsync();

                    await Clients.Users(teacherList).SendAsync("ReceiveMessage", "SERVER", $"VR:- {USER_ID} is Disconnected");

                }
                else
                {
                    var teacherFromDb = await _db.teacher_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LOGIN_ID);
                    teacherFromDb.VRMode = false;
                    await _db.SaveChangesAsync();

                    List<string> vrList = await _db.device_Masters.Where(m => m.SCHOOL_ID == teacherFromDb.SCHOOL_ID && m.IsOnline == true && m.Status == "ACTIVE").Select(m => m.UniqueId.ToString().ToLower()).ToListAsync();

                    await Clients.Users(vrList).SendAsync("ReceiveMessage", "SERVER", $"Teacher:- {USER_ID} is Disconnected");

                }
                Console.WriteLine(Context.ConnectionId + " - disconnected");
                await base.OnDisconnectedAsync(exception);
            }
        }
    }
}
