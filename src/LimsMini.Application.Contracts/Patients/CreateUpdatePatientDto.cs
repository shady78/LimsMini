using System;
using System.ComponentModel.DataAnnotations;

namespace LimsMini.Patients;

public class CreateUpdatePatientDto
{
    [Required, StringLength(32)]
    public string Code { get; set; } = default!;

    [Required, StringLength(128)]
    public string FullName { get; set; } = default!;

    [Required, StringLength(32)]
    public string Phone { get; set; } = default!;

    public DateTime? BirthDate { get; set; }
}