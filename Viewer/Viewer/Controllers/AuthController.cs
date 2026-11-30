using Microsoft.AspNetCore.Mvc;

namespace Viewer.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using Viewer.Models;

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly APS _aps;

        public AuthController(APS aps)
        {
            _aps = aps;
        }

        [HttpGet("token")]
        public async Task<IActionResult> GetAccessToken()
        {
            var token = await _aps.GetPublicToken();
            return Ok(new
            {
                access_token = token.AccessToken,
                expires_in = (long)Math.Round((token.ExpiresAt - DateTime.UtcNow).TotalSeconds)
            });
        }
    }
}
