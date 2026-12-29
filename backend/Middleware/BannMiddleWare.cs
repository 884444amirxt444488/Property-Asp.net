
using System.Security.Claims;
using Npgsql;

public class BanCheckMiddleWare : IMiddleware
{
    private readonly DB db;

    public BanCheckMiddleWare(DB dB)
    {
        this.db = dB;
    }

    public async Task InvokeAsync(HttpContext httpContext, RequestDelegate requestDelegate)
    {
        if (httpContext.User.Identity?.IsAuthenticated != true)
        {
            await requestDelegate(httpContext);
            return;
        }

        string? UserIdClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? httpContext.User.FindFirstValue("sub");

        if (!long.TryParse(UserIdClaim, out long UserId))
        {
            httpContext.Response.StatusCode = 401;
            return;
        }

        await using NpgsqlConnection connection = db.CreateDatabaseConnection();
        await connection.OpenAsync();

        await using NpgsqlCommand command1 = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM ban WHERE user_id = @userid AND final_ban = TRUE)", connection);

        command1.Parameters.AddWithValue("userid", UserId);
        
        if ((bool)(await command1.ExecuteScalarAsync())!)
        {
            httpContext.Response.StatusCode = 403;
            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsJsonAsync(new
            {
                Message = "اکانت شما مسدود است"
            });

            return;
        }

        await requestDelegate(httpContext);
    }
}

