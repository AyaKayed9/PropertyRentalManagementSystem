using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Authorize]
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
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<PropertySubTypeDto>>> GetAllPropertySubTypes()
        {
            var propertySubTypes =await _propertySubTypeService.GetAllAsync();

            return Ok(propertySubTypes);
        }

        [HttpGet("{propertySubTypeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<PropertySubTypeDto>> GetPropertySubTypeById(int propertySubTypeId)
        {
            if (propertySubTypeId <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }

            var propertySubType = await _propertySubTypeService.GetByIdAsync(propertySubTypeId);

            if (propertySubType == null)
            {
                return NotFound();
            }

            return Ok(propertySubType);
        }
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<PropertySubTypeDto>> CreatePropertySubType(CreatePropertySubTypeDto dto)
        {
            var propertySubType = await _propertySubTypeService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetPropertySubTypeById),
                                   new { id = propertySubType.PropertySubTypeId },
                                   propertySubType);
        }

        [HttpPut("{propertySubTypeId}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdatePropertySubType(int propertySubTypeId, UpdatePropertySubTypeDto dto)
        {
            if (propertySubTypeId <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }
            var isUpdated = await _propertySubTypeService.UpdateAsync(propertySubTypeId, dto);

            if (!isUpdated)
                return NotFound("Property SubType not found.");

            return NoContent();
        }
        [HttpDelete("{propertySubTypeId}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeletePropertySubType(int propertySubTypeId)
        {
            if (propertySubTypeId <= 0)
            {
                return BadRequest("Invalid Property SubType ID.");
            }

            var isDeleted = await _propertySubTypeService.DeleteAsync(propertySubTypeId);

            if (!isDeleted)
                return NotFound("Property SubType not found.");

            return NoContent();
        }
    }
}
