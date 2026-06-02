namespace SmartFactoryIoT.Application.Service.BaseData
{
    #region DTOs

    public class PlantPageInput : PageInputBase
    {
        public string PlantCode { get; set; }
        public string PlantName { get; set; }
        public string BaseCode { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class PlantDto
    {
        public long Id { get; set; }
        public string PlantCode { get; set; }
        public string PlantName { get; set; }
        public string BaseCode { get; set; }
        public bool IsEnable { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class PlantCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string PlantCode { get; set; }
        public string PlantName { get; set; }
        public string BaseCode { get; set; }
        public string Description { get; set; }
    }

    #endregion

    /// <summary>
    /// 厂房管理
    /// </summary>
    [ApiDescriptionSettings("基础数据", Name = "厂房", Order = 9)]
    [Route("/BasicData/Plant/")]
    public class PlantService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public PlantService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<PlantDto>> Page(PlantPageInput pageInput)
        {
            var query = _msRepository.Slave<BdPlantEntity>().AsQueryable()
                .Select(c => new PlantDto
                {
                    Id = c.Id,
                    PlantCode = c.PlantCode,
                    PlantName = c.PlantName,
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
        public async Task Create(PlantCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdPlantEntity>();
            entity.IsEnable = true;
            await _msRepository.Master<BdPlantEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(PlantCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdPlantEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(entity);
            await _msRepository.Master<BdPlantEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdPlantEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdPlantEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdPlantEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdPlantEntity>().UpdateAsync(list);
        }

        /// <summary>下拉：某基地下厂房代码+名称（不传基地则返回全部启用）</summary>
        [HttpGet("codes")]
        public async Task<List<NameWithCodeDto>> GetCodeNames(string baseCode)
        {
            var query = _msRepository.Slave<BdPlantEntity>().Where(c => c.IsEnable);
            if (!string.IsNullOrWhiteSpace(baseCode))
                query = query.Where(c => c.BaseCode == baseCode);

            return await query.Select(c => new NameWithCodeDto { Code = c.PlantCode, Name = c.PlantName })
                .Distinct().ToListAsync();
        }

        private async Task ValidateCreateOrUpdate(PlantCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.PlantCode) || string.IsNullOrWhiteSpace(request.PlantName))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            var baseInfo = await _msRepository.Slave<BdHomeBaseEntity>()
                .FirstOrDefaultAsync(c => c.BaseCode == request.BaseCode && c.IsEnable);
            if (baseInfo == null) throw Oops.Oh(BaseInfoErrorCodes.JD1000);

            if (await _msRepository.Slave<BdPlantEntity>().AnyAsync(c => c.PlantCode == request.PlantCode && c.Id != request.Id))
                throw Oops.Oh(PlantErrorCodes.CF1001, request.PlantCode);

            if (await _msRepository.Slave<BdPlantEntity>().AnyAsync(c => c.PlantName == request.PlantName && c.BaseCode == request.BaseCode && c.Id != request.Id))
                throw Oops.Oh(PlantErrorCodes.CF1002, request.PlantName);
        }
    }
}
