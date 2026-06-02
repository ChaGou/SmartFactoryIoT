# SmartFactoryIoT 智能产仓物联系统

基于 **.NET 8 + Furion + PostgreSQL 9.2.4 + Vue3 + Element Plus** 的工厂物联网管理系统，
对接 RFID 读卡器、自动终端、镭雕机、MES、WMS。

> 本仓库是**全新生成的完整骨架**，后端可编译、前端可构建、单元测试可通过。
> 文档中提到的内网旧项目 **AutoDelivery** 相关复用点已用占位标记标注，详见 [`复用说明.md`](复用说明.md)。

---

## 技术栈

| 类型 | 选型 |
|------|------|
| 运行时 | .NET 8 |
| Web 框架 | ASP.NET Core + Furion 4.9.7.36 |
| 数据库 | PostgreSQL 9.2.4 |
| ORM | EF Core 8 + Furion 多库 + Npgsql 8.0.10 |
| 缓存 | Redis (CSRedisCore, DB7) |
| 主键 | Yitter 雪花 ID (long) |
| 映射 | Mapster |
| 序列化 | Newtonsoft.Json |
| 日志 | Serilog（info 按小时 / warn-error 按天，保留 90 天） |
| 鉴权 | JWT Bearer（Web） + MD5 签名（RFID 对外接口） |
| 前端 | Vue3 + Element Plus + Vite5 + Pinia + Vue Router |

## 工程结构（9 个后端工程 + 前端）

```
SmartFactoryIoT/
├─ Business/SmartFactoryIoT.Application       业务服务层（Service/DTO/外部接口）
├─ Core/
│  ├─ SmartFactoryIoT.Core                    实体/枚举/错误码/常量/Options
│  ├─ SmartFactoryIoT.EntityFramework.Core    DbContext/仓储注册/蛇形命名
│  ├─ SmartFactoryIoT.Database.Migrations     EF 迁移 + init.sql 建库脚本
│  └─ SmartFactoryIoT.Web.Core                Startup/中间件/过滤器/JWT/Serilog
├─ Entries/
│  ├─ SmartFactoryIoT.Web.Entry               Web 主入口
│  └─ SmartFactoryIoT.Job.Entry               定时任务入口（Windows 服务）
├─ Test/
│  ├─ Furion.Extras.SmartFactoryIoT           基类/主从仓储/分页/动态查询扩展
│  └─ SmartFactoryIoT.Web.Test                单元测试（xUnit）
├─ web/                                        前端（Vue3 + Element Plus + Vite5）
├─ Directory.Build.props                       全局版本统一
├─ SmartFactoryIoT.sln
└─ 复用说明.md                                  内网复用 / 填空清单
```

## 功能模块（13 个页面）

1. **基础数据**：基地、厂房、门洞、工厂、用户管理
2. **设备管理**：读卡器、自动终端、包材载具、RFID 标签打印
3. **数据统计**：物料绑定数据、读卡器上报数据
4. **日志管理**：RFID 标签感应日志、设备异常日志

每个业务接口遵循 **5 个标准接口**：`page / create / update / delete / enable`。

## 快速启动

### 1. 数据库（PostgreSQL 9.2.4）

```bash
# 方式一：直接执行建库脚本（推荐快速启动）
psql -h <host> -U postgres -c "CREATE DATABASE smart_factory_iot_dev;"
psql -h <host> -U postgres -d smart_factory_iot_dev -f Core/SmartFactoryIoT.Database.Migrations/Scripts/init.sql
# 默认管理员：admin / 123456
```

详见 `Core/SmartFactoryIoT.Database.Migrations/README.md`（含 EF 迁移方式）。

### 2. 修改配置

编辑 `Entries/SmartFactoryIoT.Web.Entry/appsettings.PgDevelopment.json`（标 `[配置]` 处）：
连接串、Redis、JWT 密钥、RFID 签名密钥、雪花 WorkerId。

### 3. 启动后端

```bash
dotnet restore
dotnet build
dotnet run --project Entries/SmartFactoryIoT.Web.Entry
# API 文档：http://localhost:5066/api/index.html
```

### 4. 启动前端

```bash
cd web
npm install
npm run dev
# 访问 http://localhost:5173 （已配置 /api 代理到 http://localhost:5066）
```

## API 鉴权

| 接口类型 | 鉴权方式 |
|----------|----------|
| Web 管理接口 | JWT Bearer Token（全局鉴权，登录/RFID 接口 `[AllowAnonymous]`） |
| 镭雕机/读卡器接口（`/RFIDApi/*`） | MD5 签名（AppKey + Timestamp + Body + AppSecret） |

## 开发约定

- 表前缀：`ad_bd_`(基础数据) / `ad_bo_`(业务) / `ad_log_`(日志)
- 实体类：`Bd*Entity` / `Bo*Entity` / `Log*Entity`，统一继承 `DEntityBase`
- 列名 snake_case（`SnakeCaseExtensions`）
- 异常统一 `Oops.Oh(错误码)`；错误码前缀：JD/CF/MD/GC/YH/SB/DKQ/ZDZD/ZJ/RFID
- 写走 `_msRepository.Master<T>()`，读走 `_msRepository.Slave<T>()`

## 复用 / 待补全

迁回内网后，全局搜索以下标记逐项处理（详见 `复用说明.md`）：
`[复用-AutoDelivery]`、`[内网补全]`、`[配置]`、`TODO`
