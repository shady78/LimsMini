using LimsMini.TaskEnums;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace LimsMini.Tasks;

public class GetTaskListInput : PagedAndSortedResultRequestDto
{
    public string? Title { get; set; } // For Search
    public AppTaskStatus? Status { get; set; } // For filteration
}
