using Furion.DependencyInjection;

namespace SmartFactoryIoT.Application.Service.External
{
    /// <summary>
    /// MES 远程接口（物料绑定时回传物料箱标签）
    /// </summary>
    /// <remarks>
    /// [内网补全] 仅定义接口；具体 HTTP/消息对接实现请在内网补全后替换 <see cref="MesRemoteServiceStub"/>。
    /// </remarks>
    public interface IMesRemoteService
    {
        /// <summary>
        /// 根据 SN 码向 MES 申请/查询物料箱标签
        /// </summary>
        /// <returns>物料箱标签；占位实现返回 null</returns>
        Task<string> GetMaterialBoxLabelAsync(string snCode, string deviceCode);
    }

    /// <summary>
    /// MES 占位实现（内网替换为真实对接）
    /// </summary>
    public class MesRemoteServiceStub : IMesRemoteService, ITransient
    {
        public Task<string> GetMaterialBoxLabelAsync(string snCode, string deviceCode)
        {
            // [内网补全] TODO: 调用内网 MES 接口换取物料箱标签
            return Task.FromResult<string>(null);
        }
    }

    /// <summary>
    /// WMS 远程接口
    /// </summary>
    /// <remarks>[内网补全] 仅定义接口。</remarks>
    public interface IWmsRemoteService
    {
        /// <summary>过账通知（出入库/移库）</summary>
        Task NotifyPostingAsync(string deviceCode, string snCode, int postingType);
    }

    /// <summary>
    /// WMS 占位实现（内网替换为真实对接）
    /// </summary>
    public class WmsRemoteServiceStub : IWmsRemoteService, ITransient
    {
        public Task NotifyPostingAsync(string deviceCode, string snCode, int postingType)
        {
            // [内网补全] TODO: 调用内网 WMS 接口完成过账
            return Task.CompletedTask;
        }
    }
}
