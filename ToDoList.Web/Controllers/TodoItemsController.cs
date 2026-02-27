using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.ViewModels;
using ToDoList.Domain;
using ToDoList.Domain.Enums;

namespace ToDoList.Web.Controllers;

public class TodoItemsController(
    ITodoItemService todoItemService,
    ITodoListService todoListService,
    ICategoryService categoryService,
    ITagService tagService)
    : CrudController<TodoItemDto, CreateTodoItemVm, UpdateTodoItemVm>(todoItemService)
{
    protected override string IndexView => "Index";
    protected override string DetailsView => "Details";
    protected override string CreateView => "Create";
    protected override string EditView => "Edit";

    protected override Guid GetId(TodoItemDto dto) => dto.Id;

    protected override CreateTodoItemVm CreateDefaultModel()
        => new("", Guid.Empty);

    protected override UpdateTodoItemVm MapToUpdateVm(TodoItemDto dto)
        => new(dto.Title, dto.Description,
            Enum.Parse<Priority>(dto.Priority),
            dto.CategoryId,
            dto.DueDate,
            Enum.Parse<RecurrencePattern>(dto.Recurrence));

    private async Task PopulateDropdownsAsync(CancellationToken cancellationToken)
    {
        var lists = await todoListService.GetAllAsync(cancellationToken);
        var categories = await categoryService.GetAllAsync(cancellationToken);

        ViewBag.TodoLists = new SelectList(lists, "Id", "Name");
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        ViewBag.Priorities = Enum.GetValues<Priority>();
        ViewBag.Recurrences = Enum.GetValues<RecurrencePattern>();
    }

    protected override async Task PopulateCreateViewDataAsync(CancellationToken cancellationToken = default)
        => await PopulateDropdownsAsync(cancellationToken);

    protected override async Task PopulateEditViewDataAsync(TodoItemDto dto, CancellationToken cancellationToken = default)
        => await PopulateDropdownsAsync(cancellationToken);

    protected override async Task PopulateDetailsViewDataAsync(TodoItemDto dto, CancellationToken cancellationToken = default)
    {
        var allTags = await tagService.GetAllAsync(cancellationToken);
        var assignedTagIds = dto.Tags.Select(t => t.Id).ToHashSet();
        ViewBag.UnassignedTags = allTags.Where(t => !assignedTagIds.Contains(t.Id)).ToList();

        var lists = await todoListService.GetAllAsync(cancellationToken);
        ViewBag.TodoListName = lists.FirstOrDefault(l => l.Id == dto.TodoListId)?.Name ?? "Unknown";
    }

    public override async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["EntityName"] = EntityName;
        ViewData["EntityNamePlural"] = EntityNamePlural;

        IReadOnlyList<TodoItemDto> items;

        if (Request.Query.TryGetValue("listId", out var listIdValue) && Guid.TryParse(listIdValue, out var listId))
        {
            items = await todoItemService.GetByListIdAsync(listId, cancellationToken);
            ViewBag.ListId = listId;
            var list = await todoListService.GetByIdAsync(listId, cancellationToken);
            ViewBag.ListName = list?.Name ?? "Unknown";
        }
        else
        {
            items = await Service.GetAllAsync(cancellationToken);
        }

        return View("Index", items);
    }

    public override async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewData["EntityName"] = EntityName;
        ViewData["EntityNamePlural"] = EntityNamePlural;
        await PopulateDropdownsAsync(cancellationToken);

        var listId = Guid.Empty;
        if (Request.Query.TryGetValue("listId", out var listIdValue) && Guid.TryParse(listIdValue, out var parsed))
            listId = parsed;

        var model = new CreateTodoItemVm("", listId);
        return View("Create", model);
    }

    // Lifecycle actions
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        try { await todoItemService.StartAsync(id, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        try { await todoItemService.CompleteAsync(id, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        try { await todoItemService.CancelAsync(id, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken)
    {
        try { await todoItemService.ReopenAsync(id, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    // Tag actions
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTag(Guid itemId, Guid tagId, CancellationToken cancellationToken)
    {
        try { await todoItemService.AddTagAsync(itemId, tagId, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = itemId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveTag(Guid itemId, Guid tagId, CancellationToken cancellationToken)
    {
        try { await todoItemService.RemoveTagAsync(itemId, tagId, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = itemId });
    }

    // Checklist actions
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddChecklistEntry(Guid itemId, string title, CancellationToken cancellationToken)
    {
        try { await todoItemService.AddChecklistEntryAsync(itemId, title, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = itemId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveChecklistEntry(Guid itemId, Guid entryId, CancellationToken cancellationToken)
    {
        try { await todoItemService.RemoveChecklistEntryAsync(itemId, entryId, cancellationToken); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = itemId });
    }
}
