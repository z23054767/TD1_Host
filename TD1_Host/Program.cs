using TD1_Api.DependencyInjection;
using TD1_Host.Extensions;
using TD1_Abstractions.Enums;
using SCSB_Api.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// 讀取目前世界
string? worldText = builder.Configuration["WorldType"];

// Host 基礎服務
builder.Services.AddHost(worldText);

WorldType world = Enum.TryParse<WorldType>(worldText, true, out var w)
    ? w
    : WorldType.TD1;

// 依世界決定載入哪個 API
switch (world)
{
    case WorldType.SCSB:
        builder.Services.AddScsbApi();
        break;

    default:
        builder.Services.AddTd1Api();
        break;
}

WebApplication app = builder.Build();

app.UseTd1Host();

app.Run();