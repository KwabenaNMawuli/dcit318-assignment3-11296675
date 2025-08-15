using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// ============ Marker Interface ============
public interface IInventoryEntity
{
    int Id { get; }
}

// ============ Immutable Record ============
public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

// ============ Generic Inventory Logger ============
public class InventoryLogger<T> where T : IInventoryEntity
{
    private readonly List<T> _log = new();
    private readonly string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public void Add(T item) => _log.Add(item);

    public List<T> GetAll() => new(_log);

    public void SaveToFile()
    {
        try
        {
            var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
            using var sw = new StreamWriter(_filePath);
            sw.Write(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Save Error] {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine("[Load] File not found. Starting with empty log.");
                _log.Clear();
                return;
            }

            using var sr = new StreamReader(_filePath);
            var json = sr.ReadToEnd();

            var loaded = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            _log.Clear();
            _log.AddRange(loaded);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Load Error] {ex.Message}");
        }
    }
}

// ============ Integration Layer ============
public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Stapler", 15, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Notebook", 120, DateTime.Now));
        _logger.Add(new InventoryItem(3, "Markers", 45, DateTime.Now));
        _logger.Add(new InventoryItem(4, "Desk Chair", 5, DateTime.Now));
    }

    public void SaveData() => _logger.SaveToFile();

    public void LoadData() => _logger.LoadFromFile();

    public void PrintAllItems()
    {
        foreach (var item in _logger.GetAll())
            Console.WriteLine($"#{item.Id} {item.Name} | Qty: {item.Quantity} | Added: {item.DateAdded:yyyy-MM-dd HH:mm}");
    }

    // helper to simulate "new session" by reinitializing the logger
    public void ResetSession(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }
}

// ============ Program ============
public class Program
{
    public static void Main()
    {
        string path = "inventory.json";

        // Session 1: seed and save
        var app = new InventoryApp(path);
        app.SeedSampleData();
        app.SaveData();
        Console.WriteLine($"Saved to: {Path.GetFullPath(path)}");

        // "Clear memory and simulate a new session"
        app.ResetSession(path);

        // Session 2: load and print
        app.LoadData();
        Console.WriteLine("\n== Loaded Items ==");
        app.PrintAllItems();
    }
}
