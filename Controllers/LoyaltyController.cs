using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserModuleAPI.Services;
using UserModuleAPI.Services.LoyaltyServices;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoyaltyController : ControllerBase
    {
        private readonly ILoyaltyService _loyaltyService;
        private readonly ILoyaltyAccountService _loyaltyAccountSercvice;

        public LoyaltyController(
            ILoyaltyService loyaltyService,
            ILoyaltyAccountService loyaltyAccountService)
        {
            _loyaltyService = loyaltyService;
            _loyaltyAccountSercvice=loyaltyAccountService;
        }

        [Authorize]
        [HttpGet("my-account")]
        public async Task<IActionResult> GetMyAccount()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                throw new UnauthorizedException("User identifier claim is missing.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid user identifier format.");


            var account = await _loyaltyAccountSercvice.GetOrCreateAsync(userId);

            return Ok(account);
        }

        [Authorize]
        [HttpPost("add-flight-points")]
        public async Task<IActionResult> AddFlightPoints([FromQuery] decimal ticketPrice)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                throw new UnauthorizedException("User identifier claim is missing.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid user identifier format.");


            await _loyaltyService.AddFlightPointsAsync(userId,ticketPrice);

            return Ok("Points redeemed successfully.");
        }
    }
}