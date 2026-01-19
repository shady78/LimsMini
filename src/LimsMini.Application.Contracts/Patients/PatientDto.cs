using System;
using Volo.Abp.Application.Dtos;

namespace LimsMini.Patients;

public class PatientDto : FullAuditedEntityDto<Guid>
{
    public string Code { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public DateTime? BirthDate { get; set; }
}