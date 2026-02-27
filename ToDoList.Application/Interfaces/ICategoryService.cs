using ToDoList.Application.DTOs;
using ToDoList.Application.ViewModels;

namespace ToDoList.Application.Interfaces;

public interface ICategoryService : ICrudService<CategoryDto, CreateCategoryVm, UpdateCategoryVm>;
