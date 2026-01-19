using LimsMini.TaskEnums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace LimsMini.Tasks;

public class AppTask : FullAuditedAggregateRoot<Guid>
{
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public DateTime? DueDate { get; private set; }
    public AppTaskPriority Priority { get; private set; }
    public AppTaskStatus Status { get; private set; }

    protected AppTask() { }
    public AppTask(Guid id, string title, string? description, DateTime? dueDate,
       AppTaskPriority priority, AppTaskStatus status)
       : base(id)
    {
        SetTitle(title);
        SetDescription(description);
        SetDueDate(dueDate);
        SetPriority(priority);
        SetStatus(status);
    }


    // Domain Methods 
    public void SetTitle(string title)
    {
        Title = title?.Trim() ?? "";
        if (Title.Length is 0)
            throw new ArgumentException("Title is required.");
        if (Title.Length > 128)
            throw new ArgumentException("Title max length is 128.");
    }

    public void SetDescription(string? description)
    {
        if (description != null && description.Length > 2048)
            throw new ArgumentException("Description max length is 2048.");
        Description = description;
    }

    public void SetDueDate(DateTime? dueDate)
    {
        DueDate = dueDate;
    }

    public void SetPriority(AppTaskPriority priority) => Priority = priority;

    public void SetStatus(AppTaskStatus status) => Status = status;
}
