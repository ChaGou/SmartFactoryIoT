using Furion.Extras.SmartFactoryIoT;
using Microsoft.EntityFrameworkCore;
using SmartFactoryIoT.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartFactoryIoT.Core.Entity.Business
{
    /// <summary>
    /// RFID 标签打印申请（对接镭雕机上位机）
    /// </summary>
    [Table("ad_bo_rfid_apply")]
    [Comment("RFID标签打印申请")]
    public class BoRFIDApplyEntity : DEntityBase
    {
        /// <summary>申请号（年月日 + 流水号）</summary>
        [MaxLength(30)]
        [Comment("申请号")]
        public string ApplyNo { get; set; }

        /// <summary>工厂代码</summary>
        [MaxLength(30)]
        [Comment("工厂代码")]
        public string FactoryCode { get; set; }

        /// <summary>打印标签数量</summary>
        [Comment("打印标签数量")]
        public int PrintLabelCount { get; set; }

        /// <summary>载具类型</summary>
        [Comment("载具类型")]
        public VehicleTypeEnum VehicleType { get; set; }

        /// <summary>标签类型</summary>
        [Comment("标签类型")]
        public LabelTypeEnum LabelType { get; set; }

        /// <summary>起始流水码（系统分配）</summary>
        [MaxLength(50)]
        [Comment("起始流水码")]
        public string StartSerialCode { get; set; }

        /// <summary>截止流水码（系统分配）</summary>
        [MaxLength(50)]
        [Comment("截止流水码")]
        public string EndSerialCode { get; set; }

        /// <summary>申请人</summary>
        [MaxLength(50)]
        [Comment("申请人")]
        public string ApplyUser { get; set; }

        /// <summary>申请时间</summary>
        [Comment("申请时间")]
        public DateTime? ApplyTime { get; set; }
    }

    /// <summary>
    /// 物料绑定数据（产线工控机上报）
    /// </summary>
    [Table("ad_bo_material_bind")]
    [Comment("物料绑定数据")]
    public class BoMaterialBindEntity : DEntityBase
    {
        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string DeviceCode { get; set; }

        /// <summary>数量</summary>
        [Comment("数量")]
        public int Quantity { get; set; }

        /// <summary>SN 码</summary>
        [MaxLength(100)]
        [Comment("SN码")]
        public string SnCode { get; set; }

        /// <summary>读卡器编码</summary>
        [MaxLength(50)]
        [Comment("读卡器编码")]
        public string SensorCode { get; set; }

        /// <summary>上报时间</summary>
        [Comment("上报时间")]
        public DateTime? ReportTime { get; set; }

        /// <summary>物料箱标签（由 MES 系统返回）</summary>
        /// <remarks>[内网补全] 该字段由 MES 回传，详见 IMesRemoteService。</remarks>
        [MaxLength(100)]
        [Comment("物料箱标签(MES返回)")]
        public string MaterialBoxLabel { get; set; }
    }

    /// <summary>
    /// 读卡器上报数据
    /// </summary>
    [Table("ad_bo_sensor_report")]
    [Comment("读卡器上报数据")]
    public class BoSensorReportEntity : DEntityBase
    {
        /// <summary>设备编码</summary>
        [MaxLength(50)]
        [Comment("设备编码")]
        public string DeviceCode { get; set; }

        /// <summary>读卡器编码</summary>
        [MaxLength(50)]
        [Comment("读卡器编码")]
        public string SensorCode { get; set; }

        /// <summary>基地名称</summary>
        [MaxLength(100)]
        [Comment("基地名称")]
        public string BaseName { get; set; }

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

        /// <summary>感应时间</summary>
        [Comment("感应时间")]
        public DateTime? SensingTime { get; set; }

        /// <summary>过账类型</summary>
        [Comment("过账类型")]
        public PostingTypeEnum PostingType { get; set; }
    }
}
