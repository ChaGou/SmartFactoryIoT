-- ============================================================
-- 智能产仓物联系统 - 数据库初始化脚本 (PostgreSQL 9.2.4)
-- ------------------------------------------------------------
-- 用途：在内网未生成 EF 迁移前，可直接执行本脚本建库建表。
--       若已通过 `dotnet ef database update` 生成表结构，则无需执行本脚本，
--       仅需执行末尾的种子数据部分。
-- [配置] 数据库名与 Schema 默认均为 smart_factory_iot_dev。
-- 注意：PG 9.2 不支持 CREATE SCHEMA IF NOT EXISTS，故用 DO 块兼容。
-- ============================================================

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_namespace WHERE nspname = 'smart_factory_iot_dev') THEN
        EXECUTE 'CREATE SCHEMA smart_factory_iot_dev';
    END IF;
END$$;

SET search_path TO smart_factory_iot_dev;

-- 公共审计字段说明：
--   id bigint 主键(雪花)，created_time/updated_time 时间，
--   created_user_id/created_user_name/updated_user_id/updated_user_name 审计，
--   is_deleted 软删除

-- 1. 基地
CREATE TABLE IF NOT EXISTS ad_bd_home_base (
    id                  bigint PRIMARY KEY,
    base_code           varchar(30),
    base_name           varchar(100),
    is_enable           boolean      NOT NULL DEFAULT true,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 2. 厂房
CREATE TABLE IF NOT EXISTS ad_bd_plant (
    id                  bigint PRIMARY KEY,
    plant_code          varchar(30),
    plant_name          varchar(100),
    base_code           varchar(30),
    is_enable           boolean      NOT NULL DEFAULT true,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 3. 门洞
CREATE TABLE IF NOT EXISTS ad_bd_doorway (
    id                  bigint PRIMARY KEY,
    door_way_code       varchar(30),
    door_way_name       varchar(100),
    plant_code          varchar(30),
    base_code           varchar(30),
    is_enable           boolean      NOT NULL DEFAULT true,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 4. 工厂
CREATE TABLE IF NOT EXISTS ad_bd_factory (
    id                  bigint PRIMARY KEY,
    factory_code        varchar(30),
    factory_name        varchar(100),
    base_code           varchar(30),
    is_enable           boolean      NOT NULL DEFAULT true,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 5. 系统用户
CREATE TABLE IF NOT EXISTS ad_bd_user (
    id                  bigint PRIMARY KEY,
    user_name           varchar(50),
    password            varchar(128),
    real_name           varchar(50),
    is_enable           boolean      NOT NULL DEFAULT true,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 6. 读卡器（对齐旧 AutoDelivery 模型）
CREATE TABLE IF NOT EXISTS ad_bd_sensor (
    id                  bigint PRIMARY KEY,
    sensor_code         varchar(50),
    sensor_name         varchar(100),
    mac                 varchar(50),
    ip                  varchar(50),
    base_code           varchar(30),
    plant_code          varchar(30),
    door_way_code       varchar(30),
    asset_number        varchar(50),
    status              integer      NOT NULL DEFAULT 0,
    is_enable           boolean      NOT NULL DEFAULT true,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 7. 自动终端
CREATE TABLE IF NOT EXISTS ad_bd_terminal (
    id                  bigint PRIMARY KEY,
    device_code         varchar(50),
    device_brand        varchar(50),
    mac_address         varchar(50),
    device_ip           varchar(50),
    status              integer      NOT NULL DEFAULT 0,
    is_enable           boolean      NOT NULL DEFAULT true,
    base_code           varchar(30),
    plant_code          varchar(30),
    door_way_name       varchar(100),
    floor               varchar(30),
    location            varchar(100),
    factory_code        varchar(30),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 8. 包材载具
CREATE TABLE IF NOT EXISTS ad_bd_vehicle (
    id                  bigint PRIMARY KEY,
    vehicle_code        varchar(50),
    vehicle_name        varchar(100),
    type                integer      NOT NULL DEFAULT 1,
    label_type          integer      NOT NULL DEFAULT 1,
    base_code           varchar(30),
    factory_code        varchar(30),
    is_enable           boolean      NOT NULL DEFAULT true,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 9. RFID 标签打印申请
CREATE TABLE IF NOT EXISTS ad_bo_rfid_apply (
    id                  bigint PRIMARY KEY,
    apply_no            varchar(30),
    factory_code        varchar(30),
    print_label_count   integer      NOT NULL DEFAULT 0,
    vehicle_type        integer      NOT NULL DEFAULT 1,
    label_type          integer      NOT NULL DEFAULT 1,
    start_serial_code   varchar(50),
    end_serial_code     varchar(50),
    apply_user          varchar(50),
    apply_time          timestamp,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 10. 物料绑定数据
CREATE TABLE IF NOT EXISTS ad_bo_material_bind (
    id                  bigint PRIMARY KEY,
    device_code         varchar(50),
    quantity            integer      NOT NULL DEFAULT 0,
    sn_code             varchar(100),
    sensor_code         varchar(50),
    report_time         timestamp,
    material_box_label  varchar(100),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 11. 读卡器上报数据
CREATE TABLE IF NOT EXISTS ad_bo_sensor_report (
    id                  bigint PRIMARY KEY,
    device_code         varchar(50),
    sensor_code         varchar(50),
    base_name           varchar(100),
    plant_code          varchar(30),
    door_way_name       varchar(100),
    floor               varchar(30),
    sensing_time        timestamp,
    posting_type        integer      NOT NULL DEFAULT 1,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 12. RFID 标签感应日志
CREATE TABLE IF NOT EXISTS ad_log_rfid_sensor (
    id                  bigint PRIMARY KEY,
    plant_code          varchar(30),
    door_way_name       varchar(100),
    sensor_code         varchar(50),
    sensor_ip           varchar(50),
    sensor_mac          varchar(50),
    tag_code            varchar(100),
    rssi                integer      NOT NULL DEFAULT 0,
    read_time           timestamp,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 13. 设备异常日志
CREATE TABLE IF NOT EXISTS ad_log_device_exception (
    id                  bigint PRIMARY KEY,
    alarm_no            varchar(30),
    device_type         integer      NOT NULL DEFAULT 1,
    device_ip           varchar(50),
    mac_address         varchar(50),
    factory_code        varchar(30),
    door_way_name       varchar(100),
    floor               varchar(30),
    fault_state         integer      NOT NULL DEFAULT 0,
    fault_time          timestamp,
    recovery_time       timestamp,
    fault_duration      bigint,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 14. 通用设备（三色灯/电视/引导灯）
CREATE TABLE IF NOT EXISTS ad_bd_device (
    id                  bigint PRIMARY KEY,
    device_code         varchar(50),
    device_name         varchar(100),
    mac                 varchar(50),
    ip                  varchar(50),
    type                integer      NOT NULL DEFAULT 1,
    base_code           varchar(30),
    factory_code        varchar(30),
    plant_code          varchar(30),
    door_way_code       varchar(30),
    asset_number        varchar(50),
    status              integer      NOT NULL DEFAULT 0,
    is_enable           boolean      NOT NULL DEFAULT true,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 15. 三色灯（独立上下线状态）
CREATE TABLE IF NOT EXISTS ad_bd_tricolor_light (
    id                  bigint PRIMARY KEY,
    device_code         varchar(50),
    mac_address         varchar(50),
    device_ip           varchar(50),
    device_status       integer      NOT NULL DEFAULT 0,
    workshop_name       varchar(100),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 16. 消息通知-设备映射
CREATE TABLE IF NOT EXISTS ad_bd_message_notice_device (
    id                  bigint PRIMARY KEY,
    device_id           bigint       NOT NULL DEFAULT 0,
    device_type         integer      NOT NULL DEFAULT 1,
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- 17. 消息通知人
CREATE TABLE IF NOT EXISTS ad_bd_message_notice (
    id                          bigint PRIMARY KEY,
    message_notice_device_id    bigint       NOT NULL DEFAULT 0,
    account                     varchar(50),
    created_time                timestamp,
    updated_time                timestamp,
    created_user_id             bigint,
    created_user_name           varchar(20),
    updated_user_id             bigint,
    updated_user_name           varchar(20),
    is_deleted                  boolean      NOT NULL DEFAULT false
);

-- 18. 设备上下线状态日志
CREATE TABLE IF NOT EXISTS ad_log_device_status (
    id                  bigint PRIMARY KEY,
    device_id           bigint       NOT NULL DEFAULT 0,
    type                integer      NOT NULL DEFAULT 1,
    device_code         varchar(50),
    base_code           varchar(30),
    plant_code          varchar(30),
    asset_number        varchar(50),
    alarm_number        bigint       NOT NULL DEFAULT 0,
    device_name         varchar(100),
    door_way_code       varchar(30),
    door_way_name       varchar(100),
    factory_code        varchar(30),
    status              integer      NOT NULL DEFAULT 0,
    process_state       integer      NOT NULL DEFAULT 0,
    mac                 varchar(50),
    ip                  varchar(50),
    start_time          timestamp,
    description         varchar(500),
    created_time        timestamp,
    updated_time        timestamp,
    created_user_id     bigint,
    created_user_name   varchar(20),
    updated_user_id     bigint,
    updated_user_name   varchar(20),
    is_deleted          boolean      NOT NULL DEFAULT false
);

-- ============================================================
-- 种子数据：默认管理员账号
--   账号: admin   密码: 123456 (MD5: e10adc3949ba59abbe56e057f20f883e)
-- ============================================================
INSERT INTO ad_bd_user (id, user_name, password, real_name, is_enable, created_time, created_user_name, is_deleted)
SELECT 1, 'admin', 'e10adc3949ba59abbe56e057f20f883e', '系统管理员', true, now(), 'system', false
WHERE NOT EXISTS (SELECT 1 FROM ad_bd_user WHERE user_name = 'admin');
