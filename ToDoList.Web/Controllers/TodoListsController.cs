using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.ViewModels;
using ToDoList.Domain;
using ToDoList.Domain.Enums;

namespace ToDoList.Web.Controllers;

public class TodoListsController(ITodoListService todoListService, ICategoryService categoryService)
    : CrudController<TodoListDto, CreateTodoListVm, UpdateTodoListVm>(todoListService)
{
    protected override string IndexView => "Index";
    protected override string DetailsView => "Details";

    protected override Guid GetId(TodoListDto dto) => dto.Id;

    protected override CreateTodoListVm CreateDefaultModel() => new("", null);

    protected override UpdateTodoListVm MapToUpdateVm(TodoListDto dto) => new(dto.Name, dto.Description);

    public override async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["EntityName"] = EntityName;
        ViewData["EntityNamePlural"] = EntityNamePlural;
        var summaries = await todoListService.GetAllSummariesAsync(cancellationToken);
        return View("Index", summaries);
    }

    public override async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        ViewData["EntityName"] = EntityName;
        ViewData["EntityNamePlural"] = EntityNamePlural;
        ViewData["Id"] = id;

        var dto = await Service.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();

        var categories = await categoryService.GetAllAsync(cancellationToken);
        ViewBag.Categories = categories;

        return View("Details", dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(Guid listId, string title, Priority priority, CancellationToken cancellationToken)
    {
        try
        {
            await todoListService.AddItemAsync(listId, title, priority, cancellationToken);
        }
        catch (DomainException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = listId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(Guid listId, Guid itemId, CancellationToken cancellationToken)
    {
        try
        {
            await todoListService.RemoveItemAsync(listId, itemId, cancellationToken);
        }
        catch (DomainException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = listId });
    }
}
