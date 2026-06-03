using SmartFactoryIoT.Application.Service.Notice;

namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class SensorPageInput : PageInputBase
    {
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public DeviceStatusEnum? Status { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class SensorDto
    {
        public long Id { get; set; }
        public string SensorCode { get; set; }
        public string SensorName { get; set; }
        public string Mac { get; set; }
        public string IP { get; set; }
        public string AssetNumber { get; set; }
        public string BaseCode { get; set; }
        public string BaseName { get; set; }
        public string PlantCode { get; set; }
        public string PlantName { get; set; }
        public string DoorWayCode { get; set; }
        public string DoorWayName { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public bool IsEnable { get; set; }
        /// <summary>故障通知人（逗号分隔）</summary>
        public string FaultNotifyUserName { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class SensorCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string SensorCode { get; set; }
        public string SensorName { get; set; }
        public string Mac { get; set; }
        public string IP { get; set; }
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayCode { get; set; }
        public string AssetNumber { get; set; }
    }

    #endregion

    /// <summary>
    /// 读卡器管理（对齐旧 AutoDelivery：多表 join 展示基地/厂房/门洞名 + 故障通知人）
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "读卡器", Order = 20)]
    [Route("/Device/Sensor/")]
    public class SensorService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;
        private readonly IExceptionNoticeService _deviceExceptionService;

        public SensorService(IMSRepository msRepository, IExceptionNoticeService deviceExceptionService)
        {
            _msRepository = msRepository;
            _deviceExceptionService = deviceExceptionService;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<SensorDto>> Page(SensorPageInput pageInput)
        {
            var query = from sensor in _msRepository.Slave<BdSensorEntity>().AsQueryable()
                        join baseTmp in _msRepository.Slave<BdHomeBaseEntity>().AsQueryable()
                            on sensor.BaseCode equals baseTmp.BaseCode into baseLeft
                        from baseInfo in baseLeft.DefaultIfEmpty()
                        join plantTmp in _msRepository.Slave<BdPlantEntity>().AsQueryable()
                            on sensor.PlantCode equals plantTmp.PlantCode into plantLeft
                        from plant in plantLeft.DefaultIfEmpty()
                        join doorwayTmp in _msRepository.Slave<BdDoorWayEntity>().AsQueryable()
                            on new { sensor.PlantCode, sensor.DoorWayCode }
                            equals new { doorwayTmp.PlantCode, doorwayTmp.DoorWayCode } into doorwayLeft
                        from doorway in doorwayLeft.DefaultIfEmpty()
                        select new SensorDto
                        {
                            Id = sensor.Id,
                            SensorCode = sensor.SensorCode,
                            SensorName = sensor.SensorName,
                            Mac = sensor.Mac,
                            IP = sensor.IP,
                            AssetNumber = sensor.AssetNumber,
                            BaseCode = sensor.BaseCode,
                            BaseName = baseInfo.BaseName,
                            PlantCode = sensor.PlantCode,
                            PlantName = plant.PlantName,
                            DoorWayCode = sensor.DoorWayCode,
                            DoorWayName = doorway.DoorWayName,
                            Status = sensor.Status,
                            IsEnable = sensor.IsEnable,
                            CreatedTime = sensor.CreatedTime,
                            CreatedUserName = sensor.CreatedUserName,
                            UpdatedTime = sensor.UpdatedTime,
                            UpdatedUserName = sensor.UpdatedUserName,
                        };

            var pageResult = await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);

            // 填充故障通知人（join MessageNoticeDevice + MessageNotice + User，避免在 SQL 中做 string.Join）
            var ids = pageResult.Items.Select(c => c.Id).ToList();
            var notifyUsers = await _deviceExceptionService.GetNotifyUser(ids);
            foreach (var row in pageResult.Items)
            {
                row.FaultNotifyUserName = string.Join(",",
                    notifyUsers.Where(c => c.DeviceId == row.Id).Select(c => c.UserName));
            }

            return pageResult;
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

        /// <summary>数据校验：基地/厂房/门洞 存在 + 编码、MAC 唯一</summary>
        private async Task ValidateCreateOrUpdate(SensorCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SensorCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            var baseInfo = await _msRepository.Slave<BdHomeBaseEntity>()
                .FirstOrDefaultAsync(c => c.BaseCode == request.BaseCode && c.IsEnable);
            if (baseInfo == null) throw Oops.Oh(BaseInfoErrorCodes.JD1000);

            var plant = await _msRepository.Slave<BdPlantEntity>()
                .FirstOrDefaultAsync(c => c.PlantCode == request.PlantCode && c.IsEnable);
            if (plant == null) throw Oops.Oh(PlantErrorCodes.CF1000, request.PlantCode);

            if (!string.IsNullOrWhiteSpace(request.DoorWayCode) &&
                !await _msRepository.Slave<BdDoorWayEntity>()
                    .AnyAsync(c => c.PlantCode == request.PlantCode && c.DoorWayCode == request.DoorWayCode && c.IsEnable))
                throw Oops.Oh(DoorwayErrorCodes.MD1001, plant.PlantName);

            if (await _msRepository.Slave<BdSensorEntity>().AnyAsync(c => c.SensorCode == request.SensorCode && c.Id != request.Id))
                throw Oops.Oh(SensorErrorCodes.DKQ1001, request.SensorCode);

            if (!string.IsNullOrWhiteSpace(request.Mac) &&
                await _msRepository.Slave<BdSensorEntity>().AnyAsync(c => c.Mac == request.Mac && c.Id != request.Id))
                throw Oops.Oh(DeviceErrorCodes.SB1002, request.Mac);
        }
    }
}
