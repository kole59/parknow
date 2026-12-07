using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;
using ParkNow.Services.Images;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// User administration (Admin) and the signed-in user's own profile (/Users/Me).
/// </summary>
public class UsersController : BaseCRUDController<UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest, IUserService>
{
    public UsersController(IUserService service) : base(service)
    {
    }

    // ------------------------------------------------------------------ admin

    [Authorize(Roles = Roles.Admin)]
    public override Task<PageResult<UserResponse>> GetAll([FromQuery] UserSearch? search, CancellationToken cancellationToken)
        => base.GetAll(search, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<UserResponse> GetById(int id, CancellationToken cancellationToken)
        => base.GetById(id, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<UserResponse> Insert([FromBody] UserInsertRequest request, CancellationToken cancellationToken)
        => base.Insert(request, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<UserResponse> Update(int id, [FromBody] UserUpdateRequest request, CancellationToken cancellationToken)
        => base.Update(id, request, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => base.Delete(id, cancellationToken);

    // ------------------------------------------------------------------ my profile

    [HttpGet("Me")]
    public Task<UserResponse> GetMe(CancellationToken cancellationToken)
        => _service.GetMeAsync(cancellationToken);

    [HttpGet("Me/Stats")]
    public Task<UserStatsResponse> GetMyStats(CancellationToken cancellationToken)
        => _service.GetMyStatsAsync(cancellationToken);

    [HttpPut("Me")]
    public Task<UserResponse> UpdateMe([FromBody] MyProfileUpdateRequest request, CancellationToken cancellationToken)
        => _service.UpdateMeAsync(request, cancellationToken);

    [HttpPut("Me/Password")]
    public async Task<IActionResult> ChangeMyPassword([FromBody] UserPasswordChangeRequest request, CancellationToken cancellationToken)
    {
        await _service.ChangeMyPasswordAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPut("Me/ProfileImage")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageContent.MaxSizeBytes + 64 * 1024)]
    public async Task<UserResponse> SetMyProfileImage(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            throw new ClientException("Odaberite sliku.");
        }

        if (file.Length > ImageContent.MaxSizeBytes)
        {
            throw new ClientException("Slika može imati najviše 2 MB.");
        }

        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, cancellationToken);
        return await _service.SetMyProfileImageAsync(memory.ToArray(), cancellationToken);
    }

    [HttpDelete("Me/ProfileImage")]
    public Task<UserResponse> RemoveMyProfileImage(CancellationToken cancellationToken)
        => _service.RemoveMyProfileImageAsync(cancellationToken);

    [HttpPost("Me/Deactivate")]
    public async Task<IActionResult> DeactivateMe([FromBody] DeactivateAccountRequest request, CancellationToken cancellationToken)
    {
        await _service.DeactivateMeAsync(request.Password, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Profile image of any user (shown next to reviews and in the admin list).
    /// </summary>
    [HttpGet("{id:int}/ProfileImage")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> GetProfileImage(int id, CancellationToken cancellationToken)
    {
        var image = await _service.GetProfileImageAsync(id, cancellationToken);
        return image == null ? NotFound() : File(image.Value.Content, image.Value.MimeType);
    }
}
