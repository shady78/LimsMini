using LimsMini.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace LimsMini.Patients;

[AllowAnonymous]
public class PatientAppService :
    CrudAppService<Patient, PatientDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePatientDto>,
    IPatientAppService
{
    public PatientAppService(IRepository<Patient, Guid> repository)
        : base(repository)
    {
        GetPolicyName = LimsMiniPermissions.Patients.Default;
        GetListPolicyName = LimsMiniPermissions.Patients.Default;
        CreatePolicyName = LimsMiniPermissions.Patients.Create;
        UpdatePolicyName = LimsMiniPermissions.Patients.Update;
        DeletePolicyName = LimsMiniPermissions.Patients.Delete;
    }
}