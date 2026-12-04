using Microsoft.AspNetCore.Mvc;
using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly IAuthorizationService _authorizationService;
        public PropertiesController(IPropertyService propertyService, IAuthorizationService authorizationService)
        {
            _propertyService = propertyService;
            _authorizationService = authorizationService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<PropertyDto>>> GetAllProperties()
        {
            var properties = await _propertyService.GetAllAsync();

            return Ok(properties);
        }

        [HttpGet("archived")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<List<PropertyDto>>> GetAllArchivedProperties()
        {
            var properties = await _propertyService.GetAllArchivedAsync();

            return Ok(properties);
        }

        [HttpGet("{propertyId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PropertyDto>> GetPropertyById(int propertyId)
        {
            var authorizationResult = await _authorizationService.AuthorizeAsync(User, propertyId, "PropertyAccess");

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
            }

            if (propertyId <= 0)
            {
                return BadRequest("Invalid Property ID.");
            }

            var property = await _propertyService.GetByIdAsync(propertyId);

            if (property == null)
            {
                return NotFound();
            }
          
            return Ok(property);
        }
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<PropertyDto>> CreateProperty(CreatePropertyDto dto)
        {

            var property = await _propertyService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetPropertyById),
                                   new { propertyId = property.PropertyId },
                                   property);

        }

        [HttpPut("{propertyId}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> UpdateProperty(int propertyId, UpdatePropertyDto dto)
        {
            if (propertyId <= 0)
            {
                return BadRequest("Invalid Property ID.");
            }

            var isUpdated = await _propertyService.UpdateAsync(propertyId, dto);

            if (!isUpdated)
                return NotFound("Property not found.");

            return NoContent();
        }

        [HttpPut("{propertyId}/activate")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> ActivateProperty(int propertyId)
        {
            if (propertyId <= 0) 
            {
                return BadRequest("Invalid Property ID.");
            }

            var isActivated = await _propertyService.ActivateAsync(propertyId);
            if (!isActivated)             
                return NotFound("Property not found.");
            

            return NoContent();
        }

        [HttpPut("{propertyId}/deactivate")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> DeactivateProperty(int propertyId)
        {
            if (propertyId <= 0)
            {
                return BadRequest("Invalid Property ID.");
            }

            var isDeactivated = await _propertyService.DeactivateAsync(propertyId);
            if (!isDeactivated)            
                return NotFound("Property not found.");
            

            return NoContent();
        }

    }
}
