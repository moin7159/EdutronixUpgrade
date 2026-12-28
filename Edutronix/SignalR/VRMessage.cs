using DataAccess.MSSQL_Data;
using DataModel.Model.User;
using Edutronix.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using StackExchange.Redis;


namespace Edutronix.SignalR
{
    [Authorize]
    public class VRMessage : Hub
    {
        private readonly ApplicationDbContext _db;
        private string secretKey;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        string date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
        string time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("hh:mm tt");
        protected SignalrMessage _message;
        private readonly IConnectionMultiplexer _redis;


        public VRMessage(ApplicationDbContext db, IConfiguration configuration, IConnectionMultiplexer redis)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
            _redis = redis;
            _message = new();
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

                    _message.Code = 100;
                    _message.Action = "DISPLAY";
                    _message.From = "SERVER";
                    _message.Message = $"Welcome: {USER_ID}";
                    _message.Data = "";

                    await Clients.Caller.SendAsync("ReceiveMessage", _message);

                    List<string> teacherList = await _db.teacher_Masters.Where(m => m.SCHOOL_ID == vrFromDb.SCHOOL_ID && m.VRMode == true && m.Status == "ACTIVE").Select(m => m.LOGIN_ID.ToString().ToLower()).ToListAsync();

                    _message.Code = 100;
                    _message.Action = "DISPLAY";
                    _message.From = "SERVER";
                    _message.Message = $"VR:- {USER_ID} is Online";
                    _message.Data = "";
                    await Clients.Users(teacherList).SendAsync("ReceiveMessage", _message);

                }

                else if (role == "TEACHER")
                {
                    var teacherFromDb = await _db.teacher_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LOGIN_ID);
                    if (teacherFromDb != null)
                    {
                        teacherFromDb.VRMode = true;
                        await _db.SaveChangesAsync();

                        var redisDb = _redis.GetDatabase();
                        await redisDb.StringSetAsync("teacher-connection:" + LOGIN_ID, id, TimeSpan.FromDays(1));

                        _message.Code = 100;
                        _message.Action = "DISPLAY";
                        _message.From = "SERVER";
                        _message.Message = $"Welcome {USER_ID}";
                        _message.Data = "";
                        await Clients.Caller.SendAsync("ReceiveMessage", _message);
                    }
                }

            }
            else
            {
                Console.WriteLine("Unauthenticated connection attempt");
            }

            await base.OnConnectedAsync();
        }

        [Authorize]
        public async Task SendMessage(SignalrMessage message)
        {

            var id = Context.ConnectionId.ToString();
            await Clients.Others.SendAsync("ReceiveMessage", message);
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
                    var id = Context.ConnectionId.ToString();

                    var vrFromDb = await _db.device_Masters.FirstOrDefaultAsync(u => u.SerialNumber == SerialNumber);

                    if (vrFromDb != null && vrFromDb.ClientId == id)
                    {
                        vrFromDb.LastSeen = date + "_" + time;
                        vrFromDb.IsAssigned = false;
                        vrFromDb.IsOnline = false;
                        vrFromDb.ClientId = "";

                        await _db.SaveChangesAsync();

                        _message.Code = 100;
                        _message.Action = "DISPLAY";
                        _message.From = "SERVER";
                        _message.Message = $"VR:- {USER_ID} is Disconnected";
                        _message.Data = "";

                        List<string> teacherList = await _db.teacher_Masters.Where(m => m.SCHOOL_ID == vrFromDb.SCHOOL_ID && m.VRMode == true && m.Status == "ACTIVE").Select(m => m.LOGIN_ID.ToString().ToLower()).ToListAsync();

                        await Clients.Users(teacherList).SendAsync("ReceiveMessage", _message);
                    }
                }
                else if (role == "TEACHER")
                {
                    var id = Context.ConnectionId.ToString();
                    var redisDb = _redis.GetDatabase();
                    var savedId = await redisDb.StringGetAsync("teacher-connection:" + LOGIN_ID);

                    if (!savedId.HasValue || savedId == id)
                    {
                        await redisDb.KeyDeleteAsync("teacher-connection:" + LOGIN_ID);

                        var teacherFromDb = await _db.teacher_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LOGIN_ID);
                        if (teacherFromDb != null)
                        {
                            teacherFromDb.VRMode = false;
                            await _db.SaveChangesAsync();

                            List<string> vrList = await _db.device_Masters.Where(m => m.SCHOOL_ID == teacherFromDb.SCHOOL_ID && m.IsOnline == true && m.Status == "ACTIVE").Select(m => m.UniqueId.ToString().ToLower()).ToListAsync();

                            _message.Code = 100;
                            _message.Action = "DISPLAY";
                            _message.From = "SERVER";
                            _message.Message = $"Teacher:- {USER_ID} is Disconnected";
                            _message.Data = "";

                            await Clients.Users(vrList).SendAsync("ReceiveMessage", _message);
                        }
                    }
                }
                Console.WriteLine(Context.ConnectionId + " - disconnected");
                await base.OnDisconnectedAsync(exception);
            }
        }
    }
}
