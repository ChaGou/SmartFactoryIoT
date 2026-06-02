using Furion;
using Serilog;

namespace SmartFactoryIoT.Job.Entry
{
    /// <summary>
    /// 定时任务主程序入口（Windows 服务方式运行）。
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.Inject().UseStartup<JobHostStartup>();
                })
                .UseSerilog((ctx, cfg) => cfg
                    .WriteTo.Console()
                    .WriteTo.File("logs/job/job-.log",
                        rollingInterval: Serilog.RollingInterval.Day,
                        retainedFileCountLimit: 90));
    }

    /// <summary>
    /// 宿主空启动类（Furion 通过 Inject 自动装配 <see cref="JobStartup"/>）。
    /// </summary>
    public sealed class JobHostStartup
    {
        public void ConfigureServices(IServiceCollection services) { }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env) { }
    }
}
