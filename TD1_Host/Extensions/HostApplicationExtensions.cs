using TD1_Host.Middleware;

namespace TD1_Host.Extensions;

public static class HostApplicationExtensions
{
    public static WebApplication UseTd1Host(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();
        
        return app;
    }
}