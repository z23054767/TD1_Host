using System.Net;
using System.Text.Json;

namespace TD1_Host.Middleware;

/// <summary>
/// 全局異常處理中介軟體，捕獲未處理的異常並返回統一的錯誤響應。
/// </summary>
public class GlobalExceptionMiddleware
{
    /// <summary>
    /// 下一個中介軟體委託，用於繼續處理請求管道中的下一個中介軟體。
    /// </summary>
    private readonly RequestDelegate _next;

    /// <summary>
    /// 構造函數，接受下一個中介軟體委託作為參數。
    /// </summary>
    /// <param name="next"></param>
    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// 異常處理邏輯，捕獲未處理的異常並返回統一的錯誤響應。
    /// </summary>
    /// <param name="context">HTTP 上下文</param>
    /// <returns></returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            string json = JsonSerializer.Serialize(new
            {
                success = false,
                message = "Unexpected error",
                detail = ex.Message
            });

            await context.Response.WriteAsync(json);
        }
    }
}