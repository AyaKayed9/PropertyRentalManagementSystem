using FluentValidation;
using PropertyRentalManagementSystem.Application.Common;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
using PropertyRentalManagementSystem.Application.Features.Units.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Units.Mappings;

namespace PropertyRentalManagementSystem.Application.Features.Units.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _unitRepository;
        private readonly IValidator<CreateUnitDto> _createValidator;
        private readonly IValidator<UpdateUnitDto> _updateValidator;
        private readonly IValidator<PaginationParams> _paginationValidator;

        public UnitService(IUnitRepository unitRepository, IValidator<CreateUnitDto> createValidator,
                            IValidator<UpdateUnitDto> updateValidator, IValidator<PaginationParams> paginationValidator)
        { 
            _unitRepository = unitRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _paginationValidator = paginationValidator;
        }
        public async Task<PagedResultDto<UnitDto>> GetAllAsync(PaginationParams paginationParams)
        {
            await _paginationValidator.ValidateAndThrowAsync(paginationParams);
            return await _unitRepository.GetAllAsync(paginationParams);
        }
        public async Task<PagedResultDto<UnitDto>> GetAllByPropertyIdAsync(int propertyId, PaginationParams paginationParams)
        {
            if (propertyId <= 0)
                throw new ArgumentException("Invalid Property ID.");

            await _paginationValidator.ValidateAndThrowAsync(paginationParams);
            return await _unitRepository.GetAllByPropertyIdAsync(propertyId, paginationParams);
        }
        public Task<bool> ActivateAsync(int unitId)
        {
            if (unitId <= 0)
                throw new ArgumentException("Invalid Unit ID.");
            return _unitRepository.ActivateAsync(unitId);
        }
        public Task<bool> DeactivateAsync(int unitId)
        {
            if (unitId <= 0)
                throw new ArgumentException("Invalid Unit ID.");
            return _unitRepository.DeactivateAsync(unitId);
        }
        public async Task<UnitDto> GetByIdAsync(int unitId)
        {
            if (unitId <= 0)
                throw new ArgumentException("Invalid Unit ID.");

            var unit = await _unitRepository.GetByIdAsync(unitId);
            if (unit == null) 
            {
                throw new KeyNotFoundException("Unit is not found");
            }
            return unit;
        }
        public Task<int?> GetPropertyIdByUnitIdAsync(int unitId)
        {
            return _unitRepository.GetPropertyIdByUnitIdAsync(unitId);
        }
        public async Task<UnitDto> CreateAsync(CreateUnitDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            if (!await _unitRepository.IsPropertyActiveAsync(dto.PropertyId)) 
            {
                throw new ArgumentException("Property does not exist or is inactive.");
            }

            if (!await _unitRepository.IsPropertySubTypeValidAsync(dto.PropertyId, dto.PropertySubTypeId)) 
            {
                throw new ArgumentException("Invalid Property Subtype.");
            }
            if (await _unitRepository.IsUnitNumberExistAsync(dto.PropertyId, dto.UnitNumber)) 
            {
                throw new ArgumentException("Unit number already exist, Choose another one.");
            }

            var unit = dto.ToEntity();

            await _unitRepository.AddAsync(unit);

            return unit.ToDto();
        }

        public async Task<bool> UpdateAsync(int unitId, UpdateUnitDto dto)
        {
            if (unitId <= 0)
                throw new ArgumentException("Invalid Unit ID.");

            await _updateValidator.ValidateAndThrowAsync(dto);
            
            var unit = await _unitRepository.GetEntityByIdAsync(unitId);

            if (unit == null)
            {
                return false;
            }
            if (await _unitRepository.IsUnitNumberExistAsync(unit.PropertyId, unitId, dto.UnitNumber)) 
            {
                throw new ArgumentException("Unit number already exist, Choose another one.");
            }

            dto.UpdateEntity(unit);

            await _unitRepository.UpdateAsync();

            return true;
        }
        
    }
}
