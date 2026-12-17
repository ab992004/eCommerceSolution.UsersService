using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

public class AuthController : CustomControllerBase
{
  private readonly IUsersService _usersService;

  public AuthController(IUsersService usersService)
  {
    _usersService = usersService;
  }
  [HttpPost("login")]
  public async Task<ActionResult<AuthenticationResponse?>> Login(LoginRequest request)
  {
    if(request == null)
    {
      return BadRequest();
    }
    var response = await _usersService.Login(request);
    if(response == null || response.Success == false)
    {
      return Unauthorized(response);
    }
    return Ok(response);
  }
  [HttpPost("register")]
  public async Task<ActionResult<AuthenticationResponse?>> Register(RegisterRequest request)
  {
    if (request == null)
    {
      return BadRequest();
    }
    var response = await _usersService.Register(request);
    if(response == null || response.Success == false)
    {
      return BadRequest(response);
    }
    return Ok(response);
  }


}
