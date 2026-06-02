using System.ComponentModel;

namespace SmartFactoryIoT.Core.Enums
{
    /// <summary>
    /// 设备类型
    /// </summary>
    public enum DeviceTypeEnum
    {
        /// <summary>读卡器</summary>
        [Description("读卡器")]
        Sensor = 1,

        /// <summary>自动终端</summary>
        [Description("自动终端")]
        Terminal = 2,

        /// <summary>镭雕机</summary>
        [Description("镭雕机")]
        Laser = 3,
    }

    /// <summary>
    /// 设备状态
    /// </summary>
    public enum DeviceStatusEnum
    {
        /// <summary>离线</summary>
        [Description("离线")]
        Offline = 0,

        /// <summary>在线</summary>
        [Description("在线")]
        Online = 1,

        /// <summary>故障</summary>
        [Description("故障")]
        Fault = 2,
    }

    /// <summary>
    /// 载具类型
    /// </summary>
    public enum VehicleTypeEnum
    {
        /// <summary>托盘</summary>
        [Description("托盘")]
        Pallet = 1,

        /// <summary>料箱</summary>
        [Description("料箱")]
        Bin = 2,

        /// <summary>周转车</summary>
        [Description("周转车")]
        Trolley = 3,
    }

    /// <summary>
    /// 标签类型
    /// </summary>
    public enum LabelTypeEnum
    {
        /// <summary>超高频 UHF</summary>
        [Description("超高频")]
        Uhf = 1,

        /// <summary>高频 HF</summary>
        [Description("高频")]
        Hf = 2,

        /// <summary>低频 LF</summary>
        [Description("低频")]
        Lf = 3,
    }

    /// <summary>
    /// 通用处理状态
    /// </summary>
    public enum CommonProcessStateEnum
    {
        /// <summary>未处理</summary>
        [Description("未处理")]
        Unprocessed = 0,

        /// <summary>已处理</summary>
        [Description("已处理")]
        Processed = 1,
    }

    /// <summary>
    /// 过账类型
    /// </summary>
    public enum PostingTypeEnum
    {
        /// <summary>入库</summary>
        [Description("入库")]
        Inbound = 1,

        /// <summary>出库</summary>
        [Description("出库")]
        Outbound = 2,

        /// <summary>移库</summary>
        [Description("移库")]
        Transfer = 3,
    }
}
