using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

public class TariffsController : AdminWriteCRUDController<TariffResponse, TariffSearch, TariffUpsertRequest, TariffUpsertRequest, ITariffService>
{
    public TariffsController(ITariffService service) : base(service)
    {
    }
}
