using Furion.DatabaseAccessor;
using Furion.Extras.SmartFactoryIoT;
using Microsoft.Extensions.DependencyInjection;

namespace SmartFactoryIoT.EntityFramework.Core
{
    /// <summary>
    /// 数据库 / 仓储注册扩展
    /// </summary>
    public static class RepositoryServiceCollectionExtensions
    {
        /// <summary>
        /// 注册 Furion 多库（主/从）。迁移程序集为 SmartFactoryIoT.Database.Migrations。
        /// </summary>
        public static IServiceCollection AddSmartFactoryDatabase(this IServiceCollection services)
        {
            services.AddDatabaseAccessor(options =>
            {
                // 主库（写）—— 默认定位器 MasterDbContextLocator
                options.AddDbPool<MasterDbContext>(DbProvider.Npgsql);
                // 从库（读）
                options.AddDbPool<SlaveDbContext, SlaveDbContextLocator>(DbProvider.Npgsql);
            }, "SmartFactoryIoT.Database.Migrations");

            return services;
        }
    }
}
