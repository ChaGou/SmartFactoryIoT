using Furion.DatabaseAccessor;
using Furion.Extras.SmartFactoryIoT;
using Microsoft.EntityFrameworkCore;
using SmartFactoryIoT.Core;

namespace SmartFactoryIoT.EntityFramework.Core
{
    /// <summary>
    /// 主库上下文（写）。连接串 DefaultConnection。
    /// </summary>
    [AppDbContext("DefaultConnection", DbProvider.Npgsql)]
    public class MasterDbContext : AppDbContext<MasterDbContext, MasterDbContextLocator>
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options)
        {
            // [配置] PostgreSQL 9.2.4 为老版本，不在连接关闭时重置（NoResetOnClose），
            // 真实开关请在连接串中设置 No Reset On Close=true。
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(SystemConstants.Schema);
            modelBuilder.UseSnakeCaseNaming();
        }
    }

    /// <summary>
    /// 从库上下文（读）。连接串 SlaveConnection。
    /// </summary>
    [AppDbContext("SlaveConnection", DbProvider.Npgsql)]
    public class SlaveDbContext : AppDbContext<SlaveDbContext, SlaveDbContextLocator>
    {
        public SlaveDbContext(DbContextOptions<SlaveDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(SystemConstants.Schema);
            modelBuilder.UseSnakeCaseNaming();
        }
    }
}
