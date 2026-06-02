namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class RFIDApplyPageInput : PageInputBase
    {
        public string ApplyNo { get; set; }
        public string FactoryCode { get; set; }
        public VehicleTypeEnum? VehicleType { get; set; }
        public LabelTypeEnum? LabelType { get; set; }
    }

    public class RFIDApplyDto
    {
        public long Id { get; set; }
        public string ApplyNo { get; set; }
        public string FactoryCode { get; set; }
        public int PrintLabelCount { get; set; }
        public VehicleTypeEnum VehicleType { get; set; }
        public LabelTypeEnum LabelType { get; set; }
        public string StartSerialCode { get; set; }
        public string EndSerialCode { get; set; }
        public string ApplyUser { get; set; }
        public DateTime? ApplyTime { get; set; }
    }

    /// <summary>RFID 申请请求（来自镭雕机上位机或页面新增）</summary>
    public class RFIDApplyRequest
    {
        public string FactoryCode { get; set; }
        public int PrintLabelCount { get; set; }
        public VehicleTypeEnum VehicleType { get; set; }
        public LabelTypeEnum LabelType { get; set; }
        public string ApplyUser { get; set; }
        public DateTime? ApplyTime { get; set; }
    }

    #endregion

    /// <summary>
    /// RFID 标签打印管理（对接镭雕机上位机：系统分配申请单号 + 起止流水码）
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "RFID标签打印", Order = 17)]
    [Route("/Device/RFIDApply/")]
    public class RFIDApplyService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public RFIDApplyService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<RFIDApplyDto>> Page(RFIDApplyPageInput pageInput)
        {
            var query = _msRepository.Slave<BoRFIDApplyEntity>().AsQueryable()
                .Select(c => new RFIDApplyDto
                {
                    Id = c.Id,
                    ApplyNo = c.ApplyNo,
                    FactoryCode = c.FactoryCode,
                    PrintLabelCount = c.PrintLabelCount,
                    VehicleType = c.VehicleType,
                    LabelType = c.LabelType,
                    StartSerialCode = c.StartSerialCode,
                    EndSerialCode = c.EndSerialCode,
                    ApplyUser = c.ApplyUser,
                    ApplyTime = c.ApplyTime,
                });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>页面手动新增申请（同样自动分配单号与流水码）</summary>
        [HttpPost("create")]
        public async Task<RFIDApplyDto> Create(RFIDApplyRequest request)
        {
            var entity = await CreateApplyInternal(request);
            return entity.Adapt<RFIDApplyDto>();
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BoRFIDApplyEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BoRFIDApplyEntity>().UpdateAsync(list);
        }

        /// <summary>
        /// 核心：创建 RFID 申请并分配单号 + 起止流水码。
        /// 供页面新增及 RFIDApiService（镭雕机上位机）共用。
        /// </summary>
        public async Task<BoRFIDApplyEntity> CreateApplyInternal(RFIDApplyRequest request)
        {
            if (request == null || request.PrintLabelCount <= 0)
                throw Oops.Oh(RFIDErrorCodes.RFID1001);

            var applyTime = request.ApplyTime ?? DateTime.Now;
            var applyNo = await GenerateApplyNoAsync(applyTime);
            var (startSerial, endSerial) = await AllocateSerialRangeAsync(request.PrintLabelCount);

            var entity = new BoRFIDApplyEntity
            {
                ApplyNo = applyNo,
                FactoryCode = request.FactoryCode,
                PrintLabelCount = request.PrintLabelCount,
                VehicleType = request.VehicleType,
                LabelType = request.LabelType,
                StartSerialCode = startSerial,
                EndSerialCode = endSerial,
                ApplyUser = request.ApplyUser,
                ApplyTime = applyTime,
            };

            await _msRepository.Master<BoRFIDApplyEntity>().InsertAsync(entity);
            return entity;
        }

        /// <summary>生成申请单号：yyyyMMdd + 4 位当日流水</summary>
        private async Task<string> GenerateApplyNoAsync(DateTime applyTime)
        {
            var datePart = applyTime.ToString("yyyyMMdd");
            var dayStart = applyTime.Date;
            var dayEnd = dayStart.AddDays(1);
            var todayCount = await _msRepository.Slave<BoRFIDApplyEntity>()
                .CountAsync(c => c.ApplyTime >= dayStart && c.ApplyTime < dayEnd);
            return $"{datePart}{(todayCount + 1):D4}";
        }

        /// <summary>分配流水码区间（基于已分配的最大截止流水码累加，12 位零填充）</summary>
        private async Task<(string start, string end)> AllocateSerialRangeAsync(int count)
        {
            // [复用-AutoDelivery] 旧项目若有独立流水码发号器（如 Redis 自增），请改用其实现保证并发安全。
            var maxEnd = await _msRepository.Slave<BoRFIDApplyEntity>()
                .Where(c => c.EndSerialCode != null && c.EndSerialCode != "")
                .OrderByDescending(c => c.EndSerialCode)
                .Select(c => c.EndSerialCode)
                .FirstOrDefaultAsync();

            long last = 0;
            if (!string.IsNullOrWhiteSpace(maxEnd) && long.TryParse(maxEnd, out var parsed))
                last = parsed;

            var startNum = last + 1;
            var endNum = last + count;
            return (startNum.ToString("D12"), endNum.ToString("D12"));
        }
    }
}
