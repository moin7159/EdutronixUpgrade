using Microsoft.AspNetCore.SignalR;

public class CustomUserIdProvider : IUserIdProvider
{
    public string GetUserId(HubConnectionContext connection)
    {
        // Option 1: Use the "sub" claim from JWT
        var userId = connection.User?.FindFirst("sub")?.Value;

        string? UniqueId = connection.User.FindFirst(c => c.Type == "LOGIN_ID")?.Value;

        // Option 2: Use email claim
        // var userId = connection.User?.FindFirst(ClaimTypes.Email)?.Value;

        return UniqueId ?? string.Empty; // must not return null
    }
}
