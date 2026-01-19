using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace LimsMini.Patients;

public interface IPatientAppService : ICrudAppService<
        PatientDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdatePatientDto>
{
}