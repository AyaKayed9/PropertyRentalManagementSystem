using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PropertyRentalManagementSystem.Application.Features.Auth;
using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        private CookieOptions CreateCookieOptions(DateTime expires)
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = expires,
                Path = "/"
            };
        }

        [AllowAnonymous]
        [HttpGet("csrf-token")]
        public IActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery)
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new
            {
                RequestToken = tokens.RequestToken
            });
        }
        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting("LoginLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto, [FromHeader(Name = "X-CSRF-TOKEN")] string csrfToken)
        {
            var result = await _authService.LoginAsync(dto);

            var accessTokenExpires = result.AccessTokenExpirationDate;
            var refreshTokenExpires = result.RefreshTokenExpirationDate;

            Response.Cookies.Append(
                "AccessToken",
                result.AccessToken,
                CreateCookieOptions(accessTokenExpires));

            Response.Cookies.Append(
                "RefreshToken",
                result.RefreshToken,
                CreateCookieOptions(refreshTokenExpires));

            var response = new LoginResponseDto
            {
                UserId = result.UserId,
                UserRoles = result.UserRoles,
                AccessTokenExpirationDate = result.AccessTokenExpirationDate
            };

            return Ok(response);
        }
        [AllowAnonymous]
        [HttpPost("refresh")]
        [EnableRateLimiting("RefreshLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LoginResponseDto>> Refresh([FromHeader(Name = "X-CSRF-TOKEN")] string csrfToken)
        {
            var refreshToken = Request.Cookies["RefreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized();
            }

            var result = await _authService.RefreshAsync(refreshToken);

            Response.Cookies.Append(
                "AccessToken",
                result.AccessToken,
                CreateCookieOptions(result.AccessTokenExpirationDate));

            Response.Cookies.Append(
                "RefreshToken",
                result.RefreshToken,
                CreateCookieOptions(result.RefreshTokenExpirationDate));

            var response = new LoginResponseDto
            {
                UserId = result.UserId,
                UserRoles = result.UserRoles,
                AccessTokenExpirationDate = result.AccessTokenExpirationDate
            };

            return Ok(response);
        }
        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout([FromHeader(Name = "X-CSRF-TOKEN")] string csrfToken)
        {
            var refreshToken = Request.Cookies["RefreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken);
            }

            Response.Cookies.Delete(
                "AccessToken",
                CreateCookieOptions(DateTime.UtcNow));

            Response.Cookies.Delete(
                "RefreshToken",
                CreateCookieOptions(DateTime.UtcNow));

            return Ok();
        }
    }
}
