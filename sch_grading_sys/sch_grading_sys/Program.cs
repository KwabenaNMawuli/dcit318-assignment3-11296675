using System;
using System.Collections.Generic;
using System.IO;

// ============ Model ============
public class Student
{
    public int Id { get; }
    public string FullName { get; }
    public int Score { get; }

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        Score = score;
    }

    public string GetGrade()
    {
        return Score switch
        {
            >= 80 and <= 100 => "A",
            >= 70 and <= 79 => "B",
            >= 60 and <= 69 => "C",
            >= 50 and <= 59 => "D",
            < 50 => "F",
            _ => "F"
        };
    }
}

// ============ Custom Exceptions ============
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}

// ============ Processor ============
public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();

        using var sr = new StreamReader(inputFilePath);
        string? line;
        int lineNumber = 0;

        while ((line = sr.ReadLine()) != null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length != 3)
                throw new MissingFieldException($"Line {lineNumber}: expected 3 fields but found {parts.Length}.");

            // Fields: Id, FullName, Score
            if (!int.TryParse(parts[0], out int id))
                throw new Exception($"Line {lineNumber}: invalid ID (expected integer).");

            var fullName = parts[1];
            if (string.IsNullOrWhiteSpace(fullName))
                throw new MissingFieldException($"Line {lineNumber}: FullName is missing.");

            if (!int.TryParse(parts[2], out int score))
                throw new InvalidScoreFormatException($"Line {lineNumber}: score must be an integer.");

            students.Add(new Student(id, fullName, score));
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using var sw = new StreamWriter(outputFilePath);
        foreach (var s in students)
        {
            sw.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
        }
    }
}

// ============ Program ============
public class Program
{
    public static void Main()
    {
        // Example file names (relative to the project/bin folder)
        string input = "students_input.txt";
        string output = "students_report.txt";

        var processor = new StudentResultProcessor();

        try
        {
            
            
            File.WriteAllLines(input, new[]
            {
                "101, Alice Smith, 84",
                "102, Bob Johnson, 73",
                "103, Carol White, 58",
                "104, David King, 47"
            });
            

            var students = processor.ReadStudentsFromFile(input);
            processor.WriteReportToFile(students, output);

            Console.WriteLine($"Report written to: {Path.GetFullPath(output)}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"[File Not Found] {ex.Message}");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"[Invalid Score] {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"[Missing Field] {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Unexpected] {ex.Message}");
        }
    }
}
