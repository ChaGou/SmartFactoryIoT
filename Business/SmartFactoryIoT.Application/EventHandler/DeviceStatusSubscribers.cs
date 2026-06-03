using System.Collections.Generic;
using Furion.DatabaseAccessor;
using SmartFactoryIoT.Application.Service.Notice;

namespace SmartFactoryIoT.Application.EventHandler
{
    /// <summary>
    /// 设备故障（离线）订阅者：落库设备状态日志 + 发送故障通知。
    /// </summary>
    public class DeviceFaultSubscriber : IEventSubscriber, ISingleton
    {
        private readonly IServiceProvider _serviceProvider;

        public DeviceFaultSubscriber(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>设备离线：写 LogDeviceStatus + 故障通知</summary>
        [EventSubscribe(nameof(EventBusBusinessType.DeviceFaultMail))]
        public async Task OnDeviceFault(EventHandlerExecutingContext context)
        {
            if (context.Source.Payload is not List<LogDeviceStatusEntity> offlineDevices || !offlineDevices.Any())
            {
                return;
            }

            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IRepository<LogDeviceStatusEntity>>();
            await repository.InsertNowAsync(offlineDevices);

            var noticeService = scope.ServiceProvider.GetRequiredService<IExceptionNoticeService>();
            await noticeService.SendDeviceFaultNotice(offlineDevices);
        }
    }

    /// <summary>
    /// 设备恢复在线订阅者：发送恢复通知。
    /// </summary>
    public class DeviceFaultRecoverySubscriber : IEventSubscriber, ISingleton
    {
        private readonly IServiceProvider _serviceProvider;

        public DeviceFaultRecoverySubscriber(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>设备恢复在线通知</summary>
        [EventSubscribe(nameof(EventBusBusinessType.DeviceFaultRecovery))]
        public async Task OnDeviceRecovery(EventHandlerExecutingContext context)
        {
            if (context.Source.Payload is not List<NoticeDeviceRecoryDto> recoveryDevices || !recoveryDevices.Any())
            {
                return;
            }

            using var scope = _serviceProvider.CreateScope();
            var noticeService = scope.ServiceProvider.GetRequiredService<IExceptionNoticeService>();
            await noticeService.SendRecoveryNotice(recoveryDevices);
        }
    }
}
