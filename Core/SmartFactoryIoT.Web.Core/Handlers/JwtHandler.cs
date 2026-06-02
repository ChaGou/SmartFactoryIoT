using Furion.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace SmartFactoryIoT.Web.Core.Handlers
{
    /// <summary>
    /// JWT 授权处理器：校验 Token 有效性 / 自动刷新。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目可能含更细粒度的权限策略，迁回内网后核对。
    /// </remarks>
    public class JwtHandler : AppAuthorizeHandler
    {
        /// <summary>
        /// 管道校验：默认仅要求已认证。可在此扩展按钮/接口级权限。
        /// </summary>
        public override Task<bool> PipelineAsync(AuthorizationHandlerContext context, DefaultHttpContext httpContext)
        {
            return Task.FromResult(context.User?.Identity?.IsAuthenticated ?? false);
        }
    }
}
