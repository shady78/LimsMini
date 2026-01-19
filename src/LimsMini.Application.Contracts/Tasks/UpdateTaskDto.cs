using LimsMini.TaskEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LimsMini.Tasks;

public class UpdateTaskDto
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public AppTaskPriority Priority { get; set; } 
    public AppTaskStatus Status { get; set; }
}
