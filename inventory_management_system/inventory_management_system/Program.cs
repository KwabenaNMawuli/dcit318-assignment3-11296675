using System;
using System.Collections.Generic;

// ============ Inventory Contracts ============
public interface IInventoryItem
{
    int Id { get; }
    string Name { get; }
    int Quantity { get; set; }
}

// ============ Product Types ============
public class ElectronicItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public string Brand { get; }
    public int WarrantyMonths { get; }

    public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Quantity = quantity;
        Brand = brand ?? throw new ArgumentNullException(nameof(brand));
        WarrantyMonths = warrantyMonths;
    }

    public override string ToString() =>
        $"[Electronic] #{Id} {Name} | Brand: {Brand} | Warranty: {WarrantyMonths}m | Qty: {Quantity}";
}

public class GroceryItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; }

    public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Quantity = quantity;
        ExpiryDate = expiryDate;
    }

    public override string ToString() =>
        $"[Grocery] #{Id} {Name} | Exp: {ExpiryDate:yyyy-MM-dd} | Qty: {Quantity}";
}

// ============ Custom Exceptions ============
public class DuplicateItemException : Exception
{
    public DuplicateItemException(string message) : base(message) { }
}

public class ItemNotFoundException : Exception
{
    public ItemNotFoundException(string message) : base(message) { }
}

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message) : base(message) { }
}

// ============ Generic Inventory Repository ============
public class InventoryRepository<T> where T : IInventoryItem
{
    private readonly Dictionary<int, T> _items = new();

    public void AddItem(T item)
    {
        if (_items.ContainsKey(item.Id))
            throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
        _items[item.Id] = item;
    }

    public T GetItemById(int id)
    {
        if (!_items.TryGetValue(id, out var item))
            throw new ItemNotFoundException($"Item with ID {id} not found.");
        return item;
    }

    public void RemoveItem(int id)
    {
        if (!_items.Remove(id))
            throw new ItemNotFoundException($"Item with ID {id} not found.");
    }

    public List<T> GetAllItems() => new(_items.Values);

    public void UpdateQuantity(int id, int newQuantity)
    {
        if (newQuantity < 0)
            throw new InvalidQuantityException("Quantity cannot be negative.");
        var item = GetItemById(id);
        item.Quantity = newQuantity;
    }
}

// ============ Warehouse Manager ============
public class WareHouseManager
{
    private readonly InventoryRepository<ElectronicItem> _electronics = new();
    private readonly InventoryRepository<GroceryItem> _groceries = new();

    public void SeedData()
    {
        // Electronics
        _electronics.AddItem(new ElectronicItem(1, "Smartphone", 25, "TechCo", 24));
        _electronics.AddItem(new ElectronicItem(2, "Laptop", 10, "ByteWorks", 12));
        _electronics.AddItem(new ElectronicItem(3, "Headphones", 40, "SoundMax", 18));

        // Groceries
        _groceries.AddItem(new GroceryItem(101, "Milk", 100, DateTime.Today.AddDays(7)));
        _groceries.AddItem(new GroceryItem(102, "Bread", 60, DateTime.Today.AddDays(3)));
        _groceries.AddItem(new GroceryItem(103, "Eggs", 200, DateTime.Today.AddDays(14)));
    }

    public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
    {
        foreach (var item in repo.GetAllItems())
            Console.WriteLine(item);
    }

    public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
    {
        try
        {
            if (quantity < 0) throw new InvalidQuantityException("Increase amount cannot be negative.");
            var item = repo.GetItemById(id);
            repo.UpdateQuantity(id, item.Quantity + quantity);
            Console.WriteLine($"Stock increased: ID {id} -> {item.Quantity}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[IncreaseStock] {ex.Message}");
        }
    }

    public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
    {
        try
        {
            repo.RemoveItem(id);
            Console.WriteLine($"Removed item with ID {id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RemoveItem] {ex.Message}");
        }
    }

    // Demo actions required by the spec
    public void DemoExceptionScenarios()
    {
        try
        {
            // Add duplicate item
            _groceries.AddItem(new GroceryItem(101, "Milk (Duplicate)", 50, DateTime.Today.AddDays(5)));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Duplicate Add] {ex.Message}");
        }

        try
        {
            // Remove non-existent item
            _electronics.RemoveItem(999);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Remove Non-Existent] {ex.Message}");
        }

        try
        {
            // Update with invalid quantity
            _electronics.UpdateQuantity(1, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Invalid Quantity] {ex.Message}");
        }
    }

    public InventoryRepository<ElectronicItem> Electronics => _electronics;
    public InventoryRepository<GroceryItem> Groceries => _groceries;
}

// ============ Program ============
public class Program
{
    public static void Main()
    {
        var manager = new WareHouseManager();
        manager.SeedData();

        Console.WriteLine("== Grocery Items ==");
        manager.PrintAllItems(manager.Groceries);

        Console.WriteLine("\n== Electronic Items ==");
        manager.PrintAllItems(manager.Electronics);

        Console.WriteLine("\n== Modify Stock & Exceptions ==");
        manager.IncreaseStock(manager.Groceries, 101, 20); 
        manager.RemoveItemById(manager.Groceries, 103);   
        manager.DemoExceptionScenarios();                  
    }
}
