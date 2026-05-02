using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using HyggyProject.Services;
using HyggyProject.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private const string EmailConfirmationProvider = "EmailConfirmation";
        private const string EmailConfirmationTokenName = "Code";

        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtTokenService _tokenService;
        private readonly IEmailSender _emailSender;

        public AuthController(
            ApplicationContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            JwtTokenService tokenService,
            IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _emailSender = emailSender;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            var exists = await _userManager.FindByEmailAsync(dto.Email);
            if (exists != null)
            {
                return BadRequest("Email already exists.");
            }

            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }

            var fullName = string.IsNullOrWhiteSpace(dto.FullName) ? dto.Name?.Trim() : dto.FullName.Trim();
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = false,
                FullName = fullName,
                SubscribeToNews = dto.SubscribeToNews,
                FindPastOrders = dto.FindPastOrders,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            await _userManager.AddToRoleAsync(user, "User");
            await SendEmailConfirmationCodeAsync(user);

            return Ok(await BuildResponseAsync(user));
        }

        [HttpPost("confirm-email")]
        public async Task<ActionResult<AuthResponseDto>> ConfirmEmail([FromBody] ConfirmEmailDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return BadRequest("Invalid confirmation code.");
            }

            var savedCode = await _userManager.GetAuthenticationTokenAsync(user, EmailConfirmationProvider, EmailConfirmationTokenName);
            if (string.IsNullOrWhiteSpace(savedCode) || savedCode != dto.Code.Trim())
            {
                return BadRequest("Invalid confirmation code.");
            }

            user.EmailConfirmed = true;
            await _userManager.RemoveAuthenticationTokenAsync(user, EmailConfirmationProvider, EmailConfirmationTokenName);

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(await BuildResponseAsync(user));
        }

        [HttpPost("resend-confirmation")]
        public async Task<IActionResult> ResendConfirmation([FromBody] EmailDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return NoContent();
            }

            if (!user.EmailConfirmed)
            {
                await SendEmailConfirmationCodeAsync(user);
            }

            return NoContent();
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            var ok = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!ok)
            {
                return Unauthorized("Invalid credentials.");
            }

            if (!user.EmailConfirmed)
            {
                await SendEmailConfirmationCodeAsync(user);
                return Unauthorized("Email is not confirmed.");
            }

            return Ok(await BuildResponseAsync(user));
        }

        private async Task SendEmailConfirmationCodeAsync(ApplicationUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            await _userManager.SetAuthenticationTokenAsync(user, EmailConfirmationProvider, EmailConfirmationTokenName, code);

            await _emailSender.SendAsync(
                user.Email,
                "HYGGY email confirmation",
                $"Your HYGGY confirmation code is {code}.");
        }

        private async Task<AuthResponseDto> BuildResponseAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles, out var expiresAt);
            var favoriteIds = await _context.Favorites
                .AsNoTracking()
                .Where(x => x.UserId == user.Id)
                .Select(x => x.ProductId)
                .ToListAsync();

            var role = roles.FirstOrDefault() ?? "User";

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = UserProfileMapper.Map(user, role, favoriteIds)
            };
        }
    }
}
