namespace SmartFactoryIoT.Application.Dto
{
    /// <summary>
    /// 设备状态上报 DTO（读卡器 / 三色灯 / 引导灯 / 电视 上下线）。
    /// 对应旧 AutoDelivery 的 DeviceInfoDto。
    /// </summary>
    public class DeviceInfoDto
    {
        /// <summary>设备类型</summary>
        public DeviceTypeEnum Type { get; set; }

        /// <summary>MAC 地址</summary>
        public string Mac { get; set; }

        /// <summary>设备 IP</summary>
        public string IP { get; set; }

        /// <summary>当前状态</summary>
        public DeviceStatusEnum Status { get; set; }
    }

    /// <summary>
    /// 设备恢复在线通知 DTO。对应旧 AutoDelivery 的 NoticeDeviceRecoryDto。
    /// </summary>
    public class NoticeDeviceRecoryDto
    {
        /// <summary>MAC 地址</summary>
        public string Mac { get; set; }

        /// <summary>设备类型</summary>
        public DeviceTypeEnum Type { get; set; }
    }

    /// <summary>
    /// 设备故障通知人（设备 Id → 通知人姓名）。
    /// </summary>
    public class DeviceNotifyUserDto
    {
        /// <summary>设备主键 Id</summary>
        public long DeviceId { get; set; }

        /// <summary>通知人姓名</summary>
        public string UserName { get; set; }
    }
}
