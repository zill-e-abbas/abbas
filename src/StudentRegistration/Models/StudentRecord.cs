using System;

namespace StudentRegistration.Models;

public sealed class StudentRecord
{
    public string RegistrationId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public DateTime AdmissionDate { get; set; }
    public string Subjects { get; set; } = string.Empty;
    public bool AcceptedTerms { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
