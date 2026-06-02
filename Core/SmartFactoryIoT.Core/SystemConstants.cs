namespace SmartFactoryIoT.Core
{
    /// <summary>
    /// 系统常量
    /// </summary>
    public static class SystemConstants
    {
        /// <summary>数据库 Schema</summary>
        public const string Schema = "smart_factory_iot_dev";

        /// <summary>表前缀：基础数据</summary>
        public const string TablePrefixBaseData = "ad_bd_";

        /// <summary>表前缀：业务对象</summary>
        public const string TablePrefixBusiness = "ad_bo_";

        /// <summary>表前缀：日志</summary>
        public const string TablePrefixLog = "ad_log_";

        /// <summary>默认管理员账号</summary>
        public const string DefaultAdminUserName = "admin";

        /// <summary>Redis 缓存默认库</summary>
        public const int RedisDefaultDb = 7;
    }
}
