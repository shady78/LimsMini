using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace LimsMini.Patients;

public class Patient : FullAuditedAggregateRoot<Guid>
{
    public string Code { get; protected set; } = default!;
    public string FullName { get; protected set; } = default!;
    public string Phone { get; protected set; } = default!;
    public DateTime? BirthDate { get; protected set; }

    protected Patient() { } // for EF

    public Patient(Guid id, string code, string fullName, string phone, DateTime? birthDate = null)
        : base(id)
    {
        SetCode(code);
        SetFullName(fullName);
        SetPhone(phone);
        BirthDate = birthDate;
    }

    public void SetCode(string code)
    {
        Code = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 32);
    }

    public void SetFullName(string fullName)
    {
        FullName = Check.NotNullOrWhiteSpace(fullName, nameof(fullName), maxLength: 128);
    }

    public void SetPhone(string phone)
    {
        Phone = Check.NotNullOrWhiteSpace(phone, nameof(phone), maxLength: 32);
    }
}