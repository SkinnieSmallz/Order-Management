using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Models.Entities;
using AngularDemoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace AngularDemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid input data"
                });
            }

            var result = await _authService.AuthenticateAsync(loginRequest);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new RegisterResponseDto
                {
                    Success = false,
                    Message = "Invalid input data"
                });
            }

            var response = await _authService.RegisterAsync(registerRequest);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        //[HttpPost("refresh")]
        //public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new RefreshTokenResponseDto
        //        {
        //            Success = false,
        //            Message = "Invalid input data"
        //        });
        //    }

        //    var result = await _authService.RefreshTokenAsync(request);

        //    if (!result.Success)
        //    {
        //        return Unauthorized(result);
        //    }

        //    return Ok(result);
        //}
    }
}
