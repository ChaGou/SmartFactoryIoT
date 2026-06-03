using System.Collections.Generic;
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
        private readonly IEventPublisher _eventPublisher;
        private readonly ILogger<RFIDApiService> _log;

        public RFIDApiService(
            IMSRepository msRepository,
            RFIDApplyService rfidApplyService,
            IMesRemoteService mesRemoteService,
            IEventPublisher eventPublisher,
            ILogger<RFIDApiService> log)
        {
            _msRepository = msRepository;
            _rfidApplyService = rfidApplyService;
            _mesRemoteService = mesRemoteService;
            _eventPublisher = eventPublisher;
            _log = log;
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

        /// <summary>
        /// 更新设备信息（读卡器 / 三色灯 / 引导灯 / 电视 上下线）。
        /// 离线→记录状态日志并异步发送故障通知；恢复在线→异步发送恢复通知。
        /// 对齐旧 AutoDelivery 的 UpdateDeviceInfo。
        /// </summary>
        [HttpPost("updateDeviceInfo")]
        public async Task UpdateDeviceInfo(List<DeviceInfoDto> requestBody)
        {
            if (requestBody == null || !requestBody.Any())
            {
                _log.LogWarning($"{nameof(UpdateDeviceInfo)} 请求参数为空");
                return;
            }

            var offlineDeviceLogEntities = new List<LogDeviceStatusEntity>(); // 离线设备
            var recoveryDeviceNoticeDtos = new List<NoticeDeviceRecoryDto>();  // 恢复在线设备
            var now = DateTime.Now;

            var grouped = requestBody.GroupBy(d => d.Type).ToDictionary(d => d.Key, d => d.ToList());
            foreach (var item in grouped)
            {
                var macAddrs = item.Value.Select(c => c.Mac).ToList();
                switch (item.Key)
                {
                    case DeviceTypeEnum.CardReader:
                        var cardReaders = await (from cardReader in _msRepository.Master<BdSensorEntity>()
                                                     .Where(c => macAddrs.Contains(c.Mac))
                                                 join plantTmp in _msRepository.Master<BdPlantEntity>().AsQueryable()
                                                     on cardReader.PlantCode equals plantTmp.PlantCode into plantLeft
                                                 from plant in plantLeft.DefaultIfEmpty()
                                                 join doorwayTmp in _msRepository.Master<BdDoorWayEntity>().AsQueryable()
                                                     on new { cardReader.PlantCode, cardReader.DoorWayCode }
                                                     equals new { doorwayTmp.PlantCode, doorwayTmp.DoorWayCode } into doorwayLeft
                                                 from doorway in doorwayLeft.DefaultIfEmpty()
                                                 select new { cardReader, doorway }).ToListAsync();

                        cardReaders.ForEach(c =>
                        {
                            var device = item.Value.FirstOrDefault(d => d.Mac == c.cardReader.Mac);
                            if (device == null) return;
                            if (device.IP == c.cardReader.IP && device.Status == c.cardReader.Status) return;

                            if (c.cardReader.Status == DeviceStatusEnum.Online && device.Status == DeviceStatusEnum.Offline)
                            {
                                offlineDeviceLogEntities.Add(new LogDeviceStatusEntity
                                {
                                    DeviceId = c.cardReader.Id,
                                    Type = DeviceTypeEnum.CardReader,
                                    DeviceCode = c.cardReader.SensorCode,
                                    DeviceName = c.cardReader.SensorName,
                                    BaseCode = c.cardReader.BaseCode,
                                    PlantCode = c.cardReader.PlantCode,
                                    AssetNumber = c.cardReader.AssetNumber,
                                    AlarmNumber = 0, // 此处暂不生成故障编号，待事件处理
                                    DoorWayCode = c.doorway != null ? c.doorway.DoorWayCode : null,
                                    DoorWayName = c.doorway != null ? c.doorway.DoorWayName : null,
                                    FactoryCode = null,
                                    Status = DeviceStatusEnum.Offline,
                                    ProcessState = CommonProcessStateEnum.UnProcess,
                                    Mac = c.cardReader.Mac,
                                    IP = c.cardReader.IP,
                                    StartTime = now,
                                    Description = DeviceStatusEnum.Offline.GetDescription(),
                                });
                            }
                            else if (c.cardReader.Status == DeviceStatusEnum.Offline && device.Status == DeviceStatusEnum.Online)
                            {
                                recoveryDeviceNoticeDtos.Add(new NoticeDeviceRecoryDto { Mac = device.Mac, Type = device.Type });
                            }

                            c.cardReader.IP = device.IP;
                            c.cardReader.Status = device.Status;
                        });
                        break;

                    case DeviceTypeEnum.TriColorLight:
                        var triColorLights = await _msRepository.Master<TriColorLightEntity>()
                            .Where(c => macAddrs.Contains(c.MacAddress) && !c.IsDeleted)
                            .ToListAsync();

                        triColorLights.ForEach(c =>
                        {
                            var device = item.Value.FirstOrDefault(d => d.Mac == c.MacAddress);
                            if (device == null) return;

                            var newStatus = device.Status == DeviceStatusEnum.Online
                                ? TriColorLightOnlineStatusEnum.Online
                                : TriColorLightOnlineStatusEnum.Offline;
                            if (device.IP == c.DeviceIp && newStatus == c.DeviceStatus) return;

                            if (c.DeviceStatus == TriColorLightOnlineStatusEnum.Online
                                && newStatus == TriColorLightOnlineStatusEnum.Offline)
                            {
                                offlineDeviceLogEntities.Add(new LogDeviceStatusEntity
                                {
                                    DeviceId = c.Id,
                                    Type = DeviceTypeEnum.TriColorLight,
                                    DeviceCode = c.DeviceCode,
                                    DeviceName = c.DeviceCode,
                                    PlantCode = c.WorkshopName,
                                    AlarmNumber = 0,
                                    Status = DeviceStatusEnum.Offline,
                                    ProcessState = CommonProcessStateEnum.UnProcess,
                                    Mac = c.MacAddress,
                                    IP = c.DeviceIp,
                                    StartTime = now,
                                    Description = DeviceStatusEnum.Offline.GetDescription(),
                                });
                            }
                            else if (c.DeviceStatus == TriColorLightOnlineStatusEnum.Offline
                                && newStatus == TriColorLightOnlineStatusEnum.Online)
                            {
                                recoveryDeviceNoticeDtos.Add(new NoticeDeviceRecoryDto { Mac = device.Mac, Type = device.Type });
                            }

                            c.DeviceIp = device.IP;
                            c.DeviceStatus = newStatus;
                        });
                        break;

                    case DeviceTypeEnum.GuidingLight:
                    case DeviceTypeEnum.TV:
                        var typeKey = item.Key;
                        var devices = await (from gl in _msRepository.Master<BdDeviceEntity>()
                                                 .Where(c => c.Type == typeKey && macAddrs.Contains(c.Mac))
                                             join factoryTmp in _msRepository.Master<BdFactoryEntity>().AsQueryable()
                                                 on gl.FactoryCode equals factoryTmp.FactoryCode into factoryLeft
                                             from factory in factoryLeft.DefaultIfEmpty()
                                             select new { gl, factory }).ToListAsync();

                        devices.ForEach(c =>
                        {
                            var device = item.Value.FirstOrDefault(d => d.Mac == c.gl.Mac);
                            if (device == null) return;
                            if (device.IP == c.gl.IP && device.Status == c.gl.Status) return;

                            if (c.gl.Status == DeviceStatusEnum.Online && device.Status == DeviceStatusEnum.Offline)
                            {
                                offlineDeviceLogEntities.Add(new LogDeviceStatusEntity
                                {
                                    DeviceId = c.gl.Id,
                                    Type = typeKey,
                                    DeviceCode = c.gl.DeviceCode,
                                    DeviceName = c.gl.DeviceName,
                                    BaseCode = c.gl.BaseCode,
                                    PlantCode = c.gl.PlantCode,
                                    DoorWayCode = c.gl.DoorWayCode,
                                    AssetNumber = c.gl.AssetNumber,
                                    AlarmNumber = 0,
                                    FactoryCode = c.factory != null ? c.factory.FactoryCode : c.gl.FactoryCode,
                                    Status = DeviceStatusEnum.Offline,
                                    ProcessState = CommonProcessStateEnum.UnProcess,
                                    Mac = c.gl.Mac,
                                    IP = c.gl.IP,
                                    StartTime = now,
                                    Description = DeviceStatusEnum.Offline.GetDescription(),
                                });
                            }
                            else if (c.gl.Status == DeviceStatusEnum.Offline && device.Status == DeviceStatusEnum.Online)
                            {
                                recoveryDeviceNoticeDtos.Add(new NoticeDeviceRecoryDto { Mac = device.Mac, Type = device.Type });
                            }

                            c.gl.IP = device.IP;
                            c.gl.Status = device.Status;
                        });
                        break;

                    default:
                        break;
                }
            }

            // 统一保存主库上下文中跟踪到的设备 IP/状态变更
            await _msRepository.Master<BdSensorEntity>().SaveNowAsync();

            // 离线设备：异步落库状态日志 + 故障通知
            if (offlineDeviceLogEntities.Any())
            {
                await _eventPublisher.PublishDelayAsync(
                    new ChannelEventSource(nameof(EventBusBusinessType.DeviceFaultMail), offlineDeviceLogEntities), 500);
            }

            // 恢复在线设备：异步恢复通知
            if (recoveryDeviceNoticeDtos.Any())
            {
                await _eventPublisher.PublishDelayAsync(
                    new ChannelEventSource(nameof(EventBusBusinessType.DeviceFaultRecovery), recoveryDeviceNoticeDtos), 500);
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
    }
}
