using TD1_Abstractions.Enums;
using TD1_Abstractions.Interfaces;

/// <summary>
/// 世界提供者，根據設定檔提供目前的世界類型 (TD1、永豐、上海)
/// </summary>
public class WorldProvider : IWorldProvider
{
    /// <summary>
    /// 設定檔
    /// </summary>
    private readonly IConfiguration _configuration;

    /// <summary>
    /// 建構式，注入設定檔
    /// </summary>
    /// <param name="configuration"></param>
    public WorldProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// 世界類型 (TD1、永豐、上海)
    /// </summary>
    public WorldType WorldID =>
        Enum.TryParse<WorldType>(_configuration["WorldType"], true, out var world) ? world : WorldType.TD1;
}