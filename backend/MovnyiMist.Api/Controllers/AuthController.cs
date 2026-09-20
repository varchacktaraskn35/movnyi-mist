using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovnyiMist.Api.DTOs;
using MovnyiMist.Api.Models;
using MovnyiMist.Api.Services;

namespace MovnyiMist.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<ApplicationUser> userManager, TokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (await userManager.FindByEmailAsync(dto.Email) is not null)
            return Conflict(new { error = "Користувач із такою електронною поштою вже існує." });

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = dto.DisplayName.Trim(),
            LevelId = dto.LevelId
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(x => x.Description) });

        return Ok(new AuthResponseDto(tokenService.CreateToken(user), user.Email!, user.DisplayName));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { error = "Неправильна електронна пошта або пароль." });

        return Ok(new AuthResponseDto(tokenService.CreateToken(user), user.Email!, user.DisplayName));
    }
}
