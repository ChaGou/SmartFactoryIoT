using Furion.DatabaseAccessor;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Yitter.IdGenerator;

namespace Furion.Extras.SmartFactoryIoT
{
    /// <summary>
    /// 自定义实体基类（雪花 Id + 审计字段 + 软删除）
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 本类按 ref.md 给出的 AutoDelivery 样例实现，迁回内网后请核对是否一致。
    /// </remarks>
    public abstract class DEntityBase : DEntityBase<long, MasterDbContextLocator, SlaveDbContextLocator>
    {
        public DEntityBase()
        {
            Id = YitIdHelper.NextId();
        }
    }

    /// <summary>
    /// 多库定位器实体基类
    /// </summary>
    public abstract class DEntityBase<TKey, TDbContextLocator1, TDbContextLocator2> : PrivateEntityBase<TKey>
        where TDbContextLocator1 : class, IDbContextLocator
        where TDbContextLocator2 : class, IDbContextLocator
    {
    }

    /// <summary>
    /// 私有实体基类，定义统一审计字段
    /// </summary>
    public abstract class PrivateEntityBase<TKey> : IPrivateEntity
    {
        /// <summary>
        /// 主键 Id
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Comment("Id主键")]
        public virtual TKey Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Comment("创建时间")]
        public virtual DateTime? CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Comment("更新时间")]
        public virtual DateTime? UpdatedTime { get; set; }

        /// <summary>
        /// 创建者 Id
        /// </summary>
        [Comment("创建者Id")]
        public virtual long? CreatedUserId { get; set; }

        /// <summary>
        /// 创建者名称
        /// </summary>
        [Comment("创建者名称")]
        [MaxLength(20)]
        public virtual string CreatedUserName { get; set; }

        /// <summary>
        /// 修改者 Id
        /// </summary>
        [Comment("修改者Id")]
        public virtual long? UpdatedUserId { get; set; }

        /// <summary>
        /// 修改者名称
        /// </summary>
        [Comment("修改者名称")]
        [MaxLength(20)]
        public virtual string UpdatedUserName { get; set; }

        /// <summary>
        /// 软删除标记
        /// </summary>
        [JsonIgnore]
        [Comment("软删除标记")]
        public virtual bool IsDeleted { get; set; } = false;
    }

    /// <summary>
    /// 从库数据库上下文定位器（主库定位器 MasterDbContextLocator 使用 Furion 内置）
    /// </summary>
    public class SlaveDbContextLocator : IDbContextLocator
    {
    }
}
