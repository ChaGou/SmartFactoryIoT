using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Furion.Extras.SmartFactoryIoT
{
    /// <summary>
    /// 动态查询 / 分页扩展。
    /// </summary>
    /// <remarks>
    /// [复用-AutoDelivery] 旧项目存在 <c>Search</c> / <c>ToADPagedListAsync</c> 扩展，
    /// 本实现为通用反射版本，迁回内网后建议用旧项目实现替换以保持行为一致。
    /// </remarks>
    public static class QueryableExtensions
    {
        // PageInputBase 自身的属性不参与动态过滤
        private static readonly HashSet<string> ReservedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            nameof(PageInputBase.PageNo),
            nameof(PageInputBase.PageSize),
            nameof(PageInputBase.SortField),
            nameof(PageInputBase.SortOrder),
        };

        /// <summary>
        /// 根据分页入参对象上的非空过滤字段动态构建查询条件：
        /// 字符串字段使用 Contains（模糊匹配），其余类型使用相等匹配。
        /// 字段名需与目标投影/实体的属性名一致，否则忽略。
        /// 同时按 SortField/SortOrder 应用排序。
        /// </summary>
        public static IQueryable<T> Search<T>(this IQueryable<T> source, PageInputBase input)
        {
            if (input == null) return source;

            var elementType = typeof(T);
            var parameter = Expression.Parameter(elementType, "x");

            foreach (var prop in input.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (ReservedNames.Contains(prop.Name)) continue;

                var value = prop.GetValue(input);
                if (value == null) continue;
                if (value is string s && string.IsNullOrWhiteSpace(s)) continue;

                var target = elementType.GetProperty(prop.Name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (target == null) continue;

                var member = Expression.Property(parameter, target);
                var targetType = Nullable.GetUnderlyingType(target.PropertyType) ?? target.PropertyType;

                Expression predicateBody;
                if (target.PropertyType == typeof(string))
                {
                    // string.Contains
                    var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) });
                    var notNull = Expression.NotEqual(member, Expression.Constant(null, typeof(string)));
                    var contains = Expression.Call(member, containsMethod, Expression.Constant(value.ToString()));
                    predicateBody = Expression.AndAlso(notNull, contains);
                }
                else
                {
                    object converted;
                    try
                    {
                        converted = targetType.IsEnum
                            ? Enum.ToObject(targetType, value)
                            : Convert.ChangeType(value, targetType);
                    }
                    catch
                    {
                        continue;
                    }

                    var constant = Expression.Constant(converted, targetType);
                    Expression left = target.PropertyType != targetType
                        ? Expression.Convert(member, targetType)
                        : (Expression)member;
                    predicateBody = Expression.Equal(left, constant);
                }

                var lambda = Expression.Lambda<Func<T, bool>>(predicateBody, parameter);
                source = source.Where(lambda);
            }

            return source.ApplySort(input);
        }

        /// <summary>
        /// 按入参的 SortField / SortOrder 排序；未指定排序字段时按 Id 倒序（若存在）。
        /// </summary>
        private static IQueryable<T> ApplySort<T>(this IQueryable<T> source, PageInputBase input)
        {
            var elementType = typeof(T);
            var sortField = string.IsNullOrWhiteSpace(input.SortField) ? "Id" : input.SortField;
            var prop = elementType.GetProperty(sortField,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop == null) return source;

            var descending = string.IsNullOrWhiteSpace(input.SortOrder)
                ? string.Equals(sortField, "Id", StringComparison.OrdinalIgnoreCase) // 默认 Id 倒序
                : input.SortOrder.Trim().Equals("desc", StringComparison.OrdinalIgnoreCase);

            var parameter = Expression.Parameter(elementType, "x");
            var member = Expression.Property(parameter, prop);
            var keySelector = Expression.Lambda(member, parameter);

            var methodName = descending ? "OrderByDescending" : "OrderBy";
            var call = Expression.Call(typeof(Queryable), methodName,
                new[] { elementType, prop.PropertyType }, source.Expression, Expression.Quote(keySelector));

            return source.Provider.CreateQuery<T>(call);
        }

        /// <summary>
        /// 执行分页查询并返回统一的 <see cref="PageResult{T}"/>。
        /// </summary>
        public static async Task<PageResult<T>> ToADPagedListAsync<T>(this IQueryable<T> source, int pageNo, int pageSize)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1) pageSize = 20;

            var totalCount = await source.CountAsync();
            var items = await source.Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PageResult<T>
            {
                PageIndex = pageNo,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Items = items,
                HasPrevPages = pageNo > 1,
                HasNextPages = pageNo < totalPages,
            };
        }
    }
}
