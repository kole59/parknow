using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Generic CRUD service. Validates requests with FluentValidation before touching the database
/// and exposes hooks for business rules (e.g. blocking a delete while a record is in use).
/// </summary>
public abstract class BaseCRUDService<TEntity, TResponse, TSearch, TInsertRequest, TUpdateRequest>
    : BaseReadService<TEntity, TResponse, TSearch>, IBaseCRUDService<TResponse, TSearch, TInsertRequest, TUpdateRequest>
    where TEntity : class
    where TSearch : BaseSearchObject, new()
{
    protected readonly IValidator<TInsertRequest> _insertValidator;
    protected readonly IValidator<TUpdateRequest> _updateValidator;

    protected BaseCRUDService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IValidator<TInsertRequest> insertValidator,
        IValidator<TUpdateRequest> updateValidator)
        : base(dbContext, mapper)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    protected virtual Task BeforeInsertAsync(TInsertRequest request, TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual Task BeforeUpdateAsync(TUpdateRequest request, TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// Throw <see cref="ClientException"/> with the reason when the record is used by other records.
    /// </summary>
    protected virtual Task BeforeDeleteAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    public virtual async Task<TResponse> InsertAsync(TInsertRequest request, CancellationToken cancellationToken = default)
    {
        await _insertValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = _mapper.Map<TEntity>(request!);
        await BeforeInsertAsync(request, entity, cancellationToken);

        _dbContext.Set<TEntity>().Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(GetId(entity), cancellationToken);
    }

    public virtual async Task<TResponse> UpdateAsync(int id, TUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await FindTrackedAsync(id, cancellationToken);

        _mapper.Map(request, entity);
        await BeforeUpdateAsync(request, entity, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(id, cancellationToken);

        await BeforeDeleteAsync(entity, cancellationToken);

        _dbContext.Set<TEntity>().Remove(entity);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new ClientException($"{EntityDisplayName} se ne može obrisati jer ga koriste drugi zapisi.", ex);
        }
    }

    protected async Task<TEntity> FindTrackedAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Set<TEntity>().FindAsync(new object[] { id }, cancellationToken);

        return entity ?? throw new NotFoundException($"{EntityDisplayName} nije pronađen.");
    }

    private int GetId(TEntity entity) => (int)_dbContext.Entry(entity).Property("Id").CurrentValue!;
}
