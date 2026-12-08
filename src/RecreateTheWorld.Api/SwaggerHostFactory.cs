using Microsoft.Extensions.Hosting;

namespace RecreateTheWorld.Api;

/// <summary>
/// Cho phép Swashbuckle CLI dựng service container từ minimal hosting của Program.
/// Chỉ công cụ export OpenAPI dùng; không tham gia pipeline chạy API.
/// </summary>
public static class SwaggerHostFactory
{
    public static IHost CreateHost()
    {
        var builder = WebApplication.CreateBuilder(
            new WebApplicationOptions
            {
                EnvironmentName = Environments.Development,
                ContentRootPath = AppContext.BaseDirectory,
            }
        );

        Program.ConfigureServices(builder);

        return builder.Build();
    }
}
