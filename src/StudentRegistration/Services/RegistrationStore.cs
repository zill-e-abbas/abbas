using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using StudentRegistration.Models;

namespace StudentRegistration.Services;

public sealed class RegistrationStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _filePath;

    public RegistrationStore()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudentRegistration");
        _filePath = Path.Combine(folder, "registrations.json");
    }

    public string StorageFilePath => _filePath;

    public IReadOnlyList<StudentRecord> Load()
    {
        if (!File.Exists(_filePath))
        {
            return Array.Empty<StudentRecord>();
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<StudentRecord>>(json) ?? new List<StudentRecord>();
    }

    public void Add(StudentRecord registration)
    {
        var records = Load().ToList();
        records.Add(registration);
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(records, JsonOptions));
    }

    public void ExportCsv(string filePath, IReadOnlyList<StudentRecord> records)
    {
        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(false));
        writer.WriteLine(string.Join(",", new[]
        {
            "RegistrationId", "FullName", "FatherName", "Email", "Phone", "DateOfBirth", "Gender",
            "Grade", "Section", "Address", "City", "AdmissionDate", "Subjects", "AcceptedTerms", "CreatedAt"
        }.Select(Escape)));

        foreach (var record in records)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                record.RegistrationId,
                record.FullName,
                record.FatherName,
                record.Email,
                record.Phone,
                record.DateOfBirth.ToString("yyyy-MM-dd"),
                record.Gender,
                record.Grade,
                record.Section,
                record.Address,
                record.City,
                record.AdmissionDate.ToString("yyyy-MM-dd"),
                record.Subjects,
                record.AcceptedTerms.ToString(),
                record.CreatedAt.ToString("o")
            }.Select(Escape)));
        }
    }

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
