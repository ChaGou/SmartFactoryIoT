namespace SmartFactoryIoT.Application.Service.Statistics
{
    #region DTOs

    public class MaterialBindPageInput : PageInputBase
    {
        public string DeviceCode { get; set; }
        public string SnCode { get; set; }
        public string SensorCode { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }

    public class MaterialBindDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public int Quantity { get; set; }
        public string SnCode { get; set; }
        public string SensorCode { get; set; }
        public DateTime? ReportTime { get; set; }
        public string MaterialBoxLabel { get; set; }
    }

    public class MaterialBindCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string DeviceCode { get; set; }
        public int Quantity { get; set; }
        public string SnCode { get; set; }
        public string SensorCode { get; set; }
        public DateTime? ReportTime { get; set; }
        public string MaterialBoxLabel { get; set; }
    }

    #endregion

    /// <summary>
    /// 物料绑定数据（产线工控机扫码上报）
    /// </summary>
    [ApiDescriptionSettings("数据统计", Name = "物料绑定", Order = 30)]
    [Route("/Statistics/MaterialBind/")]
    public class MaterialBindService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public MaterialBindService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<MaterialBindDto>> Page(MaterialBindPageInput pageInput)
        {
            var source = _msRepository.Slave<BoMaterialBindEntity>().AsQueryable();
            if (pageInput.StartTime.HasValue)
                source = source.Where(c => c.ReportTime >= pageInput.StartTime.Value);
            if (pageInput.EndTime.HasValue)
                source = source.Where(c => c.ReportTime <= pageInput.EndTime.Value);

            var query = source.Select(c => new MaterialBindDto
            {
                Id = c.Id,
                DeviceCode = c.DeviceCode,
                Quantity = c.Quantity,
                SnCode = c.SnCode,
                SensorCode = c.SensorCode,
                ReportTime = c.ReportTime,
                MaterialBoxLabel = c.MaterialBoxLabel,
            });

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(MaterialBindCreateOrUpdateDto request)
        {
            var entity = request.Adapt<BoMaterialBindEntity>();
            if (entity.ReportTime == null) entity.ReportTime = DateTime.Now;
            await _msRepository.Master<BoMaterialBindEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(MaterialBindCreateOrUpdateDto request)
        {
            var entity = await _msRepository.Master<BoMaterialBindEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(entity);
            await _msRepository.Master<BoMaterialBindEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BoMaterialBindEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BoMaterialBindEntity>().UpdateAsync(list);
        }
    }
}
