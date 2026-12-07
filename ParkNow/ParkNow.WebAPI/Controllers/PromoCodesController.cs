using Microsoft.AspNetCore.Authorization;
using ParkNow.Model.Constants;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Promo codes are managed by admins only. Users never list codes; they type one in and the quote validates it.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class PromoCodesController : BaseCRUDController<PromoCodeResponse, PromoCodeSearch, PromoCodeUpsertRequest, PromoCodeUpsertRequest, IPromoCodeService>
{
    public PromoCodesController(IPromoCodeService service) : base(service)
    {
    }
}
