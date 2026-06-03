using Furion.Extras.SmartFactoryIoT;
using Microsoft.EntityFrameworkCore;
using SmartFactoryIoT.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartFactoryIoT.Core.Entity.Log
{
    /// <summary>
    /// RFID 标签感应日志
    /// </summary>
    [Table("ad_log_rfid_sensor")]
    [Comment("RFID标签感应日志")]
    public class LogRFIDSensorEntity : DEntityBase
    {
        /// <summary>厂房代码</summary>
        [MaxLength(30)]
        [Comment("厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>读卡器编码</summary>
        [MaxLength(50)]
        [Comment("读卡器编码")]
        public string SensorCode { get; set; }

        /// <summary>读卡器 IP</summary>
        [MaxLength(50)]
        [Comment("读卡器IP")]
        public string SensorIp { get; set; }

        /// <summary>读卡器 MAC 地址</summary>
        [MaxLength(50)]
        [Comment("读卡器MAC地址")]
        public string SensorMac { get; set; }

        /// <summary>标签编码</summary>
        [MaxLength(100)]
        [Comment("标签编码")]
        public string TagCode { get; set; }

        /// <summary>读取信号强度（RSSI）</summary>
        [Comment("读取信号强度")]
        public int Rssi { get; set; }

        /// <summary>读取时间</summary>
        [Comment("读取时间")]
        public DateTime? ReadTime { get; set; }
    }

    /// <summary>
    /// 设备异常日志
    /// </summary>
    [Table("ad_log_device_exception")]
    [Comment("设备异常日志")]
    public class LogDeviceExceptionEntity : DEntityBase
    {
        /// <summary>告警编号（年月日 + 流水号）</summary>
        [MaxLength(30)]
        [Comment("告警编号")]
        public string AlarmNo { get; set; }

        /// <summary>设备类型</summary>
        [Comment("设备类型")]
        public DeviceTypeEnum DeviceType { get; set; }

        /// <summary>设备 IP</summary>
        [MaxLength(50)]
        [Comment("设备IP")]
        public string DeviceIp { get; set; }

        /// <summary>MAC 地址</summary>
        [MaxLength(50)]
        [Comment("MAC地址")]
        public string MacAddress { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>楼层</summary>
        [MaxLength(30)]
        [Comment("楼层")]
        public string Floor { get; set; }

        /// <summary>故障状态（已处理/未处理）</summary>
        [Comment("故障状态")]
        public CommonProcessStateEnum FaultState { get; set; } = CommonProcessStateEnum.UnProcess;

        /// <summary>故障时间</summary>
        [Comment("故障时间")]
        public DateTime? FaultTime { get; set; }

        /// <summary>恢复时间</summary>
        [Comment("恢复时间")]
        public DateTime? RecoveryTime { get; set; }

        /// <summary>故障时长（秒）</summary>
        [Comment("故障时长(秒)")]
        public long? FaultDuration { get; set; }
    }

    /// <summary>
    /// 设备上下线状态日志（对齐旧 AutoDelivery 的 LogDeviceStatusEntity）
    /// </summary>
    [Table("ad_log_device_status")]
    [Comment("设备上下线状态日志")]
    public class LogDeviceStatusEntity : DEntityBase
    {
        /// <summary>设备主键 Id</summary>
        [Comment("设备主键Id")]
        public long DeviceId { get; set; }

        /// <summary>设备类型</summary>
        [Comment("设备类型")]
        public DeviceTypeEnum Type { get; set; }

        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string DeviceCode { get; set; }

        /// <summary>基地代码</summary>
        [MaxLength(30)]
        [Comment("基地代码")]
        public string BaseCode { get; set; }

        /// <summary>厂房代码</summary>
        [MaxLength(30)]
        [Comment("厂房代码")]
        public string PlantCode { get; set; }

        /// <summary>资产编号</summary>
        [MaxLength(50)]
        [Comment("资产编号")]
        public string AssetNumber { get; set; }

        /// <summary>故障编号</summary>
        [Comment("故障编号")]
        public long AlarmNumber { get; set; }

        /// <summary>设备名称</summary>
        [MaxLength(100)]
        [Comment("设备名称")]
        public string DeviceName { get; set; }

        /// <summary>门洞代码</summary>
        [MaxLength(30)]
        [Comment("门洞代码")]
        public string DoorWayCode { get; set; }

        /// <summary>门洞名称</summary>
        [MaxLength(100)]
        [Comment("门洞名称")]
        public string DoorWayName { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }

        /// <summary>设备状态</summary>
        [Comment("设备状态")]
        public DeviceStatusEnum Status { get; set; }

        /// <summary>处理状态</summary>
        [Comment("处理状态")]
        public CommonProcessStateEnum ProcessState { get; set; } = CommonProcessStateEnum.UnProcess;

        /// <summary>MAC 地址</summary>
        [MaxLength(50)]
        [Comment("MAC地址")]
        public string Mac { get; set; }

        /// <summary>设备 IP</summary>
        [MaxLength(50)]
        [Comment("设备IP")]
        public string IP { get; set; }

        /// <summary>状态开始时间</summary>
        [Comment("状态开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>描述</summary>
        [MaxLength(500)]
        [Comment("描述")]
        public string Description { get; set; }
    }
}
