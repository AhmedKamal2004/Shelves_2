using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shelves.Domain;
using Shelves.Services.Auth.AuthServices;
using Shelves.Services.DTO;

namespace Shelves.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Auth2Controller : BaseApiController
    {
        private readonly IAuthService _authService;
        public Auth2Controller(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }

            return Ok(new { token = result.Token, ExpireOn = result.ExpiresOn });
        }

        [HttpPost("token")]
        public async Task<IActionResult> GetToken([FromBody] TokenModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.GetTokenAsync(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }

            return Ok(new { token = result.Token, ExpireOn = result.ExpiresOn });
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRoleAsync(AddRoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.AddRoleAsync(model);

            if (!string.IsNullOrEmpty(result))
            {
                return BadRequest(result);
            }


            return Ok(model);
        }

    }
}
