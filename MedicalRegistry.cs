using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MedicalRecords
{

public sealed class MedicalRegistry
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private MedicalRecordStore _store;

    public MedicalRegistry(string filePath)
    {
        _filePath = filePath;
        _store = Load();
    }

    public IReadOnlyList<Patient> Patients => _store.Patients;

    public Patient RegisterPatient(string fullName, DateTime birthDate, string phone)
    {
        var patient = new Patient
        {
            FullName = fullName.Trim(),
            BirthDate = birthDate.Date,
            Phone = phone.Trim()
        };

        _store.Patients.Add(patient);
        Save();
        return patient;
    }

    public Visit AddVisit(
        Guid patientId,
        DateTime date,
        string specialist,
        string doctorName,
        string diagnosis,
        string recommendations)
    {
        if (!_store.Patients.Any(patient => patient.Id == patientId))
        {
            throw new InvalidOperationException("Пациент не найден.");
        }

        var visit = new Visit
        {
            PatientId = patientId,
            Date = date,
            Specialist = specialist.Trim(),
            DoctorName = doctorName.Trim(),
            Diagnosis = diagnosis.Trim(),
            Recommendations = recommendations.Trim()
        };

        _store.Visits.Add(visit);
        Save();
        return visit;
    }

    public Patient? FindPatient(string query)
    {
        return _store.Patients.FirstOrDefault(patient =>
            patient.FullName.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<Visit> GetVisits(Guid patientId)
    {
        return _store.Visits
            .Where(visit => visit.PatientId == patientId)
            .OrderByDescending(visit => visit.Date)
            .ToList();
    }

    public IReadOnlyList<Visit> FilterVisits(DateTime? from, DateTime? to, string? specialist)
    {
        IEnumerable<Visit> visits = _store.Visits;

        if (from.HasValue)
        {
            visits = visits.Where(visit => visit.Date.Date >= from.Value.Date);
        }

        if (to.HasValue)
        {
            visits = visits.Where(visit => visit.Date.Date <= to.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(specialist))
        {
            visits = visits.Where(visit =>
                visit.Specialist.Contains(specialist.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return visits.OrderByDescending(visit => visit.Date).ToList();
    }

    public Patient? GetPatient(Guid patientId)
    {
        return _store.Patients.FirstOrDefault(patient => patient.Id == patientId);
    }

    private MedicalRecordStore Load()
    {
        if (!File.Exists(_filePath))
        {
            return new MedicalRecordStore();
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<MedicalRecordStore>(json, _jsonOptions)
            ?? throw new InvalidDataException($"Файл данных пуст или имеет неверный формат: {_filePath}");
    }

    private void Save()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(_filePath, JsonSerializer.Serialize(_store, _jsonOptions));
    }
}
}
