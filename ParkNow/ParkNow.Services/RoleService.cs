using MapsterMapper;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class RoleService : BaseReadService<Role, RoleResponse, RoleSearch>, IRoleService
{
    public RoleService(ParkNowDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
    {
    }

    protected override string EntityDisplayName => "Uloga";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name" };

    protected override string DefaultSort => "Name asc";

    protected override IQueryable<Role> ApplyFilters(IQueryable<Role> query, RoleSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(r => r.Name.Contains(search.Name));
        }

        return query;
    }
}
