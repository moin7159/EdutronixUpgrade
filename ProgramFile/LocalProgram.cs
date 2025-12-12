using AspNetCore.Swagger.Themes;
using DataAccess.MSSQL_Data;
using Edutronix.Repositry.Classes.Admin;
using Edutronix.Repositry.Classes.Datalist;
using Edutronix.Repositry.Classes.Professional;
using Edutronix.Repositry.Classes.School;
using Edutronix.Repositry.Classes.Student;
using Edutronix.Repositry.Classes.Teacher;
using Edutronix.Repositry.Classes.User;
using Edutronix.Repositry.Classes.Vr;
using Edutronix.Repositry.Interface.Admin;
using Edutronix.Repositry.Interface.Datalist;
using Edutronix.Repositry.Interface.Professional;
using Edutronix.Repositry.Interface.School;
using Edutronix.Repositry.Interface.Student;
using Edutronix.Repositry.Interface.Teacher;
using Edutronix.Repositry.Interface.User;
using Edutronix.Repositry.Interface.Vr;
using Edutronix.SignalR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MQTTnet;
using MQTTnet.AspNetCore;
using MQTTnet.Server;
using System.Buffers;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

#region Kestrel / Ports: API + MQTT

builder.WebHost.ConfigureKestrel(options =>
{
    // HTTP API
    options.ListenAnyIP(5019);

    // HTTPS API (dev cert)
    options.ListenAnyIP(7108, listenOptions =>
    {
        listenOptions.UseHttps();
    });

    // MQTT TCP endpoint for ESP32
    options.ListenAnyIP(1883, listenOptions =>
    {
        listenOptions.UseMqtt(); // from MQTTnet.AspNetCore
    });
});

#endregion

#region Services

builder.Services.AddCors();

builder.Services.AddDbContext<ApplicationDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();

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
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

// Custom content type for .glb files
builder.Services.Configure<StaticFileOptions>(options =>
{
    var provider = new FileExtensionContentTypeProvider();
    provider.Mappings[".glb"] = "model/gltf-binary";
    options.ContentTypeProvider = provider;
});

// MQTT server (logic only, no separate TCP listener – Kestrel handles port 1883)
builder.Services.AddMqttServer(options =>
{
    // Kestrel + UseMqtt handle the TCP endpoint, so:
    options.WithoutDefaultEndpoint();
});

builder.Services.AddConnections();

#endregion

var app = builder.Build();

#region Middleware

app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseSwagger();
app.UseSwaggerUI(Style.Dark, o =>
{
    o.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
});

// Static file folders: /Uploads and /Files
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

// Default wwwroot (if present)
app.UseStaticFiles();

app.UseWebSockets();

app.UseRouting();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Endpoint routing: API + SignalR + MQTT over WebSocket
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();

    endpoints.MapHub<VRMessage>("/VRConnect");
    endpoints.MapHub<RFIDMessage>("/RFIDConnect");

    // Optional MQTT over WebSocket: ws(s)://host/mqtt
    endpoints.MapMqtt("/mqtt");
});

// MQTT server events
app.UseMqttServer(server =>
{
    server.StartedAsync += args =>
    {
        Console.WriteLine("MQTT v5 server started on port 1883");
        return Task.CompletedTask;
    };

    server.InterceptingPublishAsync += async context =>
    {
        var topic = context.ApplicationMessage.Topic;
        var payload = Encoding.UTF8.GetString(context.ApplicationMessage.Payload.ToArray());

        if (topic == "esp32/request")
        {
            var reply = new MqttApplicationMessageBuilder()
                .WithTopic("esp32/response")
                .WithPayload("ACK")
                .Build();

            await server.InjectApplicationMessage(new InjectedMqttApplicationMessage(reply));
        }
    };
});

#endregion

app.Run();
