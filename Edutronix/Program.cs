using AspNetCore.Swagger.Themes;
using DataAccess.MSSQL_Data;
using Edutronix.MQTT;
using Edutronix.Repositry.Classes.Admin;
using Edutronix.Repositry.Classes.Content;
using Edutronix.Repositry.Classes.Datalist;
using Edutronix.Repositry.Classes.Professional;
using Edutronix.Repositry.Classes.School;
using Edutronix.Repositry.Classes.Student;
using Edutronix.Repositry.Classes.Teacher;
using Edutronix.Repositry.Classes.User;
using Edutronix.Repositry.Classes.Vr;
using Edutronix.Repositry.Interface.Admin;
using Edutronix.Repositry.Interface.Content;
using Edutronix.Repositry.Interface.Datalist;
using Edutronix.Repositry.Interface.Professional;
using Edutronix.Repositry.Interface.School;
using Edutronix.Repositry.Interface.Student;
using Edutronix.Repositry.Interface.Teacher;
using Edutronix.Repositry.Interface.User;
using Edutronix.Repositry.Interface.Vr;
using Edutronix.SignalR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MQTTnet.AspNetCore;
using Prometheus;
using StackExchange.Redis;
using System.Text;
using System.Text.Json.Serialization;

ThreadPool.SetMinThreads(200, 200);

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

#region Kestrel: API + MQTT

builder.WebHost.ConfigureKestrel(options =>
{
    //comment for server
    options.ListenAnyIP(5019);


    //options.ListenAnyIP(7108, listenOptions =>
    //{
    //    listenOptions.UseHttps();
    //});


    options.ListenAnyIP(1883, listenOptions =>
    {
        listenOptions.UseMqtt(); // MQTT pipeline on 1883
    });

    options.Limits.MaxRequestBodySize = null;

});

#endregion

#region Services

builder.Services.AddCors();

var postgresConnection = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION") ?? builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(option =>
    option.UseNpgsql(postgresConnection));
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION") ?? builder.Configuration["Redis:ConnectionString"];

builder.Services.AddScoped<IUser, User>();
builder.Services.AddScoped<IProfessional, Professional>();
builder.Services.AddScoped<IDatalist, Datalist>();
builder.Services.AddScoped<IAdmin, Admin>();
builder.Services.AddScoped<ISchool, School>();
builder.Services.AddScoped<ISchoolStudent, SchoolStudent>();
builder.Services.AddScoped<ISchoolTeacher, SchoolTeacher>();
builder.Services.AddScoped<IStudent, Student>();
builder.Services.AddScoped<ITeacher, Teacher>();
builder.Services.AddScoped<ITeacherStudent, TeacherStudent>();
builder.Services.AddScoped<ITeacherVR, TeacherVR>();
builder.Services.AddScoped<IVr, Vr>();
builder.Services.AddScoped<IRFIDUser, RFIDUser>();
builder.Services.AddScoped<IVideo, Video>();
builder.Services.AddScoped<ISubject, Subject>();
builder.Services.AddScoped<IVRContent, VRContentCls>();
builder.Services.AddScoped<IVRAdmin, VRAdmin>();

var channelPrefix = Environment.GetEnvironmentVariable("SIGNALR_CHANNEL_PREFIX") ?? "edutronix-local";

builder.Services.AddDataProtection().SetApplicationName(channelPrefix).PersistKeysToStackExchangeRedis(
        ConnectionMultiplexer.Connect(redisConnection),
        channelPrefix + "-dataprotection-keys"); 

builder.Services.AddSignalR()
    .AddStackExchangeRedis(redisConnection, options =>
    {
        options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal(channelPrefix);
    });
builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
builder.Services.AddSingleton<MqttAuth>();


var key = builder.Configuration.GetValue<string>("ApiSettings:Secret");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(x =>
    {
        x.RequireHttpsMetadata = false;
        x.SaveToken = true;
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
        x.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    (path.StartsWithSegments("/VRConnect") ||
                     path.StartsWithSegments("/RFIDConnect")))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services
    .AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using Bearer scheme.\r\n\r\n" +
                      "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                      "Example: \"Bearer 123456abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});
// Custom content type for .glb
builder.Services.Configure<StaticFileOptions>(options =>
{
    var provider = new FileExtensionContentTypeProvider();
    provider.Mappings[".glb"] = "model/gltf-binary";
    options.ContentTypeProvider = provider;
});

// MQTT server *without* its own TCP endpoint – Kestrel handles 1883
builder.Services.AddMqttServer(options =>
{
    options.WithoutDefaultEndpoint(); // IMPORTANT: Kestrel is the TCP listener (1883)
    // No validator here, we do auth in events (MqttAuth.Configure)
});

builder.Services.AddConnections();

builder.Services.AddSingleton<IMqttClientPublisher, MqttClientPublisher>();


builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(redisConnection)
);
#endregion

var app = builder.Build();




#region Middleware

app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseSwagger();
app.UseSwaggerUI(Theme.Dark, o =>
{
    o.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
});

// Static files
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
    RequestPath = "/Uploads"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Files")),
    RequestPath = "/Files"
});

var androidProvider = new FileExtensionContentTypeProvider();
androidProvider.Mappings[".bundle"] = "application/octet-stream";
androidProvider.Mappings[".hash"] = "application/octet-stream";
androidProvider.Mappings[".json"] = "application/json";
androidProvider.Mappings[".glb"] = "model/gltf-binary";
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Android")),
    RequestPath = "/Android",
    ContentTypeProvider = androidProvider
});
//app.UseDirectoryBrowser(new DirectoryBrowserOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(Directory.GetCurrentDirectory(), "Android")),
//    RequestPath = "/Android"
//});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Videos")),
    RequestPath = "/Videos"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Images")),
    RequestPath = "/Images"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Subject")),
    RequestPath = "/Subject"
});

app.UseStaticFiles();

app.UseWebSockets();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpMetrics();
// API + SignalR + MQTT over WebSocket

app.MapMetrics();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapHub<VRMessage>("/VRConnect");
    endpoints.MapHub<RFIDMessage>("/RFIDConnect");

    // MQTT over WebSocket: ws://host:5019/mqtt
    endpoints.MapMqtt("/mqtt");
});

// MQTT events + auth moved to separate helper class
var mqttAuth = app.Services.GetRequiredService<MqttAuth>();
//var holder = app.Services.GetRequiredService<MqttServerHolder>();

app.UseMqttServer(server =>
{
    //holder.Server = server;
    mqttAuth.Configure(server);
});


#endregion

app.Run();
