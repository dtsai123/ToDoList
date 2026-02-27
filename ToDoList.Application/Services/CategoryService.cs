using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Mapping;
using ToDoList.Application.ViewModels;
using ToDoList.Data;
using ToDoList.Domain.Entities;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Application.Services;

internal sealed class CategoryService(AppDbContext context)
    : CrudService<Category, CategoryDto, CreateCategoryVm, UpdateCategoryVm>(context), ICategoryService
{
    protected override CategoryDto MapToDto(Category entity) => entity.ToDto();

    protected override Category CreateEntity(CreateCategoryVm model)
    {
        var color = string.IsNullOrWhiteSpace(model.Color) ? null : new ColorHex(model.Color);
        return new Category(model.Name, model.Description, color);
    }

    protected override void ApplyUpdate(Category entity, UpdateCategoryVm model)
    {
        entity.SetName(model.Name);
        entity.SetDescription(model.Description);
        if (!string.IsNullOrWhiteSpace(model.Color))
            entity.SetColor(new ColorHex(model.Color));
    }
}
