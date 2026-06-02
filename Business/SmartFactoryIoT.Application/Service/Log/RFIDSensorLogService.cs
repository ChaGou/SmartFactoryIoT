namespace SmartFactoryIoT.Application.Service.Log
{
    #region DTOs

    public class RFIDSensorLogPageInput : PageInputBase
    {
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string TagCode { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }

    public class RFIDSensorLogDto
    {
        public long Id { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string SensorCode { get; set; }
        public string SensorIp { get; set; }
        public string SensorMac { get; set; }
        public string TagCode { get; set; }
        public int Rssi { get; set; }
        public DateTime? ReadTime { get; set; }
    }

    #endregion

    /// <summary>
    /// RFID 标签感应日志（只读，无维护按钮）
    /// </summary>
    [ApiDescriptionSettings("日志管理", Name = "RFID感应日志", Order = 40)]
    [Route("/Log/RFIDSensor/")]
    public class RFIDSensorLogService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public RFIDSensorLogService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<RFIDSensorLogDto>> Page(RFIDSensorLogPageInput pageInput)
        {
            var source = _msRepository.Slave<LogRFIDSensorEntity>().AsQueryable();
            if (pageInput.StartTime.HasValue)
                source = source.Where(c => c.ReadTime >= pageInput.StartTime.Value);
            if (pageInput.EndTime.HasValue)
                source = source.Where(c => c.ReadTime <= pageInput.EndTime.Value);

            var query = source.Select(c => new RFIDSensorLogDto
            {
                Id = c.Id,
                PlantCode = c.PlantCode,
                DoorWayName = c.DoorWayName,
                SensorCode = c.SensorCode,
                SensorIp = c.SensorIp,
                SensorMac = c.SensorMac,
                TagCode = c.TagCode,
                Rssi = c.Rssi,
                ReadTime = c.ReadTime,
            });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }
    }
}
