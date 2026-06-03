using Mapster;
using SmartFactoryIoT.EntityFramework.Core;
using SmartFactoryIoT.Web.Core.Filters;
using SmartFactoryIoT.Web.Core.Handlers;
using Yitter.IdGenerator;

namespace SmartFactoryIoT.Web.Core
{
    /// <summary>
    /// Furion 应用启动配置（由 Inject() 自动装配）。
    /// </summary>
    public class WebStartup : AppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            // 雪花 ID 初始化（[配置] WorkerId 多实例需唯一）
            var workerId = App.Configuration.GetValue<ushort?>("SnowId:WorkerId") ?? 1;
            YitIdHelper.SetIdGenerator(new IdGeneratorOptions(workerId));

            // Mapster 全局：Adapt 时忽略 Id 映射，避免 CreateOrUpdateDto 的默认 Id=0
            // 覆盖实体构造函数生成的雪花 Id（导致新增主键冲突）；
            // Update 走 FindAsync 取实体后再 Adapt，其 Id 已正确，不受影响。
            Mapster.TypeAdapterConfig.GlobalSettings.Default.IgnoreMember((member, side) => member.Name == "Id");

            // 多库（主/从）
            services.AddSmartFactoryDatabase();

            // 事件总线（设备故障/恢复等异步通知，订阅者见 Application/EventHandler）
            services.AddEventBus();

            // 跨域
            services.AddCorsAccessor();

            // JWT 鉴权（全局鉴权，[AllowAnonymous] 放行）
            services.AddJwt<JwtHandler>(enableGlobalAuthorize: true);

            // Redis（StackExchange 分布式缓存，[配置] 连接串见 appsettings）
            var redisConn = App.Configuration["Redis:ConnectionString"];
            if (!string.IsNullOrWhiteSpace(redisConn))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConn;
                });
            }

            services.AddControllers(options =>
                {
                    // 对外接口 MD5 签名验签
                    options.Filters.Add<RFIDApiVerification>();
                })
                .AddInjectWithUnifyResult()
                .AddNewtonsoftJson(o =>
                {
                    o.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                    o.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();

            app.UseRouting();
            app.UseCorsAccessor();

            app.UseAuthentication();
            app.UseAuthorization();

            // Swagger（默认前缀 api，访问 /api/index.html）
            app.UseInject();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
