using Microsoft.OpenApi.Models;
using TD1_Abstractions.Interfaces;

namespace TD1_Host.Extensions;

public static class HostServiceCollectionExtensions
{
    /// <summary>
    /// TD1 Host 應用程式新增必要的服務，包括控制器、Swagger 文件...等。
    /// </summary>
    /// <param name="services"></param>
    /// <param name="worldType"></param>
    /// <returns></returns>
    public static IServiceCollection AddHost(this IServiceCollection services, string worldType)
    {
        services.AddControllers();

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = $"{worldType} API",
                Version = "v1"
            });
        });

        services.AddSingleton<IWorldProvider, WorldProvider>();

        return services;
    }
}