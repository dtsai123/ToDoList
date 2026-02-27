using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.ViewModels;

namespace ToDoList.Web.Controllers;

public class CategoriesController(ICategoryService categoryService)
    : CrudController<CategoryDto, CreateCategoryVm, UpdateCategoryVm>(categoryService)
{
    protected override Guid GetId(CategoryDto dto) => dto.Id;

    protected override CreateCategoryVm CreateDefaultModel() => new("", null, null);

    protected override UpdateCategoryVm MapToUpdateVm(CategoryDto dto) => new(dto.Name, dto.Description, dto.Color);
}
