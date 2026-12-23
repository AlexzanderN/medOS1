using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace MedicalRecords
{

internal static class Program
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");
    private static readonly string DataFile = Path.Combine(AppContext.BaseDirectory, "data", "medical-records.json");

    private static int Main()
    {
        try
        {
            Run(new MedicalRegistry(DataFile));
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Ошибка приложения: {exception.Message}");
            return 1;
        }
    }

    private static void Run(MedicalRegistry registry)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Система учёта медицинских записей ===");
            Console.WriteLine("1. Зарегистрировать пациента");
            Console.WriteLine("2. Показать пациентов");
            Console.WriteLine("3. Добавить запись о приёме");
            Console.WriteLine("4. История пациента");
            Console.WriteLine("5. Фильтр записей по датам и специалисту");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    RegisterPatient(registry);
                    break;
                case "2":
                    ShowPatients(registry);
                    break;
                case "3":
                    AddVisit(registry);
                    break;
                case "4":
                    ShowPatientHistory(registry);
                    break;
                case "5":
                    FilterVisits(registry);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void RegisterPatient(MedicalRegistry registry)
    {
        var fullName = ReadRequired("ФИО пациента: ");
        var birthDate = ReadDate("Дата рождения (дд.мм.гггг): ");
        var phone = ReadRequired("Телефон: ");
        var patient = registry.RegisterPatient(fullName, birthDate, phone);
        Console.WriteLine($"Пациент зарегистрирован. Номер карты: {patient.Id}");
    }

    private static void ShowPatients(MedicalRegistry registry)
    {
        if (registry.Patients.Count == 0)
        {
            Console.WriteLine("Пациентов пока нет.");
            return;
        }

        foreach (var patient in registry.Patients.OrderBy(patient => patient.FullName))
        {
            Console.WriteLine(
                $"{patient.FullName} | дата рождения: {FormatDate(patient.BirthDate)} | телефон: {patient.Phone} | карта: {patient.Id}");
        }
    }

    private static void AddVisit(MedicalRegistry registry)
    {
        var patient = FindPatient(registry);
        if (patient is null)
        {
            return;
        }

        var date = ReadDate("Дата и время приёма (дд.мм.гггг или дд.мм.гггг чч:мм): ", allowTime: true);
        var specialist = ReadRequired("Специализация (например, терапевт): ");
        var doctorName = ReadRequired("ФИО врача: ");
        var diagnosis = ReadRequired("Диагноз: ");
        var recommendations = ReadRequired("Рекомендации: ");
        registry.AddVisit(patient.Id, date, specialist, doctorName, diagnosis, recommendations);
        Console.WriteLine("Запись о приёме сохранена.");
    }

    private static void ShowPatientHistory(MedicalRegistry registry)
    {
        var patient = FindPatient(registry);
        if (patient is null)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"История обращений: {patient.FullName}");
        Console.WriteLine($"Дата рождения: {FormatDate(patient.BirthDate)} | Телефон: {patient.Phone}");
        PrintVisits(registry, registry.GetVisits(patient.Id));
    }

    private static void FilterVisits(MedicalRegistry registry)
    {
        Console.WriteLine("Оставьте поле пустым, чтобы не ограничивать фильтр.");
        var from = ReadOptionalDate("С даты (дд.мм.гггг): ");
        var to = ReadOptionalDate("По дату (дд.мм.гггг): ");
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
        {
            Console.WriteLine("Начальная дата не может быть позже конечной.");
            return;
        }

        Console.Write("Специалист: ");
        var specialist = Console.ReadLine();
        PrintVisits(registry, registry.FilterVisits(from, to, specialist));
    }

    private static Patient? FindPatient(MedicalRegistry registry)
    {
        if (registry.Patients.Count == 0)
        {
            Console.WriteLine("Сначала зарегистрируйте пациента.");
            return null;
        }

        var query = ReadRequired("Введите часть ФИО пациента: ");
        var patient = registry.FindPatient(query);
        if (patient is null)
        {
            Console.WriteLine("Пациент не найден.");
        }

        return patient;
    }

    private static void PrintVisits(MedicalRegistry registry, IReadOnlyList<Visit> visits)
    {
        if (visits.Count == 0)
        {
            Console.WriteLine("Записи не найдены.");
            return;
        }

        foreach (var visit in visits)
        {
            var patient = registry.GetPatient(visit.PatientId);
            Console.WriteLine();
            Console.WriteLine($"{FormatDate(visit.Date, includeTime: true)} | {patient?.FullName ?? "Пациент не найден"}");
            Console.WriteLine($"Специалист: {visit.Specialist} | Врач: {visit.DoctorName}");
            Console.WriteLine($"Диагноз: {visit.Diagnosis}");
            Console.WriteLine($"Рекомендации: {visit.Recommendations}");
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Поле обязательно для заполнения.");
        }
    }

    private static DateTime ReadDate(string prompt, bool allowTime = false)
    {
        var formats = allowTime
            ? new[] { "dd.MM.yyyy", "dd.MM.yyyy HH:mm" }
            : new[] { "dd.MM.yyyy" };

        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParseExact(
                Console.ReadLine()?.Trim(),
                formats,
                RussianCulture,
                DateTimeStyles.None,
                out var date))
            {
                if (!allowTime && date.Date > DateTime.Today)
                {
                    Console.WriteLine("Дата рождения не может быть в будущем.");
                    continue;
                }

                return date;
            }

            Console.WriteLine("Введите дату в указанном формате.");
        }
    }

    private static DateTime? ReadOptionalDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }

            if (DateTime.TryParseExact(input, "dd.MM.yyyy", RussianCulture, DateTimeStyles.None, out var date))
            {
                return date.Date;
            }

            Console.WriteLine("Введите дату в формате дд.мм.гггг или оставьте поле пустым.");
        }
    }

    private static string FormatDate(DateTime date, bool includeTime = false)
    {
        return date.ToString(includeTime ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy", RussianCulture);
    }
}
}
