using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Mappings;


namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Services
{
    public class PropertySubTypeService : IPropertySubTypeService
    {
        private readonly IPropertySubTypeRepository _propertySubTypeRepository;
        private readonly IValidator<CreatePropertySubTypeDto> _createValidator;
        private readonly IValidator<UpdatePropertySubTypeDto> _updateValidator;

        public PropertySubTypeService(IPropertySubTypeRepository propertySubTypeRepository,
                                       IValidator<CreatePropertySubTypeDto> createValidator,
                                       IValidator<UpdatePropertySubTypeDto> updateValidator)
        {
            _propertySubTypeRepository = propertySubTypeRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public Task<List<PropertySubTypeDto>> GetAllAsync()
        {
            return _propertySubTypeRepository.GetAllAsync();
        }

        public async Task<PropertySubTypeDto> GetByIdAsync(int propertySubTypeId)
        {
            if (propertySubTypeId <= 0)
                throw new ArgumentException("Invalid Property subtype ID.");

            var propertySubType = await _propertySubTypeRepository.GetByIdAsync(propertySubTypeId);
            if (propertySubType == null) 
            {
                throw new KeyNotFoundException("Property subtype not found.");
            }

            return propertySubType;
        }
        public async Task<PropertySubTypeDto> CreateAsync(CreatePropertySubTypeDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);
            if (!await _propertySubTypeRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            var propertySubType = dto.ToEntity();

            await _propertySubTypeRepository.AddAsync(propertySubType);

            return propertySubType.ToDto();
        }
        public async Task<bool> UpdateAsync(int propertySubTypeId, UpdatePropertySubTypeDto dto)
        {
            if (propertySubTypeId <= 0)
                throw new ArgumentException("Invalid Property subtype ID.");

            var propertySubType = await _propertySubTypeRepository.GetEntityByIdAsync(propertySubTypeId);

            if (propertySubType == null)
            {
                return false;
            }

            await _updateValidator.ValidateAndThrowAsync(dto);

            if (!await _propertySubTypeRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            dto.UpdateEntity(propertySubType);

            await _propertySubTypeRepository.UpdateAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int propertySubTypeId)
        {
            if (propertySubTypeId <= 0)
                throw new ArgumentException("Invalid Property subtype ID.");

            var propertySubType = await _propertySubTypeRepository.GetEntityByIdAsync(propertySubTypeId);

            if (propertySubType == null)
            {
                return false;
            }
            if (await _propertySubTypeRepository.HasUnitsAsync(propertySubTypeId))
            {
                throw new InvalidOperationException("Cannot delete this PropertySubType because it has associated units.");
            }
            await _propertySubTypeRepository.DeleteAsync(propertySubType);

            return true;
        }
    }
}
