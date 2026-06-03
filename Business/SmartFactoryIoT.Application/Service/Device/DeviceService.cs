namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class DevicePageInput : PageInputBase
    {
        public string BaseCode { get; set; }
        public string FactoryCode { get; set; }
        public string PlantCode { get; set; }
        public DeviceTypeEnum? Type { get; set; }
        public DeviceStatusEnum? Status { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class DeviceDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string Mac { get; set; }
        public string IP { get; set; }
        public DeviceTypeEnum Type { get; set; }
        public string AssetNumber { get; set; }
        public string BaseCode { get; set; }
        public string BaseName { get; set; }
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public string PlantCode { get; set; }
        public string PlantName { get; set; }
        public string DoorWayCode { get; set; }
        public string DoorWayName { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public bool IsEnable { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class DeviceCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string Mac { get; set; }
        public string IP { get; set; }
        public DeviceTypeEnum Type { get; set; }
        public string BaseCode { get; set; }
        public string FactoryCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayCode { get; set; }
        public string AssetNumber { get; set; }
    }

    #endregion

    /// <summary>
    /// 通用设备管理（三色灯、电视、引导灯等，对齐旧 AutoDelivery DeviceService）
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "三色灯、电视等", Order = 19)]
    [Route("/Device/Device/")]
    public class DeviceService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public DeviceService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<DeviceDto>> Page(DevicePageInput pageInput)
        {
            var query = from device in _msRepository.Slave<BdDeviceEntity>().AsQueryable()
                        join baseTmp in _msRepository.Slave<BdHomeBaseEntity>().AsQueryable()
                            on device.BaseCode equals baseTmp.BaseCode into baseLeft
                        from baseInfo in baseLeft.DefaultIfEmpty()
                        join factoryTmp in _msRepository.Slave<BdFactoryEntity>().AsQueryable()
                            on device.FactoryCode equals factoryTmp.FactoryCode into factoryLeft
                        from factory in factoryLeft.DefaultIfEmpty()
                        join plantTmp in _msRepository.Slave<BdPlantEntity>().AsQueryable()
                            on device.PlantCode equals plantTmp.PlantCode into plantLeft
                        from plant in plantLeft.DefaultIfEmpty()
                        join doorwayTmp in _msRepository.Slave<BdDoorWayEntity>().AsQueryable()
                            on new { device.PlantCode, device.DoorWayCode }
                            equals new { doorwayTmp.PlantCode, doorwayTmp.DoorWayCode } into doorwayLeft
                        from doorway in doorwayLeft.DefaultIfEmpty()
                        select new DeviceDto
                        {
                            Id = device.Id,
                            DeviceCode = device.DeviceCode,
                            DeviceName = device.DeviceName,
                            Mac = device.Mac,
                            IP = device.IP,
                            Type = device.Type,
                            AssetNumber = device.AssetNumber,
                            BaseCode = device.BaseCode,
                            BaseName = baseInfo.BaseName,
                            FactoryCode = device.FactoryCode,
                            FactoryName = factory.FactoryName,
                            PlantCode = device.PlantCode,
                            PlantName = plant.PlantName,
                            DoorWayCode = device.DoorWayCode,
                            DoorWayName = doorway.DoorWayName,
                            Status = device.Status,
                            IsEnable = device.IsEnable,
                            CreatedTime = device.CreatedTime,
                            CreatedUserName = device.CreatedUserName,
                            UpdatedTime = device.UpdatedTime,
                            UpdatedUserName = device.UpdatedUserName,
                        };

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(DeviceCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdDeviceEntity>();
            entity.IsEnable = true;
            entity.Status = DeviceStatusEnum.Offline;
            await _msRepository.Master<BdDeviceEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(DeviceCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdDeviceEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(DeviceErrorCodes.SB1000);
            request.Adapt(entity);
            await _msRepository.Master<BdDeviceEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdDeviceEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(DeviceErrorCodes.SB1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdDeviceEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdDeviceEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(DeviceErrorCodes.SB1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdDeviceEntity>().UpdateAsync(list);
        }

        /// <summary>数据校验：基地/厂房/工厂 存在 + 编码、名称唯一</summary>
        private async Task ValidateCreateOrUpdate(DeviceCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.DeviceCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            var baseInfo = await _msRepository.Slave<BdHomeBaseEntity>()
                .FirstOrDefaultAsync(c => c.BaseCode == request.BaseCode && c.IsEnable);
            if (baseInfo == null) throw Oops.Oh(BaseInfoErrorCodes.JD1000);

            var plant = await _msRepository.Slave<BdPlantEntity>()
                .FirstOrDefaultAsync(c => c.PlantCode == request.PlantCode && c.IsEnable);
            if (plant == null) throw Oops.Oh(PlantErrorCodes.CF1000, request.PlantCode);

            if (!string.IsNullOrWhiteSpace(request.FactoryCode) &&
                !await _msRepository.Slave<BdFactoryEntity>()
                    .AnyAsync(c => c.FactoryCode == request.FactoryCode && c.IsEnable))
                throw Oops.Oh(FactoryErrorCodes.GC1000);

            if (await _msRepository.Slave<BdDeviceEntity>().AnyAsync(c => c.DeviceCode == request.DeviceCode && c.Id != request.Id))
                throw Oops.Oh(DeviceErrorCodes.SB1001, request.DeviceCode);

            if (await _msRepository.Slave<BdDeviceEntity>().AnyAsync(c => c.DeviceName == request.DeviceName && c.Id != request.Id))
                throw Oops.Oh(DeviceErrorCodes.SB1003, request.DeviceName);
        }
    }
}
