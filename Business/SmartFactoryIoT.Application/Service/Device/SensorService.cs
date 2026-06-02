namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class SensorPageInput : PageInputBase
    {
        public string PlantCode { get; set; }
        public DeviceStatusEnum? Status { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class SensorDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string MacAddress { get; set; }
        public string DeviceIp { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public bool IsEnable { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public string FactoryCode { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class SensorCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string MacAddress { get; set; }
        public string DeviceIp { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public string FactoryCode { get; set; }
    }

    #endregion

    /// <summary>
    /// 读卡器管理
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "读卡器", Order = 20)]
    [Route("/Device/Sensor/")]
    public class SensorService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public SensorService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<SensorDto>> Page(SensorPageInput pageInput)
        {
            var query = _msRepository.Slave<BdSensorEntity>().AsQueryable()
                .Select(c => new SensorDto
                {
                    Id = c.Id,
                    DeviceCode = c.DeviceCode,
                    MacAddress = c.MacAddress,
                    DeviceIp = c.DeviceIp,
                    Status = c.Status,
                    IsEnable = c.IsEnable,
                    PlantCode = c.PlantCode,
                    DoorWayName = c.DoorWayName,
                    Floor = c.Floor,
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
        public async Task Create(SensorCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdSensorEntity>();
            entity.IsEnable = true;
            entity.Status = DeviceStatusEnum.Offline;
            await _msRepository.Master<BdSensorEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(SensorCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdSensorEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(SensorErrorCodes.DKQ1000);
            request.Adapt(entity);
            await _msRepository.Master<BdSensorEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdSensorEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(SensorErrorCodes.DKQ1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdSensorEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdSensorEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(SensorErrorCodes.DKQ1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdSensorEntity>().UpdateAsync(list);
        }

        /// <summary>变更读卡器上下线状态</summary>
        [HttpPost("changeStatus")]
        public async Task ChangeStatus(long[] ids, DeviceStatusEnum status)
        {
            var list = await _msRepository.Master<BdSensorEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(SensorErrorCodes.DKQ1000);
            list.ForEach(b => b.Status = status);
            await _msRepository.Master<BdSensorEntity>().UpdateAsync(list);
        }

        private async Task ValidateCreateOrUpdate(SensorCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.DeviceCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);
            if (await _msRepository.Slave<BdSensorEntity>().AnyAsync(c => c.DeviceCode == request.DeviceCode && c.Id != request.Id))
                throw Oops.Oh(SensorErrorCodes.DKQ1001, request.DeviceCode);
            if (!string.IsNullOrWhiteSpace(request.MacAddress) &&
                await _msRepository.Slave<BdSensorEntity>().AnyAsync(c => c.MacAddress == request.MacAddress && c.Id != request.Id))
                throw Oops.Oh(DeviceErrorCodes.SB1002, request.MacAddress);
        }
    }
}
