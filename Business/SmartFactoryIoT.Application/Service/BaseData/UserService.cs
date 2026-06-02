using Furion.DataEncryption;
using Microsoft.AspNetCore.Authorization;
using SmartFactoryIoT.Application.Utils;
using System.Security.Claims;

namespace SmartFactoryIoT.Application.Service.BaseData
{
    #region DTOs

    public class UserPageInput : PageInputBase
    {
        public string UserName { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class UserDto
    {
        public long Id { get; set; }
        public string UserName { get; set; }
        public string RealName { get; set; }
        public bool IsEnable { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class UserCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string UserName { get; set; }
        /// <summary>明文密码；新增必填，编辑留空则不修改密码</summary>
        public string Password { get; set; }
        public string RealName { get; set; }
    }

    public class LoginInput
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class LoginOutput
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string RealName { get; set; }
        public string Token { get; set; }
    }

    public class ChangePasswordInput
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }

    #endregion

    /// <summary>
    /// 用户管理（含登录、修改密码）
    /// </summary>
    [ApiDescriptionSettings("基础数据", Name = "用户", Order = 6)]
    [Route("/BasicData/User/")]
    public class UserService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;
        private readonly IUserManager _userManager;

        public UserService(IMSRepository msRepository, IUserManager userManager)
        {
            _msRepository = msRepository;
            _userManager = userManager;
        }

        /// <summary>登录（匿名）</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<LoginOutput> Login(LoginInput input)
        {
            var user = await _msRepository.Slave<BdUserEntity>()
                .FirstOrDefaultAsync(c => c.UserName == input.UserName);
            if (user == null || user.Password != MD5Helper.Hash(input.Password))
                throw Oops.Oh(UserErrorCodes.YH1002);
            if (!user.IsEnable)
                throw Oops.Oh(UserErrorCodes.YH1004);

            var token = JWTEncryption.Encrypt(new Dictionary<string, object>
            {
                { ClaimTypes.NameIdentifier, user.Id },
                { ClaimTypes.Name, user.UserName },
                { "RealName", user.RealName },
            });

            // 写入响应头，便于刷新 token
            if (App.HttpContext != null)
                App.HttpContext.Response.Headers["access-token"] = token;

            return new LoginOutput
            {
                UserId = user.Id,
                UserName = user.UserName,
                RealName = user.RealName,
                Token = token,
            };
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<UserDto>> Page(UserPageInput pageInput)
        {
            var query = _msRepository.Slave<BdUserEntity>().AsQueryable()
                .Select(c => new UserDto
                {
                    Id = c.Id,
                    UserName = c.UserName,
                    RealName = c.RealName,
                    IsEnable = c.IsEnable,
                    CreatedTime = c.CreatedTime,
                    CreatedUserName = c.CreatedUserName,
                    UpdatedTime = c.UpdatedTime,
                    UpdatedUserName = c.UpdatedUserName,
                });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(UserCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                throw Oops.Oh(CommonErrorCodes.COM1002);
            if (await _msRepository.Slave<BdUserEntity>().AnyAsync(c => c.UserName == request.UserName))
                throw Oops.Oh(UserErrorCodes.YH1001, request.UserName);

            var entity = new BdUserEntity
            {
                UserName = request.UserName,
                RealName = request.RealName,
                Password = MD5Helper.Hash(request.Password),
                IsEnable = true,
            };
            await _msRepository.Master<BdUserEntity>().InsertAsync(entity);
        }

        /// <summary>修改（密码留空则不变）</summary>
        [HttpPost("update")]
        public async Task Update(UserCreateOrUpdateDto request)
        {
            var entity = await _msRepository.Master<BdUserEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(UserErrorCodes.YH1000);
            if (await _msRepository.Slave<BdUserEntity>().AnyAsync(c => c.UserName == request.UserName && c.Id != request.Id))
                throw Oops.Oh(UserErrorCodes.YH1001, request.UserName);

            entity.UserName = request.UserName;
            entity.RealName = request.RealName;
            if (!string.IsNullOrWhiteSpace(request.Password))
                entity.Password = MD5Helper.Hash(request.Password);

            await _msRepository.Master<BdUserEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdUserEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(UserErrorCodes.YH1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdUserEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdUserEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(UserErrorCodes.YH1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdUserEntity>().UpdateAsync(list);
        }

        /// <summary>修改当前用户密码</summary>
        [HttpPost("changePassword")]
        public async Task ChangePassword(ChangePasswordInput input)
        {
            var entity = await _msRepository.Master<BdUserEntity>().FindAsync(_userManager.UserId);
            if (entity == null) throw Oops.Oh(UserErrorCodes.YH1000);
            if (entity.Password != MD5Helper.Hash(input.OldPassword))
                throw Oops.Oh(UserErrorCodes.YH1003);

            entity.Password = MD5Helper.Hash(input.NewPassword);
            await _msRepository.Master<BdUserEntity>().UpdateAsync(entity);
        }
    }
}
