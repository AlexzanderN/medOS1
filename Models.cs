using System;
using System.Collections.Generic;

namespace MedicalRecords
{

public sealed class Patient
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}

public sealed class Visit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public DateTime Date { get; set; }
    public string Specialist { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Recommendations { get; set; } = string.Empty;
}

public sealed class MedicalRecordStore
{
    public List<Patient> Patients { get; set; } = new();
    public List<Visit> Visits { get; set; } = new();
}
}
