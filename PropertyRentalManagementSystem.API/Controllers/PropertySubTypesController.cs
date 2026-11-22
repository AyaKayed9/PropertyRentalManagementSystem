using Microsoft.AspNetCore.Mvc;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertySubTypesController : ControllerBase
    {
        private readonly IPropertySubTypeService _propertySubTypeService;
        public PropertySubTypesController(IPropertySubTypeService propertySubTypeService)
        {
            _propertySubTypeService = propertySubTypeService;
        }
        

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PropertySubTypeDTO>>> GetAllPropertySubTypes()
        {
            var propertySubTypes =await _propertySubTypeService.GetAllAsync();

            return Ok(propertySubTypes);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PropertySubTypeDTO>> GetPropertySubTypeById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }

            var propertySubType = await _propertySubTypeService.GetByIdAsync(id);

            if (propertySubType == null)
            {
                return NotFound();
            }

            return Ok(propertySubType);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<PropertySubTypeDTO>> CreatePropertySubType(CreatePropertySubTypeDTO dto)
        {
            var propertySubType = await _propertySubTypeService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetPropertySubTypeById),
                                   new { id = propertySubType.PropertySubTypeId },
                                   propertySubType);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdatePropertySubType(int id, UpdatePropertySubTypeDTO dto)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }
            var isUpdated = await _propertySubTypeService.UpdateAsync(id, dto);

            if (!isUpdated)
                return NotFound("Property SubType not found.");

            return NoContent();
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeletePropertySubType(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }

            var isDeleted = await _propertySubTypeService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Property SubType not found.");

            return NoContent();
        }
    }
}
