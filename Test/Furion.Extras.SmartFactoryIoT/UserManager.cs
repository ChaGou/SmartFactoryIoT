using Furion.DependencyInjection;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Security.Claims;

namespace Furion.Extras.SmartFactoryIoT
{
    /// <summary>
    /// 当前登录用户上下文
    /// </summary>
    public interface IUserManager
    {
        /// <summary>用户 Id</summary>
        long UserId { get; }

        /// <summary>用户名/账号</summary>
        string UserName { get; }

        /// <summary>真实姓名</summary>
        string RealName { get; }

        /// <summary>是否已认证</summary>
        bool IsAuthenticated { get; }
    }

    /// <summary>
    /// 从 HttpContext / JWT Claims 解析当前用户
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目存在 UserManager，Claim 键名可能不同，迁回内网后请核对。
    /// </remarks>
    public class UserManager : IUserManager, IScoped
    {
        private readonly ClaimsPrincipal _user;

        public UserManager(IHttpContextAccessor httpContextAccessor)
        {
            _user = httpContextAccessor?.HttpContext?.User;
        }

        public bool IsAuthenticated => _user?.Identity?.IsAuthenticated ?? false;

        public long UserId
        {
            get
            {
                var raw = GetClaim(ClaimTypes.NameIdentifier) ?? GetClaim("UserId");
                return long.TryParse(raw, out var id) ? id : 0;
            }
        }

        public string UserName => GetClaim(ClaimTypes.Name) ?? GetClaim("UserName");

        public string RealName => GetClaim("RealName") ?? UserName;

        private string GetClaim(string type)
            => _user?.Claims?.FirstOrDefault(c => c.Type == type)?.Value;
    }
}
