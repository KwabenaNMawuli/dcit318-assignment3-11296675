using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystem;

// ==================== Generic Repository ====================
public class Repository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public List<T> GetAll()
    {
        return _items;
    }

    public T? GetById(Func<T, bool> predicate)
    {
        return _items.FirstOrDefault(predicate);
    }

    public bool Remove(Func<T, bool> predicate)
    {
        var item = _items.FirstOrDefault(predicate);
        if (item != null)
        {
            _items.Remove(item);
            return true;
        }
        return false;
    }
}

// ==================== Models ====================
public class Patient
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Gender { get; }

    public Patient(int id, string name, int age, string gender)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Age = age;
        Gender = gender ?? throw new ArgumentNullException(nameof(gender));
    }

    public override string ToString()
    {
        return $"Patient {Id}: {Name}, Age: {Age}, Gender: {Gender}";
    }
}

public class Prescription
{
    public int Id { get; }
    public int PatientId { get; }
    public string MedicationName { get; }
    public DateTime DateIssued { get; }

    public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)s
    {
        Id = id;
        PatientId = patientId;
        MedicationName = medicationName ?? throw new ArgumentNullException(nameof(medicationName));
        DateIssued = dateIssued;
    }

    public override string ToString()
    {
        return $"Prescription {Id}: {MedicationName} (Patient {PatientId}) on {DateIssued:yyyy-MM-dd}";
    }
}

// ==================== Application ====================
public class HealthSystemApp
{
    private readonly Repository<Patient> _patientRepo = new();
    private readonly Repository<Prescription> _prescriptionRepo = new();
    private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

    // Seed initial data
    public void SeedData()
    {
        // Patients
        _patientRepo.Add(new Patient(1, "Alice Johnson", 30, "Female"));
        _patientRepo.Add(new Patient(2, "Bob Smith", 45, "Male"));
        _patientRepo.Add(new Patient(3, "Carol White", 55, "Female"));

        // Prescriptions
        _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Today.AddDays(-10)));
        _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Today.AddDays(-5)));
        _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Today.AddDays(-7)));
        _prescriptionRepo.Add(new Prescription(4, 3, "Metformin", DateTime.Today.AddDays(-3)));
        _prescriptionRepo.Add(new Prescription(5, 2, "Aspirin", DateTime.Today));
    }

    // Build prescription dictionary
    public void BuildPrescriptionMap()
    {
        _prescriptionMap.Clear();

        foreach (var prescription in _prescriptionRepo.GetAll())
        {
            if (!_prescriptionMap.ContainsKey(prescription.PatientId))
            {
                _prescriptionMap[prescription.PatientId] = new List<Prescription>();
            }
            _prescriptionMap[prescription.PatientId].Add(prescription);
        }
    }

    // Print all patients
    public void PrintAllPatients()
    {
        Console.WriteLine("=== Patients ===");
        foreach (var patient in _patientRepo.GetAll())
        {
            Console.WriteLine(patient);
        }
    }

    // Get prescriptions by patient ID
    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
        return _prescriptionMap.ContainsKey(patientId)
            ? _prescriptionMap[patientId]
            : new List<Prescription>();
    }

    // Print prescriptions for a specific patient
    public void PrintPrescriptionsForPatient(int patientId)
    {
        var prescriptions = GetPrescriptionsByPatientId(patientId);

        if (prescriptions.Count == 0)
        {
            Console.WriteLine($"No prescriptions found for Patient ID {patientId}");
            return;
        }

        Console.WriteLine($"=== Prescriptions for Patient {patientId} ===");
        foreach (var p in prescriptions)
        {
            Console.WriteLine(p);
        }
    }
}

// ==================== Main Program ====================
public class Program
{
    public static void Main()
    {
        var app = new HealthSystemApp();

        app.SeedData();
        app.BuildPrescriptionMap();
        app.PrintAllPatients();

        Console.WriteLine();
        app.PrintPrescriptionsForPatient(2); // Example: Show prescriptions for patient ID 2
    }
}
