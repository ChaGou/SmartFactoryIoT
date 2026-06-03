using Furion.Extras.SmartFactoryIoT;
using Microsoft.EntityFrameworkCore;
using SmartFactoryIoT.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartFactoryIoT.Core.Entity.BaseData
{
    /// <summary>
    /// 基地
    /// </summary>
    [Table("ad_bd_home_base")]
    [Comment("基地")]
    public class BdHomeBaseEntity : DEntityBase
    {
        /// <summary>基地代码</summary>
        [MaxLength(30)]
        [Comment("基地代码")]
        public string BaseCode { get; set; }

        /// <summary>基地名称</summary>
        [MaxLength(100)]
        [Comment("基地名称")]
        public string BaseName { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }

    /// <summary>
    /// 厂房（隶属基地）
    /// </summary>
    [Table("ad_bd_plant")]
    [Comment("厂房")]
    public class BdPlantEntity : DEntityBase
    {
        /// <summary>厂房代码</summary>
        [MaxLength(30)]
        [Comment("厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>厂房名称</summary>
        [MaxLength(100)]
        [Comment("厂房名称")]
        public string PlantName { get; set; }

        /// <summary>所属基地代码</summary>
        [MaxLength(30)]
        [Comment("所属基地代码")]
        public string BaseCode { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }

    /// <summary>
    /// 门洞（隶属厂房）
    /// </summary>
    [Table("ad_bd_doorway")]
    [Comment("门洞")]
    public class BdDoorWayEntity : DEntityBase
    {
        /// <summary>门洞代码</summary>
        [MaxLength(30)]
        [Comment("门洞代码")]
        public string DoorWayCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>所属厂房代码</summary>
        [MaxLength(30)]
        [Comment("所属厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>所属基地代码</summary>
        [MaxLength(30)]
        [Comment("所属基地代码")]
        public string BaseCode { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }

    /// <summary>
    /// 工厂（隶属基地，独立维度）
    /// </summary>
    [Table("ad_bd_factory")]
    [Comment("工厂")]
    public class BdFactoryEntity : DEntityBase
    {
        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }

        /// <summary>工厂名称</summary>
        [MaxLength(100)]
        [Comment("工厂名称")]
        public string FactoryName { get; set; }

        /// <summary>所属基地代码</summary>
        [MaxLength(30)]
        [Comment("所属基地代码")]
        public string BaseCode { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }

    /// <summary>
    /// 系统用户
    /// </summary>
    [Table("ad_bd_user")]
    [Comment("系统用户")]
    public class BdUserEntity : DEntityBase
    {
        /// <summary>用户名/账号</summary>
        [MaxLength(50)]
        [Comment("用户名")]
        public string UserName { get; set; }

        /// <summary>密码（MD5/哈希存储）</summary>
        [MaxLength(128)]
        [Comment("密码")]
        public string Password { get; set; }

        /// <summary>真实姓名</summary>
        [MaxLength(50)]
        [Comment("真实姓名")]
        public string RealName { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;
    }

    /// <summary>
    /// 设备故障消息通知-设备映射（一个设备对应一条通知配置）
    /// </summary>
    [Table("ad_bd_message_notice_device")]
    [Comment("消息通知设备映射")]
    public class BdMessageNoticeDeviceEntity : DEntityBase
    {
        /// <summary>设备主键 Id</summary>
        [Comment("设备主键Id")]
        public long DeviceId { get; set; }

        /// <summary>设备类型</summary>
        [Comment("设备类型")]
        public DeviceTypeEnum DeviceType { get; set; }
    }

    /// <summary>
    /// 设备故障通知人（隶属某条 MessageNoticeDevice，记录被通知账号）
    /// </summary>
    [Table("ad_bd_message_notice")]
    [Comment("消息通知人")]
    public class MessageNoticeEntity : DEntityBase
    {
        /// <summary>所属消息通知设备映射 Id</summary>
        [Comment("所属消息通知设备映射Id")]
        public long MessageNoticeDeviceId { get; set; }

        /// <summary>被通知账号（对应 BdUserEntity.UserName）</summary>
        [MaxLength(50)]
        [Comment("被通知账号")]
        public string Account { get; set; }
    }
}
