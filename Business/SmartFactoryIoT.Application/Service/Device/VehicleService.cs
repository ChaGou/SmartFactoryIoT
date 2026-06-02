namespace SmartFactoryIoT.Application.Service.Device
{
    #region DTOs

    public class VehiclePageInput : PageInputBase
    {
        public VehicleTypeEnum? Type { get; set; }
        public LabelTypeEnum? LabelType { get; set; }
    }

    public class VehicleDto
    {
        public long Id { get; set; }
        public string VehicleCode { get; set; }
        public string VehicleName { get; set; }
        public VehicleTypeEnum Type { get; set; }
        public LabelTypeEnum LabelType { get; set; }
        public string BaseCode { get; set; }
        public string FactoryCode { get; set; }
        public bool IsEnable { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class VehicleCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string VehicleCode { get; set; }
        public string VehicleName { get; set; }
        public VehicleTypeEnum Type { get; set; }
        public LabelTypeEnum LabelType { get; set; }
        public string BaseCode { get; set; }
        public string FactoryCode { get; set; }
        public string Description { get; set; }
    }

    #endregion

    /// <summary>
    /// 包材载具管理
    /// </summary>
    [ApiDescriptionSettings("设备管理", Name = "包材载具", Order = 18)]
    [Route("/Device/Vehicle/")]
    public class VehicleService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public VehicleService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<VehicleDto>> Page(VehiclePageInput pageInput)
        {
            var query = from vehicle in _msRepository.Slave<BdVehicleEntity>().AsQueryable()
                        select new VehicleDto
                        {
                            Id = vehicle.Id,
                            VehicleCode = vehicle.VehicleCode,
                            VehicleName = vehicle.VehicleName,
                            Type = vehicle.Type,
                            LabelType = vehicle.LabelType,
                            BaseCode = vehicle.BaseCode,
                            FactoryCode = vehicle.FactoryCode,
                            IsEnable = vehicle.IsEnable,
                            Description = vehicle.Description,
                            CreatedTime = vehicle.CreatedTime,
                            CreatedUserName = vehicle.CreatedUserName,
                            UpdatedTime = vehicle.UpdatedTime,
                            UpdatedUserName = vehicle.UpdatedUserName,
                        };

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(VehicleCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = request.Adapt<BdVehicleEntity>();
            entity.IsEnable = true;
            await _msRepository.Master<BdVehicleEntity>().InsertAsync(entity);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(VehicleCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var entity = await _msRepository.Master<BdVehicleEntity>().FindAsync(request.Id);
            if (entity == null) throw Oops.Oh(VehicleErrorCodes.ZJ1000);
            request.Adapt(entity);
            await _msRepository.Master<BdVehicleEntity>().UpdateAsync(entity);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdVehicleEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(VehicleErrorCodes.ZJ1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdVehicleEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdVehicleEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(VehicleErrorCodes.ZJ1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdVehicleEntity>().UpdateAsync(list);
        }

        private async Task ValidateCreateOrUpdate(VehicleCreateOrUpdateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.VehicleCode))
                throw Oops.Oh(CommonErrorCodes.COM1002);
            if (await _msRepository.Slave<BdVehicleEntity>().AnyAsync(c => c.VehicleCode == request.VehicleCode && c.Id != request.Id))
                throw Oops.Oh(VehicleErrorCodes.ZJ1001, request.VehicleCode);
        }
    }
}
