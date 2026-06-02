using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SmartFactoryIoT.Core;
using SmartFactoryIoT.EntityFramework.Core;

namespace SmartFactoryIoT.Database.Migrations
{
    /// <summary>
    /// 设计时上下文工厂，供 <c>dotnet ef migrations add</c> 使用。
    /// </summary>
    /// <remarks>
    /// 用法（在解决方案根目录执行）：
    /// dotnet ef migrations add Initial \
    ///   --project Core/SmartFactoryIoT.Database.Migrations \
    ///   --startup-project Entries/SmartFactoryIoT.Web.Entry \
    ///   --context MasterDbContext
    /// [配置] 下面的连接串仅用于设计时生成迁移，请按内网实际修改或改为从环境变量读取。
    /// </remarks>
    public class MasterDbContextFactory : IDesignTimeDbContextFactory<MasterDbContext>
    {
        public MasterDbContext CreateDbContext(string[] args)
        {
            var connectionString =
                "Host=127.0.0.1;Port=5432;Database=smart_factory_iot_dev;Username=postgres;Password=postgres;";

            var optionsBuilder = new DbContextOptionsBuilder<MasterDbContext>();
            optionsBuilder.UseNpgsql(connectionString, b =>
                b.MigrationsAssembly("SmartFactoryIoT.Database.Migrations")
                 .MigrationsHistoryTable("__ef_migrations_history", SystemConstants.Schema));

            return new MasterDbContext(optionsBuilder.Options);
        }
    }
}
