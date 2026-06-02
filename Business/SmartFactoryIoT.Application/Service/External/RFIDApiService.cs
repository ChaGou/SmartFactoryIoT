using Microsoft.AspNetCore.Authorization;
using SmartFactoryIoT.Application.Service.Device;

namespace SmartFactoryIoT.Application.Service.External
{
    #region DTOs

    /// <summary>读卡器上报入参</summary>
    public class SensorReportInput
    {
        public string DeviceCode { get; set; }
        public string SensorCode { get; set; }
        public string BaseName { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayName { get; set; }
        public string Floor { get; set; }
        public string TagCode { get; set; }
        public string SensorIp { get; set; }
        public string SensorMac { get; set; }
        public int Rssi { get; set; }
        public PostingTypeEnum PostingType { get; set; }
        public DateTime? SensingTime { get; set; }
    }

    /// <summary>设备状态更新入参</summary>
    public class DeviceStatusInput
    {
        public DeviceTypeEnum DeviceType { get; set; }
        public string DeviceCode { get; set; }
        public string MacAddress { get; set; }
        public DeviceStatusEnum Status { get; set; }
    }

    /// <summary>RFID 申请结果</summary>
    public class RFIDApplyResult
    {
        public string ApplyNo { get; set; }
        public string StartSerialCode { get; set; }
        public string EndSerialCode { get; set; }
    }

    /// <summary>产线物料绑定上报</summary>
    public class MaterialBindInput
    {
        public string DeviceCode { get; set; }
        public string SensorCode { get; set; }
        public string SnCode { get; set; }
        public int Quantity { get; set; }
        public DateTime? ReportTime { get; set; }
    }

    #endregion

    /// <summary>
    /// 对外接口（读卡器 / 镭雕机 / 产线工控机）。
    /// 鉴权方式：MD5 签名（AppKey + Timestamp + Body），由全局过滤器 RFIDApiVerification 校验，
    /// 因此此处标注 [AllowAnonymous] 跳过 JWT。
    /// </summary>
    [AllowAnonymous]
    [ApiDescriptionSettings("对外接口", Name = "RFIDApi", Order = 50)]
    [Route("/RFIDApi/")]
    public class RFIDApiService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;
        private readonly RFIDApplyService _rfidApplyService;
        private readonly IMesRemoteService _mesRemoteService;

        public RFIDApiService(
            IMSRepository msRepository,
            RFIDApplyService rfidApplyService,
            IMesRemoteService mesRemoteService)
        {
            _msRepository = msRepository;
            _rfidApplyService = rfidApplyService;
            _mesRemoteService = mesRemoteService;
        }

        /// <summary>读卡器上报：写入上报数据 + 感应日志</summary>
        [HttpPost("sensorReport")]
        public async Task SensorReport(SensorReportInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.SensorCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            var now = input.SensingTime ?? DateTime.Now;

            var report = new BoSensorReportEntity
            {
                DeviceCode = input.DeviceCode,
                SensorCode = input.SensorCode,
                BaseName = input.BaseName,
                PlantCode = input.PlantCode,
                DoorWayName = input.DoorWayName,
                Floor = input.Floor,
                SensingTime = now,
                PostingType = input.PostingType,
            };
            await _msRepository.Master<BoSensorReportEntity>().InsertAsync(report);

            var log = new LogRFIDSensorEntity
            {
                PlantCode = input.PlantCode,
                DoorWayName = input.DoorWayName,
                SensorCode = input.SensorCode,
                SensorIp = input.SensorIp,
                SensorMac = input.SensorMac,
                TagCode = input.TagCode,
                Rssi = input.Rssi,
                ReadTime = now,
            };
            await _msRepository.Master<LogRFIDSensorEntity>().InsertAsync(log);
        }

        /// <summary>设备状态更新（读卡器 / 自动终端 上下线、故障）</summary>
        [HttpPost("deviceStatus")]
        public async Task UpdateDeviceStatus(DeviceStatusInput input)
        {
            if (input.DeviceType == DeviceTypeEnum.Terminal)
            {
                var terminal = await _msRepository.Master<BdTerminalEntity>()
                    .FirstOrDefaultAsync(c => c.DeviceCode == input.DeviceCode || c.MacAddress == input.MacAddress);
                if (terminal == null) throw Oops.Oh(TerminalErrorCodes.ZDZD1000);
                terminal.Status = input.Status;
                await _msRepository.Master<BdTerminalEntity>().UpdateAsync(terminal);
            }
            else
            {
                var sensor = await _msRepository.Master<BdSensorEntity>()
                    .FirstOrDefaultAsync(c => c.DeviceCode == input.DeviceCode || c.MacAddress == input.MacAddress);
                if (sensor == null) throw Oops.Oh(SensorErrorCodes.DKQ1000);
                sensor.Status = input.Status;
                await _msRepository.Master<BdSensorEntity>().UpdateAsync(sensor);
            }

            // 故障状态时记录设备异常日志
            if (input.Status == DeviceStatusEnum.Fault)
            {
                await _msRepository.Master<LogDeviceExceptionEntity>().InsertAsync(new LogDeviceExceptionEntity
                {
                    AlarmNo = await GenerateAlarmNoAsync(DateTime.Now),
                    DeviceType = input.DeviceType,
                    MacAddress = input.MacAddress,
                    FaultState = CommonProcessStateEnum.Unprocessed,
                    FaultTime = DateTime.Now,
                });
            }
        }

        /// <summary>镭雕机上位机申请 RFID 标签流水码（系统分配单号 + 起止流水码）</summary>
        [HttpPost("rfidApply")]
        public async Task<RFIDApplyResult> RFIDApply(RFIDApplyRequest input)
        {
            var entity = await _rfidApplyService.CreateApplyInternal(input);
            return new RFIDApplyResult
            {
                ApplyNo = entity.ApplyNo,
                StartSerialCode = entity.StartSerialCode,
                EndSerialCode = entity.EndSerialCode,
            };
        }

        /// <summary>产线工控机物料绑定上报（并向 MES 换取物料箱标签）</summary>
        [HttpPost("materialBind")]
        public async Task MaterialBind(MaterialBindInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.SnCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);

            var boxLabel = await _mesRemoteService.GetMaterialBoxLabelAsync(input.SnCode, input.DeviceCode);

            await _msRepository.Master<BoMaterialBindEntity>().InsertAsync(new BoMaterialBindEntity
            {
                DeviceCode = input.DeviceCode,
                SensorCode = input.SensorCode,
                SnCode = input.SnCode,
                Quantity = input.Quantity,
                ReportTime = input.ReportTime ?? DateTime.Now,
                MaterialBoxLabel = boxLabel,
            });
        }

        /// <summary>生成告警编号：yyyyMMdd + 4 位当日流水</summary>
        private async Task<string> GenerateAlarmNoAsync(DateTime time)
        {
            var datePart = time.ToString("yyyyMMdd");
            var dayStart = time.Date;
            var dayEnd = dayStart.AddDays(1);
            var count = await _msRepository.Slave<LogDeviceExceptionEntity>()
                .CountAsync(c => c.FaultTime >= dayStart && c.FaultTime < dayEnd);
            return $"{datePart}{(count + 1):D4}";
        }
    }
}
