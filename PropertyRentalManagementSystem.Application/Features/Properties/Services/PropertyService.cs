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
        public Task<PropertyDto?> GetByIdAsync(int propertyId)
        {
            return _propertyRepository.GetByIdAsync(propertyId);
        }        
        public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto)
        {
           
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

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
            var property = await _propertyRepository.GetEntityByIdAsync(propertyId);

            if (property == null)
            {
                return false;
            }

            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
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
            return _propertyRepository.ActivateAsync(propertyId);
        }
        public Task<bool> DeactivateAsync(int propertyId)
        {
            return _propertyRepository.DeactivateAsync(propertyId);
        }
    }
}
