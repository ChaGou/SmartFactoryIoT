namespace SmartFactoryIoT.Application.Service.BaseData
{
    #region DTOs

    public class DoorWayPageInput : PageInputBase
    {
        public string PlantCode { get; set; }
        public string DoorWayCode { get; set; }
        public bool? IsEnable { get; set; }
    }

    public class DoorWayDto
    {
        public long Id { get; set; }
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayCode { get; set; }
        public string DoorWayName { get; set; }
        public bool IsEnable { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedUserName { get; set; }
    }

    public class DoorWayCreateOrUpdateDto
    {
        public long Id { get; set; }
        public string BaseCode { get; set; }
        public string PlantCode { get; set; }
        public string DoorWayCode { get; set; }
        public string DoorWayName { get; set; }
        public string Description { get; set; }
    }

    #endregion

    /// <summary>
    /// 门洞管理（参考旧项目 DoorWayService 风格）
    /// </summary>
    [ApiDescriptionSettings("基础数据", Name = "门洞", Order = 8)]
    [Route("/BasicData/DoorWay/")]
    public class DoorWayService : IDynamicApiController, ITransient
    {
        private readonly IMSRepository _msRepository;

        public DoorWayService(IMSRepository msRepository)
        {
            _msRepository = msRepository;
        }

        /// <summary>分页</summary>
        [HttpPost("page")]
        public async Task<PageResult<DoorWayDto>> Page(DoorWayPageInput pageInput)
        {
            var query = from doorway in _msRepository.Slave<BdDoorWayEntity>().AsQueryable()
                        select new DoorWayDto
                        {
                            Id = doorway.Id,
                            BaseCode = doorway.BaseCode,
                            PlantCode = doorway.PlantCode,
                            DoorWayCode = doorway.DoorWayCode,
                            DoorWayName = doorway.DoorWayName,
                            IsEnable = doorway.IsEnable,
                            Description = doorway.Description,
                            CreatedTime = doorway.CreatedTime,
                            CreatedUserName = doorway.CreatedUserName,
                            UpdatedTime = doorway.UpdatedTime,
                            UpdatedUserName = doorway.UpdatedUserName,
                        };

            return await query.Search(pageInput).ToADPagedListAsync(pageInput.PageNo, pageInput.PageSize);
        }

        /// <summary>创建</summary>
        [HttpPost("create")]
        public async Task Create(DoorWayCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var doorway = request.Adapt<BdDoorWayEntity>();
            if (doorway == null) throw Oops.Oh(CommonErrorCodes.COM1001);
            doorway.IsEnable = true;
            await _msRepository.Master<BdDoorWayEntity>().InsertAsync(doorway);
        }

        /// <summary>修改</summary>
        [HttpPost("update")]
        public async Task Update(DoorWayCreateOrUpdateDto request)
        {
            await ValidateCreateOrUpdate(request);
            var doorway = await _msRepository.Master<BdDoorWayEntity>().FindAsync(request.Id);
            if (doorway == null) throw Oops.Oh(CommonErrorCodes.COM1000);
            request.Adapt(doorway);
            await _msRepository.Master<BdDoorWayEntity>().UpdateAsync(doorway);
        }

        /// <summary>删除</summary>
        [HttpPost("delete")]
        public async Task Delete(long[] ids)
        {
            var list = await _msRepository.Master<BdDoorWayEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsDeleted = true);
            await _msRepository.Master<BdDoorWayEntity>().UpdateAsync(list);
        }

        /// <summary>启用/禁用</summary>
        [HttpPost("enable")]
        public async Task Enable(long[] ids, bool IsEnable)
        {
            var list = await _msRepository.Master<BdDoorWayEntity>().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (!list.Any()) throw Oops.Oh(CommonErrorCodes.COM1000);
            list.ForEach(b => b.IsEnable = IsEnable);
            await _msRepository.Master<BdDoorWayEntity>().UpdateAsync(list);
        }

        /// <summary>获取厂房下的门洞 Code、Name</summary>
        [HttpGet("codes")]
        public async Task<List<NameWithCodeDto>> GetDoorWayCodeNames(string plantCode)
        {
            var plantInfo = await _msRepository.Slave<BdPlantEntity>()
                .FirstOrDefaultAsync(c => c.PlantCode == plantCode && c.IsEnable);
            if (plantInfo == null) return new List<NameWithCodeDto>();

            return await _msRepository.Slave<BdDoorWayEntity>().Where(c => c.PlantCode == plantCode && c.IsEnable)
                .Select(c => new NameWithCodeDto { Code = c.DoorWayCode, Name = c.DoorWayName })
                .Distinct().ToListAsync();
        }

        private async Task ValidateCreateOrUpdate(DoorWayCreateOrUpdateDto request)
        {
            var baseInfo = await _msRepository.Slave<BdHomeBaseEntity>()
                .FirstOrDefaultAsync(c => c.BaseCode == request.BaseCode && c.IsEnable);
            if (baseInfo == null) throw Oops.Oh(BaseInfoErrorCodes.JD1000);

            var plantInfo = await _msRepository.Slave<BdPlantEntity>()
                .FirstOrDefaultAsync(c => c.PlantCode == request.PlantCode && c.IsEnable);
            if (plantInfo == null) throw Oops.Oh(DoorwayErrorCodes.MD1001, request.PlantCode);

            if (await _msRepository.Slave<BdDoorWayEntity>().AnyAsync(c => c.DoorWayCode == request.DoorWayCode && c.PlantCode == plantInfo.PlantCode && c.Id != request.Id))
                throw Oops.Oh(DoorwayErrorCodes.MD1002, plantInfo.PlantName, request.DoorWayCode);

            if (await _msRepository.Slave<BdDoorWayEntity>().AnyAsync(c => c.DoorWayName == request.DoorWayName && c.PlantCode == plantInfo.PlantCode && c.Id != request.Id))
                throw Oops.Oh(DoorwayErrorCodes.MD1003, plantInfo.PlantName, request.DoorWayName);
        }
    }
}
