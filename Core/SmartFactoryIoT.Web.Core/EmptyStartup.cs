namespace SmartFactoryIoT.Web.Core
{
    /// <summary>
    /// 宿主空启动类。Furion 通过 <c>Inject()</c> 自动发现并装配 <see cref="WebStartup"/>，
    /// 因此此处保持空实现即可（参考旧项目 AutoDelivery）。
    /// </summary>
    public sealed class EmptyStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }
    }
}
