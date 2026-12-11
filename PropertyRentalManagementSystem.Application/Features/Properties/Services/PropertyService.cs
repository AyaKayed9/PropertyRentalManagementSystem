using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Properties.Mappings;

namespace PropertyRentalManagementSystem.Application.Features.Properties.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IValidator<CreatePropertyDto> _createValidator;
        private readonly IValidator<UpdatePropertyDto> _updateValidator;

        public PropertyService(IPropertyRepository propertyRepository,
                                IValidator<CreatePropertyDto> createValidator,
                                IValidator<UpdatePropertyDto> updateValidator)
        {
            _propertyRepository = propertyRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public Task<List<PropertyDto>> GetAllAsync()
        {
            return _propertyRepository.GetAllAsync();
        }
        public Task<List<PropertyDto>> GetAllArchivedAsync()
        {
            return _propertyRepository.GetAllArchivedAsync();
        }
        public async Task<PropertyDto> GetByIdAsync(int propertyId)
        {
            if (propertyId <= 0)
                throw new ArgumentException("Invalid Property ID.");

            var property = await _propertyRepository.GetByIdAsync(propertyId);

            if (property == null)
                throw new KeyNotFoundException("Property not found.");

            return property;
        }
        public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            if (!await _propertyRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            var property = dto.ToEntity();

            await _propertyRepository.AddAsync(property);

            return property.ToDto();

        }
        public async Task<bool> UpdateAsync(int propertyId, UpdatePropertyDto dto)
        {
            if (propertyId <= 0)
                throw new ArgumentException("Invalid Property ID.");

            await _updateValidator.ValidateAndThrowAsync(dto);                      

            var property = await _propertyRepository.GetEntityByIdAsync(propertyId);

            if (property == null)
            {
                return false;
            }

            if (!await _propertyRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            dto.UpdateEntity(property);

            await _propertyRepository.UpdateAsync();

            return true;
        }
        public Task<bool> ActivateAsync(int propertyId)
        {
            if (propertyId <= 0)
                throw new ArgumentException("Invalid Property ID.");

            return _propertyRepository.ActivateAsync(propertyId);
        }
        public Task<bool> DeactivateAsync(int propertyId)
        {
            if (propertyId <= 0)
                throw new ArgumentException("Invalid Property ID.");

            return _propertyRepository.DeactivateAsync(propertyId);
        }
    }
}
