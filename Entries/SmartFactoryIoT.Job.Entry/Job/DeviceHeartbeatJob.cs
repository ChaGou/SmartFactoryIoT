using Furion.Schedule;
using Microsoft.Extensions.Logging;

namespace SmartFactoryIoT.Job.Entry.Job
{
    /// <summary>
    /// 示例任务：周期检查设备心跳（占位）。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目 Job（如 PushMessageJob/LightControllerJob 等）请按需迁移到此目录。
    /// 触发规则：每 60 秒执行一次。
    /// </remarks>
    [JobDetail("device_heartbeat", Description = "设备心跳检查", GroupName = "default")]
    [PeriodSeconds(60, TriggerId = "trigger_device_heartbeat", Description = "每60秒")]
    public class DeviceHeartbeatJob : IJob
    {
        private readonly ILogger<DeviceHeartbeatJob> _logger;

        public DeviceHeartbeatJob(ILogger<DeviceHeartbeatJob> logger)
        {
            _logger = logger;
        }

        public Task ExecuteAsync(JobExecutingContext context, CancellationToken stoppingToken)
        {
            // [内网补全] TODO: 扫描读卡器/终端心跳，超时置为离线并写设备异常日志。
            _logger.LogInformation("DeviceHeartbeatJob 执行于 {Time}", context.OccurrenceTime);
            return Task.CompletedTask;
        }
    }
}
