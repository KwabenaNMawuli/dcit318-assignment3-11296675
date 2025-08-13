using System;
using System.Collections.Generic;

namespace FinanceApp;

// ---------- a) Record ----------
public record Transaction(
    int Id,
    DateTime Date,
    decimal Amount,
    string Category
);

// ---------- b) Interface ----------
public interface ITransactionProcessor
{
    void Process(Transaction transaction);
}

// ---------- c) Concrete processors ----------
public class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Bank Transfer] Processed {transaction.Amount:C} for {transaction.Category}");
    }
}

public class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Mobile Money] Sent {transaction.Amount:C} for {transaction.Category}");
    }
}

public class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Crypto Wallet] Transferred {transaction.Amount:C} for {transaction.Category}");
    }
}

// ---------- d) Base Account ----------
public class Account
{
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }

    public Account(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber ?? throw new ArgumentNullException(nameof(accountNumber));
        Balance = initialBalance;
    }

    // deducts the amount from the balance
    public virtual void ApplyTransaction(Transaction transaction)
    {
        if (transaction is null) throw new ArgumentNullException(nameof(transaction));
        Balance -= transaction.Amount;
        Console.WriteLine($"[Account] New balance: {Balance:C}");
    }
}

// ---------- e) Sealed SavingsAccount ----------
public sealed class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance)
        : base(accountNumber, initialBalance) { }

    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds");
            return;
        }

        Balance -= transaction.Amount;
        Console.WriteLine($"[SavingsAccount] Deducted {transaction.Amount:C}. Updated balance: {Balance:C}");
    }
}

// ---------- f) Integrate in FinanceApp ----------
public class FinanceApp
{
    private readonly List<Transaction> _transactions = new();

    public void Run()
    {
        // i. SavingsAccount
        var account = new SavingsAccount("SA-1001", 1000m);

        // ii. Three transactions
        var t1 = new Transaction(1, DateTime.Today, 50.00m, "Groceries");
        var t2 = new Transaction(2, DateTime.Today, 120.00m, "Utilities");
        var t3 = new Transaction(3, DateTime.Today, 200.00m, "Entertainment");

        // iii. Process with different processors
        ITransactionProcessor mobile = new MobileMoneyProcessor();
        ITransactionProcessor bank = new BankTransferProcessor();
        ITransactionProcessor crypto = new CryptoWalletProcessor();

        mobile.Process(t1);  // -> Transaction 1
        bank.Process(t2);    // -> Transaction 2
        crypto.Process(t3);  // -> Transaction 3

        // iv. Apply to SavingsAccount
        account.ApplyTransaction(t1);
        account.ApplyTransaction(t2);
        account.ApplyTransaction(t3);

        // v. Store them
        _transactions.AddRange(new[] { t1, t2, t3 });
    }
}

// ---------- Main entry ----------
public class Program
{
    public static void Main()
    {
        var app = new FinanceApp();
        app.Run();
    }
}
