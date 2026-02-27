using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Mapping;
using ToDoList.Application.ViewModels;
using ToDoList.Data;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Services;

internal sealed class TagService(AppDbContext context)
    : CrudService<Tag, TagDto, CreateTagVm, UpdateTagVm>(context), ITagService
{
    protected override TagDto MapToDto(Tag entity) => entity.ToDto();

    protected override Tag CreateEntity(CreateTagVm model) => new(model.Name);

    protected override void ApplyUpdate(Tag entity, UpdateTagVm model)
    {
        entity.SetName(model.Name);
    }
}
