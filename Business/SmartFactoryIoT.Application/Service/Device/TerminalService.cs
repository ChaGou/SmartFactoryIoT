namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class TerminalPageInput : PageInputBase
    {
        public string PlantCode { get; set; }
        public DeviceStatusEnum? Status { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class TerminalDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceBrand { get; set; }
        public string MacAddress { get; set; }
        public string DeviceIp { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public bool IsEnable { get; set; }
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public string Location { get; set; }
        public string FactoryCode { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class TerminalCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceBrand { get; set; }
        public string MacAddress { get; set; }
        public string DeviceIp { get; set; }
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public string Location { get; set; }
        public string FactoryCode { get; set; }
    }

    #endregion

    /// <summary>
    /// 自动终端绑定
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "自动终端", Order = 19)]
    [Route("/Device/Terminal/")]
    public class TerminalService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public TerminalService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<TerminalDto>> Page(TerminalPageInput pageInput)
        {
            var query = _msRepository.Slave<BdTerminalEntity>().AsQueryable()
                .Select(c => new TerminalDto
                {
                    Id = c.Id,
                    DeviceCode = c.DeviceCode,
                    DeviceBrand = c.DeviceBrand,
                    MacAddress = c.MacAddress,
                    DeviceIp = c.DeviceIp,
                    Status = c.Status,
                    IsEnable = c.IsEnable,
                    BaseCode = c.BaseCode,
                    PlantCode = c.PlantCode,
                    DoorWayName = c.DoorWayName,
                    Floor = c.Floor,
                    Location = c.Location,
                    FactoryCode = c.FactoryCode,
                    CreatedTime = c.CreatedTime,
                    CreatedUserName = c.CreatedUserName,
                    UpdatedTime = c.UpdatedTime,
                    UpdatedUserName = c.UpdatedUserName,
                });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(TerminalCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdTerminalEntity>();
            entity.IsEnable = true;
            entity.Status = DeviceStatusEnum.Offline;
            await _msRepository.Master<BdTerminalEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(TerminalCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdTerminalEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(TerminalErrorCodes.ZDZD1000);
            request.Adapt(entity);
            await _msRepository.Master<BdTerminalEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdTerminalEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(TerminalErrorCodes.ZDZD1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdTerminalEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdTerminalEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(TerminalErrorCodes.ZDZD1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdTerminalEntity>().UpdateAsync(list);
        }

        private async Task ValidateCreateOrUpdate(TerminalCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.DeviceCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);
            if (await _msRepository.Slave<BdTerminalEntity>().AnyAsync(c => c.DeviceCode == request.DeviceCode && c.Id != request.Id))
                throw Oops.Oh(TerminalErrorCodes.ZDZD1001, request.DeviceCode);
        }
    }
}
