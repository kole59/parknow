using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Parking reviews: everyone signed in reads them, a user writes one per parking from a completed reservation,
/// the author edits or removes it within 48 h, and an admin removes inappropriate ones.
/// </summary>
public class ReviewsController : BaseReadController<ReviewResponse, ReviewSearch, IReviewService>
{
    public ReviewsController(IReviewService service) : base(service)
    {
    }

    [Authorize(Roles = Roles.User)]
    [HttpPost]
    public Task<ReviewResponse> Insert([FromBody] ReviewInsertRequest request, CancellationToken cancellationToken)
        => _service.InsertAsync(request, cancellationToken);

    [Authorize(Roles = Roles.User)]
    [HttpPut("{id:int}")]
    public Task<ReviewResponse> Update(int id, [FromBody] ReviewUpdateRequest request, CancellationToken cancellationToken)
        => _service.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
