using Serilog;
using Serilog.Events;

namespace SmartFactoryIoT.Web.Core
{
    /// <summary>
    /// Serilog 默认配置扩展。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目 <c>UseSerilogDefault()</c> 在此重建：
    /// info 按小时切割、warn/error 按天切割、统一保留 90 天。请按内网实际规则核对。
    /// </remarks>
    public static class SerilogExtensions
    {
        public static IHostBuilder UseSerilogDefault(this IHostBuilder builder)
        {
            return builder.UseSerilog((context, services, configuration) =>
            {
                configuration
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .WriteTo.Console()
                    // info 级别：按小时切割
                    .WriteTo.Logger(lc => lc
                        .Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Information)
                        .WriteTo.File(
                            path: "logs/info/info-.log",
                            rollingInterval: RollingInterval.Hour,
                            retainedFileCountLimit: 90 * 24,
                            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"))
                    // warn/error：按天切割
                    .WriteTo.Logger(lc => lc
                        .Filter.ByIncludingOnly(e => e.Level >= LogEventLevel.Warning)
                        .WriteTo.File(
                            path: "logs/error/error-.log",
                            rollingInterval: RollingInterval.Day,
                            retainedFileCountLimit: 90,
                            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"));
            });
        }
    }
}
