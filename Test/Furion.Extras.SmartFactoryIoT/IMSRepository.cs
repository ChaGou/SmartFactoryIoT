using System;
using Furion.DatabaseAccessor;
using Furion.DependencyInjection;

namespace Furion.Extras.SmartFactoryIoT
{
    /// <summary>
    /// 主从仓储接口：写走主库，读走从库
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目存在同名接口，迁回内网后请用旧项目实现替换，确保定位器一致。
    /// </remarks>
    public interface IMSRepository
    {
        /// <summary>
        /// 主库仓储（写操作）
        /// </summary>
        IRepository<TEntity, MasterDbContextLocator> Master<TEntity>()
            where TEntity : class, IPrivateEntity, new();

        /// <summary>
        /// 从库仓储（读操作）
        /// </summary>
        IRepository<TEntity, SlaveDbContextLocator> Slave<TEntity>()
            where TEntity : class, IPrivateEntity, new();
    }

    /// <summary>
    /// 主从仓储实现
    /// </summary>
    public class MSRepository : IMSRepository, IScoped
    {
        private readonly IServiceProvider _serviceProvider;

        public MSRepository(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        public IRepository<TEntity, MasterDbContextLocator> Master<TEntity>()
            where TEntity : class, IPrivateEntity, new()
            => (IRepository<TEntity, MasterDbContextLocator>)_serviceProvider
                .GetService(typeof(IRepository<TEntity, MasterDbContextLocator>));

        /// <inheritdoc />
        public IRepository<TEntity, SlaveDbContextLocator> Slave<TEntity>()
            where TEntity : class, IPrivateEntity, new()
            => (IRepository<TEntity, SlaveDbContextLocator>)_serviceProvider
                .GetService(typeof(IRepository<TEntity, SlaveDbContextLocator>));
    }
}
