namespace SmartFactoryIoT.Application.Service.BaseData
{
    #region DTOs

    public class FactoryPageInput : PageInputBase
    {
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class FactoryDto
    {
        public long Id { get; set; }
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public string BaseCode { get; set; }
        public bool IsEnable { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class FactoryCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public string BaseCode { get; set; }
        public string Description { get; set; }
    }

    #endregion

    /// <summary>
    /// 工厂管理
    /// </summary>
    [ApiDescriptionSettings("基础数据", Name = "工厂", Order = 7)]
    [Route("/BasicData/Factory/")]
    public class FactoryService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public FactoryService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<FactoryDto>> Page(FactoryPageInput pageInput)
        {
            var query = _msRepository.Slave<BdFactoryEntity>().AsQueryable()
                .Select(c => new FactoryDto
                {
                    Id = c.Id,
                    FactoryCode = c.FactoryCode,
                    FactoryName = c.FactoryName,
                    BaseCode = c.BaseCode,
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
        public async Task Create(FactoryCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdFactoryEntity>();
            entity.IsEnable = true;
            await _msRepository.Master<BdFactoryEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(FactoryCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdFactoryEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(entity);
            await _msRepository.Master<BdFactoryEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdFactoryEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdFactoryEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdFactoryEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdFactoryEntity>().UpdateAsync(list);
        }

        /// <summary>下拉：工厂代码+名称</summary>
        [HttpGet("codes")]
        public async Task<List<NameWithCodeDto>> GetCodeNames()
        {
            return await _msRepository.Slave<BdFactoryEntity>().Where(c => c.IsEnable)
                .Select(c => new NameWithCodeDto { Code = c.FactoryCode, Name = c.FactoryName })
                .Distinct().ToListAsync();
        }

        private async Task ValidateCreateOrUpdate(FactoryCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.FactoryCode) || string.IsNullOrWhiteSpace(request.FactoryName))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            if (await _msRepository.Slave<BdFactoryEntity>().AnyAsync(c => c.FactoryCode == request.FactoryCode && c.Id != request.Id))
                throw Oops.Oh(FactoryErrorCodes.GC1001, request.FactoryCode);

            if (await _msRepository.Slave<BdFactoryEntity>().AnyAsync(c => c.FactoryName == request.FactoryName && c.Id != request.Id))
                throw Oops.Oh(FactoryErrorCodes.GC1002, request.FactoryName);
        }
    }
}
