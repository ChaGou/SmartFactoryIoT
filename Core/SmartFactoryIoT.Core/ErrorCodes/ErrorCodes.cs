using Furion.FriendlyException;

namespace SmartFactoryIoT.Core.ErrorCodes
{
    /// <summary>
    /// 通用错误码 COM
    /// </summary>
    [ErrorCodeType]
    public enum CommonErrorCodes
    {
        /// <summary>数据不存在</summary>
        [ErrorCodeItemMetadata("数据不存在")]
        COM1000,

        /// <summary>操作失败</summary>
        [ErrorCodeItemMetadata("操作失败")]
        COM1001,

        /// <summary>参数不合法</summary>
        [ErrorCodeItemMetadata("参数不合法")]
        COM1002,

        /// <summary>数据已存在</summary>
        [ErrorCodeItemMetadata("数据已存在")]
        COM1003,
    }

    /// <summary>
    /// 基地错误码 JD
    /// </summary>
    [ErrorCodeType]
    public enum BaseInfoErrorCodes
    {
        /// <summary>基地不存在或已禁用</summary>
        [ErrorCodeItemMetadata("基地不存在或已禁用")]
        JD1000,

        /// <summary>基地代码已存在</summary>
        [ErrorCodeItemMetadata("基地代码【{0}】已存在")]
        JD1001,

        /// <summary>基地名称已存在</summary>
        [ErrorCodeItemMetadata("基地名称【{0}】已存在")]
        JD1002,
    }

    /// <summary>
    /// 厂房错误码 CF
    /// </summary>
    [ErrorCodeType]
    public enum PlantErrorCodes
    {
        /// <summary>厂房不存在或已禁用</summary>
        [ErrorCodeItemMetadata("厂房【{0}】不存在或已禁用")]
        CF1000,

        /// <summary>厂房代码已存在</summary>
        [ErrorCodeItemMetadata("厂房代码【{0}】已存在")]
        CF1001,

        /// <summary>厂房名称已存在</summary>
        [ErrorCodeItemMetadata("厂房名称【{0}】已存在")]
        CF1002,
    }

    /// <summary>
    /// 门洞错误码 MD
    /// </summary>
    [ErrorCodeType]
    public enum DoorwayErrorCodes
    {
        /// <summary>厂房不存在</summary>
        [ErrorCodeItemMetadata("厂房【{0}】不存在或已禁用")]
        MD1001,

        /// <summary>门洞代码已存在</summary>
        [ErrorCodeItemMetadata("厂房【{0}】下门洞代码【{1}】已存在")]
        MD1002,

        /// <summary>门洞名称已存在</summary>
        [ErrorCodeItemMetadata("厂房【{0}】下门洞名称【{1}】已存在")]
        MD1003,
    }

    /// <summary>
    /// 工厂错误码 GC
    /// </summary>
    [ErrorCodeType]
    public enum FactoryErrorCodes
    {
        /// <summary>工厂不存在或已禁用</summary>
        [ErrorCodeItemMetadata("工厂不存在或已禁用")]
        GC1000,

        /// <summary>工厂代码已存在</summary>
        [ErrorCodeItemMetadata("工厂代码【{0}】已存在")]
        GC1001,

        /// <summary>工厂名称已存在</summary>
        [ErrorCodeItemMetadata("工厂名称【{0}】已存在")]
        GC1002,
    }

    /// <summary>
    /// 用户错误码 YH
    /// </summary>
    [ErrorCodeType]
    public enum UserErrorCodes
    {
        /// <summary>用户不存在</summary>
        [ErrorCodeItemMetadata("用户不存在")]
        YH1000,

        /// <summary>用户名已存在</summary>
        [ErrorCodeItemMetadata("用户名【{0}】已存在")]
        YH1001,

        /// <summary>用户名或密码错误</summary>
        [ErrorCodeItemMetadata("用户名或密码错误")]
        YH1002,

        /// <summary>原密码错误</summary>
        [ErrorCodeItemMetadata("原密码错误")]
        YH1003,

        /// <summary>账号已被禁用</summary>
        [ErrorCodeItemMetadata("账号已被禁用")]
        YH1004,
    }

    /// <summary>
    /// 设备通用错误码 SB
    /// </summary>
    [ErrorCodeType]
    public enum DeviceErrorCodes
    {
        /// <summary>设备不存在</summary>
        [ErrorCodeItemMetadata("设备不存在")]
        SB1000,

        /// <summary>设备编码已存在</summary>
        [ErrorCodeItemMetadata("设备编码【{0}】已存在")]
        SB1001,

        /// <summary>MAC地址已存在</summary>
        [ErrorCodeItemMetadata("MAC地址【{0}】已存在")]
        SB1002,

        /// <summary>设备名称已存在</summary>
        [ErrorCodeItemMetadata("设备名称【{0}】已存在")]
        SB1003,
    }

    /// <summary>
    /// 读卡器错误码 DKQ
    /// </summary>
    [ErrorCodeType]
    public enum SensorErrorCodes
    {
        /// <summary>读卡器不存在</summary>
        [ErrorCodeItemMetadata("读卡器不存在")]
        DKQ1000,

        /// <summary>读卡器编码已存在</summary>
        [ErrorCodeItemMetadata("读卡器编码【{0}】已存在")]
        DKQ1001,
    }

    /// <summary>
    /// 自动终端错误码 ZDZD
    /// </summary>
    [ErrorCodeType]
    public enum TerminalErrorCodes
    {
        /// <summary>自动终端不存在</summary>
        [ErrorCodeItemMetadata("自动终端不存在")]
        ZDZD1000,

        /// <summary>终端编码已存在</summary>
        [ErrorCodeItemMetadata("终端编码【{0}】已存在")]
        ZDZD1001,
    }

    /// <summary>
    /// 载具错误码 ZJ
    /// </summary>
    [ErrorCodeType]
    public enum VehicleErrorCodes
    {
        /// <summary>载具不存在</summary>
        [ErrorCodeItemMetadata("载具不存在")]
        ZJ1000,

        /// <summary>载具编码已存在</summary>
        [ErrorCodeItemMetadata("载具编码【{0}】已存在")]
        ZJ1001,
    }

    /// <summary>
    /// RFID 错误码 RFID
    /// </summary>
    [ErrorCodeType]
    public enum RFIDErrorCodes
    {
        /// <summary>签名验证失败</summary>
        [ErrorCodeItemMetadata("签名验证失败")]
        RFID1000,

        /// <summary>申请参数不合法</summary>
        [ErrorCodeItemMetadata("申请参数不合法")]
        RFID1001,

        /// <summary>流水码分配失败</summary>
        [ErrorCodeItemMetadata("流水码分配失败")]
        RFID1002,

        /// <summary>时间戳已过期</summary>
        [ErrorCodeItemMetadata("请求时间戳已过期")]
        RFID1003,
    }
}
