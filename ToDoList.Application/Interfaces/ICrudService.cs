namespace ToDoList.Application.Interfaces;

public interface ICrudService<TDto, in TCreateVm, in TUpdateVm>
{
    Task<TDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TDto> CreateAsync(TCreateVm model, CancellationToken cancellationToken = default);
    Task<TDto> UpdateAsync(Guid id, TUpdateVm model, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
