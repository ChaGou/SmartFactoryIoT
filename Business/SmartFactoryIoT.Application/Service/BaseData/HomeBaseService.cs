namespace SmartFactoryIoT.Application.Service.BaseData
{
    #region DTOs

    /// <summary>基地分页查询入参</summary>
    public class HomeBasePageInput : PageInputBase
    {
        /// <summary>基地代码</summary>
        public string BaseCode { get; set; }
        /// <summary>基地名称</summary>
        public string BaseName { get; set; }
        /// <summary>是否启用</summary>
        public bool? IsEnable { get; set; }
    }

    /// <summary>基地展示</summary>
    public class HomeBaseDto
    {
        public long Id { get; set; }
        public string BaseCode { get; set; }
        public string BaseName { get; set; }
        public bool IsEnable { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    /// <summary>基地新增/编辑入参</summary>
    public class HomeBaseCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string BaseCode { get; set; }
        public string BaseName { get; set; }
        public string Description { get; set; }
    }

    #endregion

    /// <summary>
    /// 基地管理
    /// </summary>
    [ApiDescriptionSettings("基础数据", Name = "基地", Order = 10)]
    [Route("/BasicData/HomeBase/")]
    public class HomeBaseService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public HomeBaseService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<HomeBaseDto>> Page(HomeBasePageInput pageInput)
        {
            var query = _msRepository.Slave<BdHomeBaseEntity>().AsQueryable()
                .Select(c => new HomeBaseDto
                {
                    Id = c.Id,
                    BaseCode = c.BaseCode,
                    BaseName = c.BaseName,
                    IsEnable = c.IsEnable,
                    Description = c.Description,
                    CreatedTime = c.CreatedTime,
                    CreatedUserName = c.CreatedUserName,
                    UpdatedTime = c.UpdatedTime,
                    UpdatedUserName = c.UpdatedUserName,
                });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(HomeBaseCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdHomeBaseEntity>();
            entity.IsEnable = true;
            await _msRepository.Master<BdHomeBaseEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(HomeBaseCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdHomeBaseEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(entity);
            await _msRepository.Master<BdHomeBaseEntity>().UpdateAsync(entity);
        }

        /// <summary>删除（软删除）</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdHomeBaseEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdHomeBaseEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdHomeBaseEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdHomeBaseEntity>().UpdateAsync(list);
        }

        /// <summary>下拉：基地代码+名称</summary>
        [HttpGet("codes")]
        public async Task<List<NameWithCodeDto>> GetCodeNames()
        {
            return await _msRepository.Slave<BdHomeBaseEntity>().Where(c => c.IsEnable)
                .Select(c => new NameWithCodeDto { Code = c.BaseCode, Name = c.BaseName })
                .Distinct().ToListAsync();
        }

        private async Task ValidateCreateOrUpdate(HomeBaseCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.BaseCode) || string.IsNullOrWhiteSpace(request.BaseName))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            if (await _msRepository.Slave<BdHomeBaseEntity>().AnyAsync(c => c.BaseCode == request.BaseCode && c.Id != request.Id))
                throw Oops.Oh(BaseInfoErrorCodes.JD1001, request.BaseCode);

            if (await _msRepository.Slave<BdHomeBaseEntity>().AnyAsync(c => c.BaseName == request.BaseName && c.Id != request.Id))
                throw Oops.Oh(BaseInfoErrorCodes.JD1002, request.BaseName);
        }
    }
}
