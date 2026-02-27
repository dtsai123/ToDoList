using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.Interfaces;
using ToDoList.Domain;

namespace ToDoList.Web.Controllers;

[Authorize]
public abstract class CrudController<TDto, TCreateVm, TUpdateVm>(
    ICrudService<TDto, TCreateVm, TUpdateVm> service) : Controller
    where TDto : class
    where TCreateVm : class
    where TUpdateVm : class
{
    protected ICrudService<TDto, TCreateVm, TUpdateVm> Service { get; } = service;

    protected virtual string EntityName => typeof(TDto).Name.Replace("Dto", "");
    protected virtual string EntityNamePlural => EntityName + "s";

    protected virtual string IndexView => "~/Views/Shared/CrudIndex.cshtml";
    protected virtual string DetailsView => "~/Views/Shared/CrudDetails.cshtml";
    protected virtual string CreateView => "~/Views/Shared/CrudCreate.cshtml";
    protected virtual string EditView => "~/Views/Shared/CrudEdit.cshtml";
    protected virtual string DeleteView => "~/Views/Shared/CrudDelete.cshtml";

    protected abstract Guid GetId(TDto dto);
    protected abstract TCreateVm CreateDefaultModel();
    protected abstract TUpdateVm MapToUpdateVm(TDto dto);

    protected virtual Task PopulateCreateViewDataAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    protected virtual Task PopulateEditViewDataAsync(TDto dto, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    protected virtual Task PopulateDetailsViewDataAsync(TDto dto, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    private void SetCommonViewData(Guid? id = null)
    {
        ViewData["EntityName"] = EntityName;
        ViewData["EntityNamePlural"] = EntityNamePlural;
        if (id.HasValue) ViewData["Id"] = id.Value;
    }

    [HttpGet]
    public virtual async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        SetCommonViewData();
        var items = await Service.GetAllAsync(cancellationToken);
        return View(IndexView, items);
    }

    [HttpGet]
    public virtual async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        SetCommonViewData(id);
        var dto = await Service.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();
        await PopulateDetailsViewDataAsync(dto, cancellationToken);
        return View(DetailsView, dto);
    }

    [HttpGet]
    public virtual async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        SetCommonViewData();
        await PopulateCreateViewDataAsync(cancellationToken);
        return View(CreateView, CreateDefaultModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(TCreateVm model, CancellationToken cancellationToken)
    {
        SetCommonViewData();

        if (!ModelState.IsValid)
        {
            await PopulateCreateViewDataAsync(cancellationToken);
            return View(CreateView, model);
        }

        try
        {
            await Service.CreateAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateCreateViewDataAsync(cancellationToken);
            return View(CreateView, model);
        }
    }

    [HttpGet]
    public virtual async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        SetCommonViewData(id);
        var dto = await Service.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();
        await PopulateEditViewDataAsync(dto, cancellationToken);
        return View(EditView, MapToUpdateVm(dto));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Edit(Guid id, TUpdateVm model, CancellationToken cancellationToken)
    {
        SetCommonViewData(id);

        if (!ModelState.IsValid)
        {
            var dto = await Service.GetByIdAsync(id, cancellationToken);
            if (dto is not null) await PopulateEditViewDataAsync(dto, cancellationToken);
            return View(EditView, model);
        }

        try
        {
            await Service.UpdateAsync(id, model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var dto = await Service.GetByIdAsync(id, cancellationToken);
            if (dto is not null) await PopulateEditViewDataAsync(dto, cancellationToken);
            return View(EditView, model);
        }
    }

    [HttpGet]
    public virtual async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        SetCommonViewData(id);
        var dto = await Service.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();
        return View(DeleteView, dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken)
    {
        SetCommonViewData(id);

        try
        {
            await Service.DeleteAsync(id, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var dto = await Service.GetByIdAsync(id, cancellationToken);
            if (dto is null) return NotFound();
            return View(DeleteView, dto);
        }
    }
}
