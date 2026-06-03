using System.ComponentModel;

namespace SmartFactoryIoT.Core.Enums
{
    /// <summary>
    /// 设备类型（对齐旧 AutoDelivery 模型）
    /// </summary>
    public enum DeviceTypeEnum
    {
        /// <summary>读卡器</summary>
        [Description("读卡器")]
        CardReader = 1,

        /// <summary>录像机</summary>
        [Description("录像机")]
        VideoRecorder = 2,

        /// <summary>摄像头</summary>
        [Description("摄像头")]
        Camera = 3,

        /// <summary>电视</summary>
        [Description("电视")]
        TV = 4,

        /// <summary>引导灯</summary>
        [Description("引导灯")]
        GuidingLight = 5,

        /// <summary>三色灯</summary>
        [Description("三色灯")]
        TriColorLight = 6,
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
    /// 三色灯在线状态（三色灯单独的上下线枚举）
    /// </summary>
    public enum TriColorLightOnlineStatusEnum
    {
        /// <summary>离线</summary>
        [Description("离线")]
        Offline = 0,

        /// <summary>在线</summary>
        [Description("在线")]
        Online = 1,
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
        UnProcess = 0,

        /// <summary>已处理</summary>
        [Description("已处理")]
        Processed = 1,
    }

    /// <summary>
    /// 事件总线业务类型（用于 ChannelEventSource 的 eventId）
    /// </summary>
    public enum EventBusBusinessType
    {
        /// <summary>设备离线故障通知（邮件/短信）</summary>
        DeviceFaultMail,

        /// <summary>设备恢复在线通知</summary>
        DeviceFaultRecovery,

        /// <summary>发送设备故障邮件</summary>
        SendDeviceFaultMail,

        /// <summary>读卡器感应数据落库</summary>
        CardReaderDeliveryData,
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
