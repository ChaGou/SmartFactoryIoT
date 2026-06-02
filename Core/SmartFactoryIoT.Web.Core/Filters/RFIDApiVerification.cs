using Furion.FriendlyException;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using SmartFactoryIoT.Core.ErrorCodes;
using SmartFactoryIoT.Core.Options;
using System;
using System.Security.Cryptography;
using System.Text;

namespace SmartFactoryIoT.Web.Core.Filters
{
    /// <summary>
    /// RFID / 镭雕机 / 读卡器 对外接口 MD5 签名验签过滤器。
    /// 仅对路径以 <c>/RFIDApi</c> 开头的请求生效。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目存在同名过滤器，签名串拼接规则可能不同；
    /// 本实现签名公式为：MD5(AppKey + Timestamp + Body + AppSecret)。
    /// 请与镭雕机上位机约定的规则核对后替换。
    ///
    /// 请求头约定：
    ///   appkey    : 应用标识
    ///   timestamp : Unix 秒级时间戳
    ///   sign      : 32 位小写 MD5 签名
    /// </remarks>
    public class RFIDApiVerification : IAsyncActionFilter
    {
        private const string PathPrefix = "/RFIDApi";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var request = context.HttpContext.Request;

            // 非对外接口直接放行
            if (!request.Path.HasValue ||
                !request.Path.Value.StartsWith(PathPrefix, StringComparison.OrdinalIgnoreCase))
            {
                await next();
                return;
            }

            var options = App.GetConfig<RFIDApiOptions>(RFIDApiOptions.Position) ?? new RFIDApiOptions();

            var appKey = request.Headers["appkey"].ToString();
            var timestamp = request.Headers["timestamp"].ToString();
            var sign = request.Headers["sign"].ToString();

            if (string.IsNullOrWhiteSpace(appKey) || string.IsNullOrWhiteSpace(timestamp) || string.IsNullOrWhiteSpace(sign))
                throw Oops.Oh(RFIDErrorCodes.RFID1000);

            if (appKey != options.AppKey)
                throw Oops.Oh(RFIDErrorCodes.RFID1000);

            // 时间戳校验
            if (!long.TryParse(timestamp, out var ts))
                throw Oops.Oh(RFIDErrorCodes.RFID1003);
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (Math.Abs(now - ts) > options.TimestampToleranceSeconds)
                throw Oops.Oh(RFIDErrorCodes.RFID1003);

            // Body：以 action 绑定参数的 JSON 作为签名体（避免重复读取请求流）
            var body = context.ActionArguments.Count > 0
                ? JsonConvert.SerializeObject(context.ActionArguments.Values.FirstOrDefault())
                : string.Empty;

            var expected = Md5($"{appKey}{timestamp}{body}{options.AppSecret}");
            if (!string.Equals(expected, sign, StringComparison.OrdinalIgnoreCase))
                throw Oops.Oh(RFIDErrorCodes.RFID1000);

            await next();
        }

        private static string Md5(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input ?? string.Empty));
            var sb = new StringBuilder(32);
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
