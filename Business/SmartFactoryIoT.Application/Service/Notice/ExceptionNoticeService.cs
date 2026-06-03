using System.Collections.Generic;

namespace SmartFactoryIoT.Application.Service.Notice
{
    /// <summary>
    /// 设备异常 / 故障通知服务。
    /// </summary>
    public interface IExceptionNoticeService
    {
        /// <summary>
        /// 按设备 Id 批量获取故障通知人（设备 Id → 通知人姓名）。
        /// 关联 BdMessageNoticeDeviceEntity + MessageNoticeEntity + BdUserEntity。
        /// </summary>
        Task<List<DeviceNotifyUserDto>> GetNotifyUser(List<long> deviceIds);

        /// <summary>设备离线故障通知（邮件 / 短信）。</summary>
        Task SendDeviceFaultNotice(List<LogDeviceStatusEntity> offlineDevices);

        /// <summary>设备恢复在线通知。</summary>
        Task SendRecoveryNotice(List<NoticeDeviceRecoryDto> recoveryDevices);
    }

    /// <summary>
    /// 设备异常 / 故障通知服务实现。
    /// </summary>
    public class ExceptionNoticeService : IExceptionNoticeService, ITransient
    {
        private readonly IMSRepository _msRepository;
        private readonly ILogger<ExceptionNoticeService> _log;

        public ExceptionNoticeService(IMSRepository msRepository, ILogger<ExceptionNoticeService> log)
        {
            _msRepository = msRepository;
            _log = log;
        }

        /// <inheritdoc />
        public async Task<List<DeviceNotifyUserDto>> GetNotifyUser(List<long> deviceIds)
        {
            if (deviceIds == null || !deviceIds.Any())
            {
                return new List<DeviceNotifyUserDto>();
            }

            // SysUser 在本骨架复用 BdUserEntity：Account ↔ UserName，姓名取 RealName。
            var query = from noticeDevice in _msRepository.Slave<BdMessageNoticeDeviceEntity>().AsQueryable()
                        where deviceIds.Contains(noticeDevice.DeviceId)
                        join notice in _msRepository.Slave<MessageNoticeEntity>().AsQueryable()
                            on noticeDevice.Id equals notice.MessageNoticeDeviceId
                        join user in _msRepository.Slave<BdUserEntity>().AsQueryable()
                            on notice.Account equals user.UserName
                        select new DeviceNotifyUserDto
                        {
                            DeviceId = noticeDevice.DeviceId,
                            UserName = user.RealName,
                        };

            return await query.ToListAsync();
        }

        /// <inheritdoc />
        public Task SendDeviceFaultNotice(List<LogDeviceStatusEntity> offlineDevices)
        {
            // [内网补全] 真实的邮件 / 短信发送对接（EDM / Sms 接口）请在内网补全。
            if (offlineDevices != null && offlineDevices.Any())
            {
                _log.LogWarning($"设备离线告警，共 {offlineDevices.Count} 台：" +
                    string.Join(",", offlineDevices.Select(c => $"{c.DeviceCode}({c.Mac})")));
            }
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task SendRecoveryNotice(List<NoticeDeviceRecoryDto> recoveryDevices)
        {
            // [内网补全] 设备恢复在线通知对接请在内网补全。
            if (recoveryDevices != null && recoveryDevices.Any())
            {
                _log.LogInformation($"设备恢复在线，共 {recoveryDevices.Count} 台：" +
                    string.Join(",", recoveryDevices.Select(c => c.Mac)));
            }
            return Task.CompletedTask;
        }
    }
}
