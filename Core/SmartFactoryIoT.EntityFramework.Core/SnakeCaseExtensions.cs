using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Text;

namespace SmartFactoryIoT.EntityFramework.Core
{
    /// <summary>
    /// PostgreSQL 蛇形命名约定（表名/列名/主键/索引统一转 snake_case）
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目存在同名扩展，迁回内网后核对命名策略是否一致。
    /// </remarks>
    public static class SnakeCaseExtensions
    {
        /// <summary>
        /// 在 OnModelCreating 中调用，将所有标识符转换为 snake_case。
        /// 注意：实体上的 [Table("ad_bd_xxx")] 已是 snake_case，此处主要处理列名/索引/键名。
        /// </summary>
        public static void UseSnakeCaseNaming(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // 列名
                foreach (var property in entity.GetProperties())
                {
                    var columnName = property.GetColumnName(StoreObjectIdentifier.Table(
                        entity.GetTableName(), entity.GetSchema()));
                    property.SetColumnName(ToSnakeCase(property.Name));
                }

                // 主键名
                foreach (var key in entity.GetKeys())
                {
                    key.SetName(ToSnakeCase(key.GetName()));
                }

                // 外键名
                foreach (var fk in entity.GetForeignKeys())
                {
                    fk.SetConstraintName(ToSnakeCase(fk.GetConstraintName()));
                }

                // 索引名
                foreach (var index in entity.GetIndexes())
                {
                    index.SetDatabaseName(ToSnakeCase(index.GetDatabaseName()));
                }
            }
        }

        /// <summary>
        /// 转 snake_case，如 CreatedTime -> created_time
        /// </summary>
        public static string ToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            var builder = new StringBuilder(input.Length + 8);
            for (var i = 0; i < input.Length; i++)
            {
                var c = input[i];
                if (char.IsUpper(c))
                {
                    if (i > 0 && (char.IsLower(input[i - 1]) ||
                        (i + 1 < input.Length && char.IsLower(input[i + 1]))))
                    {
                        builder.Append('_');
                    }
                    builder.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    builder.Append(c);
                }
            }

            return builder.ToString();
        }
    }
}
