namespace SmartFactoryIoT.Application.Service.Statistics
{
    #region DTOs

    public class SensorReportPageInput : PageInputBase
    {
        public string DeviceCode { get; set; }
        public string SensorCode { get; set; }
        public string PlantCode { get; set; }
        public PostingTypeEnum? PostingType { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }

    public class SensorReportDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string SensorCode { get; set; }
        public string BaseName { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public DateTime? SensingTime { get; set; }
        public PostingTypeEnum PostingType { get; set; }
    }

    public class SensorReportCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public string SensorCode { get; set; }
        public string BaseName { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public DateTime? SensingTime { get; set; }
        public PostingTypeEnum PostingType { get; set; }
    }

    #endregion

    /// <summary>
    /// 读卡器上报数据
    /// </summary>
    [ApiDescriptionSettings("数据统计", Name = "读卡器上报", Order = 29)]
    [Route("/Statistics/SensorReport/")]
    public class SensorReportService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public SensorReportService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<SensorReportDto>> Page(SensorReportPageInput pageInput)
        {
            var source = _msRepository.Slave<BoSensorReportEntity>().AsQueryable();
            if (pageInput.StartTime.HasValue)
                source = source.Where(c => c.SensingTime >= pageInput.StartTime.Value);
            if (pageInput.EndTime.HasValue)
                source = source.Where(c => c.SensingTime <= pageInput.EndTime.Value);

            var query = source.Select(c => new SensorReportDto
            {
                Id = c.Id,
                DeviceCode = c.DeviceCode,
                SensorCode = c.SensorCode,
                BaseName = c.BaseName,
                PlantCode = c.PlantCode,
                DoorWayName = c.DoorWayName,
                Floor = c.Floor,
                SensingTime = c.SensingTime,
                PostingType = c.PostingType,
            });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(SensorReportCreateOrUpdateDto request)
        {
            var entity = request.Adapt<BoSensorReportEntity>();
            if (entity.SensingTime == null) entity.SensingTime = DateTime.Now;
            await _msRepository.Master<BoSensorReportEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(SensorReportCreateOrUpdateDto request)
        {
            var entity = await _msRepository.Master<BoSensorReportEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(entity);
            await _msRepository.Master<BoSensorReportEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BoSensorReportEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BoSensorReportEntity>().UpdateAsync(list);
        }
    }
}
