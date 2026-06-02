# 数据库迁移说明

本工程承载 EF Core 迁移文件（迁移程序集 = `SmartFactoryIoT.Database.Migrations`）。

## 方式一：直接执行 SQL（推荐用于快速启动）

执行 `Scripts/init.sql`，一次性建库建表并写入默认管理员账号 `admin / 123456`。

```bash
psql -h <host> -U postgres -d smart_factory_iot_dev -f Scripts/init.sql
```

## 方式二：生成并应用 EF 迁移（内网联网后）

在**解决方案根目录**执行：

```bash
dotnet ef migrations add Initial \
  --project Core/SmartFactoryIoT.Database.Migrations \
  --startup-project Entries/SmartFactoryIoT.Web.Entry \
  --context MasterDbContext

dotnet ef database update \
  --project Core/SmartFactoryIoT.Database.Migrations \
  --startup-project Entries/SmartFactoryIoT.Web.Entry \
  --context MasterDbContext
```

> 设计时连接串见 `MasterDbContextFactory.cs`（[配置] 请按内网真实环境修改）。
> 应用迁移后，可单独执行 `init.sql` 末尾的种子 INSERT 写入管理员账号。

## 备注

- PostgreSQL 9.2.4 为老版本，`Npgsql.EntityFrameworkCore.PostgreSQL 8.0.10` 在部分新特性上可能不兼容，
  若迁移生成的 SQL 报错，请优先采用方式一的手写 DDL。
