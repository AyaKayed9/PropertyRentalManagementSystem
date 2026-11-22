using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Mappings;
using System.Linq.Expressions;


namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Services
{
    public class PropertySubTypeService : IPropertySubTypeService
    {
        private readonly IPropertySubTypeRepository _propertySubTypeRepository;
        private readonly IValidator<CreatePropertySubTypeDTO> _createValidator;
        private readonly IValidator<UpdatePropertySubTypeDTO> _updateValidator;

        public PropertySubTypeService(IPropertySubTypeRepository propertySubTypeRepository,
                                       IValidator<CreatePropertySubTypeDTO> createValidator,
                                       IValidator<UpdatePropertySubTypeDTO> updateValidator)
        { 
            _propertySubTypeRepository = propertySubTypeRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public Task<List<PropertySubTypeDTO>> GetAllAsync()
        {
            return  _propertySubTypeRepository.GetAllAsync();
        }

        public Task<PropertySubTypeDTO?> GetByIdAsync(int id)
        {
            return _propertySubTypeRepository.GetByIdAsync(id);
        }
        public async Task<PropertySubTypeDTO> CreateAsync(CreatePropertySubTypeDTO dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid) 
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }
            if (!await _propertySubTypeRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            var propertySubType = dto.ToEntity();

            await _propertySubTypeRepository.AddAsync(propertySubType);

            return propertySubType.ToDto();
        }
        public async Task<bool> UpdateAsync(int id, UpdatePropertySubTypeDTO dto)
        {
            var propertySubType = await _propertySubTypeRepository.GetEntityByIdAsync(id);

            if (propertySubType == null)
            {
                return false;
            }

            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            if (!await _propertySubTypeRepository.PropertyTypeExistsAsync(dto.PropertyTypeId))
            {
                throw new ArgumentException("Invalid Property Type.");
            }

            dto.UpdateEntity(propertySubType);

            await _propertySubTypeRepository.UpdateAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var propertySubType = await _propertySubTypeRepository.GetEntityByIdAsync(id);

            if (propertySubType == null)
            {
                return false;
            }

            await _propertySubTypeRepository.DeleteAsync(propertySubType);


            return true;
        }
    }
}
