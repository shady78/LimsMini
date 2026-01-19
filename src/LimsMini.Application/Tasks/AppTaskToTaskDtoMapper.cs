using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Mapperly;

namespace LimsMini.Tasks;

public class AppTaskToTaskDtoMapper : MapperBase<AppTask, TaskDto>
{
    public override TaskDto Map(AppTask source)
    {
        return new TaskDto
        {
            Id = source.Id,

            Title = source.Title,
            Description = source.Description,
            DueDate = source.DueDate,
            Priority = source.Priority,
            Status = source.Status,

            // Audited fields (TaskDto inherits FullAuditedEntityDto<Guid>)
            CreationTime = source.CreationTime,
            CreatorId = source.CreatorId,
            LastModificationTime = source.LastModificationTime,
            LastModifierId = source.LastModifierId,
            IsDeleted = source.IsDeleted,
            DeletionTime = source.DeletionTime,
            DeleterId = source.DeleterId
        };
    }

    public override void Map(AppTask source, TaskDto destination)
    {
        throw new NotImplementedException();
    }
}
