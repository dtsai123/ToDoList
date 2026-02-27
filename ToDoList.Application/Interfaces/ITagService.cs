using ToDoList.Application.DTOs;
using ToDoList.Application.ViewModels;

namespace ToDoList.Application.Interfaces;

public interface ITagService : ICrudService<TagDto, CreateTagVm, UpdateTagVm>;
