using LimsMini.TaskEnums;
using System;
using Volo.Abp.Application.Dtos;

namespace LimsMini.Tasks;

public class TaskDto : FullAuditedEntityDto<Guid>
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public AppTaskPriority Priority { get; set; }
    public AppTaskStatus Status { get; set; }
}
