using Furion.Extras.SmartFactoryIoT;
using Microsoft.EntityFrameworkCore;
using SmartFactoryIoT.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartFactoryIoT.Core.Entity.Device
{
    /// <summary>
    /// 读卡器
    /// </summary>
    [Table("ad_bd_sensor")]
    [Comment("读卡器")]
    public class BdSensorEntity : DEntityBase
    {
        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string DeviceCode { get; set; }

        /// <summary>MAC 地址</summary>
        [MaxLength(50)]
        [Comment("MAC地址")]
        public string MacAddress { get; set; }

        /// <summary>设备 IP</summary>
        [MaxLength(50)]
        [Comment("设备IP")]
        public string DeviceIp { get; set; }

        /// <summary>设备状态</summary>
        [Comment("设备状态")]
        public DeviceStatusEnum Status { get; set; } = DeviceStatusEnum.Offline;

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>厂房代码</summary>
        [MaxLength(30)]
        [Comment("厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>楼层</summary>
        [MaxLength(30)]
        [Comment("楼层")]
        public string Floor { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }
    }

    /// <summary>
    /// 自动终端
    /// </summary>
    [Table("ad_bd_terminal")]
    [Comment("自动终端")]
    public class BdTerminalEntity : DEntityBase
    {
        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string DeviceCode { get; set; }

        /// <summary>设备品牌</summary>
        [MaxLength(50)]
        [Comment("设备品牌")]
        public string DeviceBrand { get; set; }

        /// <summary>MAC 地址</summary>
        [MaxLength(50)]
        [Comment("MAC地址")]
        public string MacAddress { get; set; }

        /// <summary>设备 IP</summary>
        [MaxLength(50)]
        [Comment("设备IP")]
        public string DeviceIp { get; set; }

        /// <summary>设备状态</summary>
        [Comment("设备状态")]
        public DeviceStatusEnum Status { get; set; } = DeviceStatusEnum.Offline;

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>基地代码</summary>
        [MaxLength(30)]
        [Comment("基地代码")]
        public string BaseCode { get; set; }

        /// <summary>厂房代码</summary>
        [MaxLength(30)]
        [Comment("厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>楼层</summary>
        [MaxLength(30)]
        [Comment("楼层")]
        public string Floor { get; set; }

        /// <summary>位置</summary>
        [MaxLength(100)]
        [Comment("位置")]
        public string Location { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }
    }

    /// <summary>
    /// 包材载具
    /// </summary>
    [Table("ad_bd_vehicle")]
    [Comment("包材载具")]
    public class BdVehicleEntity : DEntityBase
    {
        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string VehicleCode { get; set; }

        /// <summary>载具名称</summary>
        [MaxLength(100)]
        [Comment("载具名称")]
        public string VehicleName { get; set; }

        /// <summary>载具类型</summary>
        [Comment("载具类型")]
        public VehicleTypeEnum Type { get; set; }

        /// <summary>标签类型</summary>
        [Comment("标签类型")]
        public LabelTypeEnum LabelType { get; set; }

        /// <summary>基地代码</summary>
        [MaxLength(30)]
        [Comment("基地代码")]
        public string BaseCode { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }

        /// <summary>是否启用</summary>
        [Comment("是否启用")]
        public bool IsEnable { get; set; } = true;

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }
}
