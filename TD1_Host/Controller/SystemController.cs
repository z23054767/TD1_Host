using Microsoft.AspNetCore.Mvc;
using TD1_Abstractions.Contracts;
using TD1_Abstractions.Extensions;
using TD1_Abstractions.Interfaces;

namespace TD1_Host.Controllers;

/// <summary>
/// 系統相關 API
/// </summary>
[ApiController]
[Route("api/system")]
public class SystemController : ControllerBase
{
    /// <summary>
    /// 系統服務
    /// </summary>
    private readonly ISystemService _systemService;

    /// <summary>
    /// 建構式
    /// </summary>
    /// <param name="systemService">系統服務</param>
    public SystemController(ISystemService systemService)
    {
        _systemService = systemService;
    }

    /// <summary>
    /// 取得系統狀態
    /// </summary>
    /// <returns>系統狀態</returns>
    [HttpGet("status")]
    public ActionResult<ApiResponse<string>> GetStatus()
    {
        ApiResponse<string> result = _systemService.GetStatus();

        return StatusCode((int)result.ErrorCode.ToHttpStatusCode(), result);
    }
}