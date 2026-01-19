using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
namespace LimsMini.Tasks;

public class TaskAppService : ApplicationService
{
    public readonly IRepository<AppTask, Guid> _taskRepo;

    public TaskAppService(IRepository<AppTask, Guid> taskRepo)
    {
        _taskRepo = taskRepo;
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto input)
    {
        var entity = new AppTask(
            GuidGenerator.Create(),
            input.Title,
            input.Description,
            input.DueDate,
            input.Priority,
            input.Status
        );

        await _taskRepo.InsertAsync(entity, autoSave: true);
        return ObjectMapper.Map<AppTask, TaskDto>(entity);
    }

    public async Task<PagedResultDto<TaskDto>> GetListAsync(GetTaskListInput input)
    {
        var queryable = await _taskRepo.GetQueryableAsync();

        // Filter by status
        if (input.Status.HasValue)
            queryable = queryable.Where(x => x.Status == input.Status.Value);

        // Search by title
        if (!input.Title.IsNullOrWhiteSpace())
        {
            var keyword = input.Title.Trim();
            queryable = queryable.Where(x => x.Title.Contains(keyword));
        }

    

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
        );

        return new PagedResultDto<TaskDto>(
            totalCount,
            items.Select(ObjectMapper.Map<AppTask, TaskDto>).ToList()
        );
    }

    public async Task<TaskDto> UpdateAsync(Guid id, UpdateTaskDto input)
    {
        var entity = await _taskRepo.GetAsync(id);

        // Domain methods (DDD) instead of entity.Title and else 
        entity.SetTitle(input.Title);
        entity.SetDescription(input.Description);
        entity.SetDueDate(input.DueDate);
        entity.SetPriority(input.Priority);
        entity.SetStatus(input.Status);

        await _taskRepo.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<AppTask, TaskDto>(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        // Soft delete automatically because entity inherits FullAuditedAggregateRoot
        await _taskRepo.DeleteAsync(id, autoSave: true);
    }
}
