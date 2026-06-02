namespace SmartFactoryIoT.Core.Options
{
    /// <summary>
    /// RFID / 镭雕机 / 读卡器 对外接口配置（MD5 签名）
    /// </summary>
    /// <remarks>
    /// [配置] AppKey / AppSecret 部署前必须替换为内网真实值。
    /// </remarks>
    public sealed class RFIDApiOptions
    {
        /// <summary>配置节名称</summary>
        public const string Position = "RFIDApi";

        /// <summary>应用标识</summary>
        public string AppKey { get; set; }

        /// <summary>应用密钥（参与 MD5 签名）</summary>
        public string AppSecret { get; set; }

        /// <summary>时间戳允许的偏差（秒），超过则视为过期</summary>
        public int TimestampToleranceSeconds { get; set; } = 300;
    }
}
