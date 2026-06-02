namespace SmartFactoryIoT.Application.Service.Log
{
    #region DTOs

    public class DeviceExceptionLogPageInput : PageInputBase
    {
        public DeviceTypeEnum? DeviceType { get; set; }
        public string FactoryCode { get; set; }
        public CommonProcessStateEnum? FaultState { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }

    public class DeviceExceptionLogDto
    {
        public long Id { get; set; }
        public string AlarmNo { get; set; }
        public DeviceTypeEnum DeviceType { get; set; }
        public string DeviceIp { get; set; }
        public string MacAddress { get; set; }
        public string FactoryCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public CommonProcessStateEnum FaultState { get; set; }
        public DateTime? FaultTime { get; set; }
        public DateTime? RecoveryTime { get; set; }
        public long? FaultDuration { get; set; }
    }

    #endregion

    /// <summary>
    /// 设备异常日志（只读查询；提供可选的故障处理接口）
    /// </summary>
    [ApiDescriptionSettings("日志管理", Name = "设备异常日志", Order = 39)]
    [Route("/Log/DeviceException/")]
    public class DeviceExceptionLogService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public DeviceExceptionLogService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<DeviceExceptionLogDto>> Page(DeviceExceptionLogPageInput pageInput)
        {
            var source = _msRepository.Slave<LogDeviceExceptionEntity>().AsQueryable();
            if (pageInput.StartTime.HasValue)
                source = source.Where(c => c.FaultTime >= pageInput.StartTime.Value);
            if (pageInput.EndTime.HasValue)
                source = source.Where(c => c.FaultTime <= pageInput.EndTime.Value);

            var query = source.Select(c => new DeviceExceptionLogDto
            {
                Id = c.Id,
                AlarmNo = c.AlarmNo,
                DeviceType = c.DeviceType,
                DeviceIp = c.DeviceIp,
                MacAddress = c.MacAddress,
                FactoryCode = c.FactoryCode,
                DoorWayName = c.DoorWayName,
                Floor = c.Floor,
                FaultState = c.FaultState,
                FaultTime = c.FaultTime,
                RecoveryTime = c.RecoveryTime,
                FaultDuration = c.FaultDuration,
            });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>标记故障已处理（设置恢复时间与故障时长）</summary>
        [HttpPost("process")]
        public async Task Process(long[] ids)
        {
            var list = await _msRepository.Master<LogDeviceExceptionEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            var now = DateTime.Now;
            list.ForEach(b =>
            {
                b.FaultState = CommonProcessStateEnum.Processed;
                b.RecoveryTime = now;
                if (b.FaultTime.HasValue)
                    b.FaultDuration = (long)(now - b.FaultTime.Value).TotalSeconds;
            });
            await _msRepository.Master<LogDeviceExceptionEntity>().UpdateAsync(list);
        }
    }
}
