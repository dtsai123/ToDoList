using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.ViewModels;

namespace ToDoList.Web.Controllers;

public class TagsController(ITagService tagService)
    : CrudController<TagDto, CreateTagVm, UpdateTagVm>(tagService)
{
    protected override Guid GetId(TagDto dto) => dto.Id;

    protected override CreateTagVm CreateDefaultModel() => new("");

    protected override UpdateTagVm MapToUpdateVm(TagDto dto) => new(dto.Name);
}
