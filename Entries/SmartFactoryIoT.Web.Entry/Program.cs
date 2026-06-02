using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using SmartFactoryIoT.Web.Core;

namespace SmartFactoryIoT.Web.Entry
{
    /// <summary>
    /// Web 主程序入口（参考旧项目 AutoDelivery.Web.Entry/Program.cs）
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.Inject().UseStartup<EmptyStartup>();
                })
                .UseSerilogDefault();
    }
}
