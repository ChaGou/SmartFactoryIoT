using System.Collections.Generic;

namespace Furion.Extras.SmartFactoryIoT
{
    /// <summary>
    /// 分页查询入参基类。各业务可派生并追加过滤字段，
    /// 派生类上的非空属性会被 <c>Search</c> 扩展自动转换为查询条件。
    /// </summary>
    public class PageInputBase
    {
        /// <summary>
        /// 页码（从 1 开始）
        /// </summary>
        public int PageNo { get; set; } = 1;

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 排序字段（实体属性名）
        /// </summary>
        public string SortField { get; set; }

        /// <summary>
        /// 排序方向：asc / desc
        /// </summary>
        public string SortOrder { get; set; }
    }

    /// <summary>
    /// 统一分页返回结构（字段命名对齐 Furion PagedList，便于 Mapster Adapt）
    /// </summary>
    public class PageResult<T>
    {
        /// <summary>当前页码</summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>每页条数</summary>
        public int PageSize { get; set; } = 20;

        /// <summary>总记录数</summary>
        public int TotalCount { get; set; }

        /// <summary>总页数</summary>
        public int TotalPages { get; set; }

        /// <summary>当前页数据</summary>
        public List<T> Items { get; set; } = new List<T>();

        /// <summary>是否有上一页</summary>
        public bool HasPrevPages { get; set; }

        /// <summary>是否有下一页</summary>
        public bool HasNextPages { get; set; }
    }

    /// <summary>
    /// 代码 + 名称下拉项（用于厂房/门洞/工厂等联动下拉）
    /// </summary>
    public class NameWithCodeDto
    {
        /// <summary>代码</summary>
        public string Code { get; set; }

        /// <summary>名称</summary>
        public string Name { get; set; }
    }
}
