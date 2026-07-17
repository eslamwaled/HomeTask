using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task27Api.Dtos;
using Task27Api.Services;

namespace Task27Api.Controllers;

[Authorize]
[Route("api/users")]
public class UsersController : ApiControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthorizationService _authorizationService;

    public UsersController(IUserService userService, IAuthorizationService authorizationService)
    {
        _userService = userService;
        _authorizationService = authorizationService;
    }

    [Authorize(Policy = "CanViewReports")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => FromResult(await _userService.GetAllAsync());

    [Authorize(Policy = "CanDeleteUsers")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => FromResult(await _userService.DeleteAsync(id));

    [HttpPut("{id:int}/profile")]
    public async Task<IActionResult> UpdateProfile(int id, UpdateProfileDto dto)
    {
        var target = await _userService.GetEntityByIdAsync(id);
        if (!target.IsSuccess)
            return FromResult(target);

        var authorization = await _authorizationService.AuthorizeAsync(User, target.Value, "CanEditProfile");
        if (!authorization.Succeeded)
            return Forbid();

        return FromResult(await _userService.UpdateProfileAsync(id, dto));
    }
}
