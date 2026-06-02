using Furion;
using SmartFactoryIoT.EntityFramework.Core;
using Yitter.IdGenerator;

namespace SmartFactoryIoT.Job.Entry
{
    /// <summary>
    /// 定时任务宿主启动配置（AppStartup，由 Inject 自动装配）。
    /// </summary>
    public class JobStartup : AppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            var workerId = App.Configuration.GetValue<ushort?>("SnowId:WorkerId") ?? 2;
            YitIdHelper.SetIdGenerator(new IdGeneratorOptions(workerId));

            // 数据库（Job 同样需要读写库）
            services.AddSmartFactoryDatabase();

            // Furion 调度：自动发现带 [JobDetail]/[PeriodSeconds] 的 IJob 实现
            services.AddSchedule();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Job 进程无需对外 HTTP 管道
        }
    }
}
