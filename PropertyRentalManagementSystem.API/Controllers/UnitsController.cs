using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyRentalManagementSystem.Application.Common;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
using PropertyRentalManagementSystem.Application.Features.Units.Interfaces;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UnitsController : ControllerBase
    {
        private readonly IUnitService _unitService;
        private readonly IAuthorizationService _authorizationService;

        public UnitsController(
            IUnitService unitService,
            IAuthorizationService authorizationService)
        {
            _unitService = unitService;
            _authorizationService = authorizationService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<UnitDto>>> GetAllUnits([FromQuery] PaginationParams paginationParams)
        {
            var units = await _unitService.GetAllAsync(paginationParams);

            return Ok(units);
        }

        [HttpGet("by-property/{propertyId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<UnitDto>>> GetAllUnitsByPropertyId(
            [FromRoute] int propertyId,
            [FromQuery] PaginationParams paginationParams)
        {
            if (propertyId <= 0)
                return BadRequest("Invalid Property ID.");

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, propertyId, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var units = await _unitService.GetAllByPropertyIdAsync(
                propertyId, paginationParams);

            return Ok(units);
        }

        [HttpGet("{unitId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UnitDto>> GetUnitById(int unitId)
        {
            var propertyId = await _unitService.GetPropertyIdByUnitIdAsync(unitId);

            if (propertyId == null)
                return NotFound();

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, propertyId.Value, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var unit = await _unitService.GetByIdAsync(unitId);

            return Ok(unit);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UnitDto>> CreateUnit(CreateUnitDto dto)
        {
            if (dto.PropertyId <= 0)
                return BadRequest("Invalid Property ID.");

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, dto.PropertyId, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var unit = await _unitService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetUnitById),
                new { unitId = unit.UnitId },
                unit);
        }

        [HttpPut("{unitId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateUnit(int unitId, UpdateUnitDto dto)
        {
            var propertyId = await _unitService.GetPropertyIdByUnitIdAsync(unitId);

            if (propertyId == null)
                return NotFound();

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, propertyId.Value, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var isUpdated = await _unitService.UpdateAsync(unitId, dto);

            if (!isUpdated)
                return NotFound();

            return NoContent();
        }

        [HttpPut("activate/{unitId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ActivateUnit(int unitId)
        {
            var propertyId = await _unitService.GetPropertyIdByUnitIdAsync(unitId);

            if (propertyId == null)
                return NotFound();

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, propertyId.Value, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var isActivated = await _unitService.ActivateAsync(unitId);

            if (!isActivated)
                return NotFound("Unit not found.");

            return NoContent();
        }

        [HttpPut("deactivate/{unitId}")]
        [Authorize(Roles = "Administrator,PropertyManager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeactivateUnit(int unitId)
        {
            var propertyId = await _unitService.GetPropertyIdByUnitIdAsync(unitId);

            if (propertyId == null)
                return NotFound();

            var authorizationResult = await _authorizationService.AuthorizeAsync(
                User, propertyId.Value, "PropertyAccess");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var isDeactivated = await _unitService.DeactivateAsync(unitId);

            if (!isDeactivated)
                return NotFound("Unit not found.");

            return NoContent();
        }
    }
}
