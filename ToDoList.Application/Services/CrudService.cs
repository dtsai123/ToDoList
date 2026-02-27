using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Services;

public abstract class CrudService<TEntity, TDto, TCreateVm, TUpdateVm>(AppDbContext context)
    : ICrudService<TDto, TCreateVm, TUpdateVm>
    where TEntity : Entity
{
    protected AppDbContext Context { get; } = context;

    protected virtual IQueryable<TEntity> ReadQuery()
        => Context.Set<TEntity>().AsNoTracking();

    protected virtual IQueryable<TEntity> WritableQuery()
        => Context.Set<TEntity>();

    protected abstract TDto MapToDto(TEntity entity);
    protected abstract TEntity CreateEntity(TCreateVm model);
    protected abstract void ApplyUpdate(TEntity entity, TUpdateVm model);

    protected async Task<TEntity> GetRequiredAsync(Guid id, bool tracked = true, CancellationToken cancellationToken = default)
    {
        var query = tracked ? WritableQuery() : ReadQuery();
        return await query.FirstOrDefaultAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");
    }

    public virtual async Task<TDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await ReadQuery()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            .ConfigureAwait(false);

        return entity is null ? default : MapToDto(entity);
    }

    public virtual async Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await ReadQuery()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return entities.Select(MapToDto).ToList();
    }

    public virtual async Task<TDto> CreateAsync(TCreateVm model, CancellationToken cancellationToken = default)
    {
        var entity = CreateEntity(model);
        Context.Set<TEntity>().Add(entity);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(entity);
    }

    public virtual async Task<TDto> UpdateAsync(Guid id, TUpdateVm model, CancellationToken cancellationToken = default)
    {
        var entity = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        ApplyUpdate(entity, model);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(entity);
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        Context.Set<TEntity>().Remove(entity);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
