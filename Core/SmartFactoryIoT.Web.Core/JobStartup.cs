using SmartFactoryIoT.EntityFramework.Core;

namespace SmartFactoryIoT.Web.Core
{
    /// <summary>
    /// 定时任务宿主启动配置（供 SmartFactoryIoT.Job.Entry 以 Windows 服务方式运行）。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目 Job 启动可能注册了更多基础设施，迁回内网核对。
    /// </remarks>
    public class JobStartup : AppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            // 数据库（Job 同样需要读写库）
            services.AddSmartFactoryDatabase();

            // Furion 调度：自动发现带 [JobDetail]/[Trigger] 的 IJob 实现
            services.AddSchedule();
        }
    }
}
