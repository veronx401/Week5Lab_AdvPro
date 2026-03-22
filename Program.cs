using System;
using System.Collections.Generic;

//task 1
public interface IPaymentMethod
{
    void Pay(decimal amount);
}

public class CreditCardPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} with Credit Card");
    }
}

public class PaypalPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} with PayPal");
    }
}


//task 2
public class ReceiptSender
{
    public void SendReceipt(string recipient, decimal amount)
    {
        Console.WriteLine($"Receipt for {amount} sent to {recipient}");
    }
}

//task 3
public class ReceiptSender<T>
{
    public void SendReceipt(T recipient, decimal amount)
    {
        Console.WriteLine($"Receipt for {amount} sent to {recipient}");
    }
}


//task 4
public class SortedCollection<T> where T : IComparable<T>
{
    private List<T> items = new List<T>();

    public void AddItem(T item)
    {
        items.Add(item);
        items.Sort();
    }

    public void PrintAll()
    {
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}

public class Transaction : IComparable<Transaction>
{
    public decimal Amount { get; set; }

    public int CompareTo(Transaction other)
    {
        return Amount.CompareTo(other.Amount);
    }

    public override string ToString()
    {
        return $"Transaction Amount: {Amount}";
    }
}


//execute
public class Program
{
    public static void Main(string[] args)
    {
        //task 1
        IPaymentMethod method = new CreditCardPayment();
        method.Pay(100);

        //task 2
        var receiptSender = new ReceiptSender();
        receiptSender.SendReceipt("customer@example.com", 200);

        //task 3
        ReceiptSender<string> emailSender = new();
        emailSender.SendReceipt("customer@gmail.com", 150);

        ReceiptSender<int> idSender = new();
        idSender.SendReceipt(23, 250);

        //task 4
        //collection
        var intCollection = new SortedCollection<int>();
        intCollection.AddItem(5);
        intCollection.AddItem(2);
        intCollection.AddItem(8);
        intCollection.PrintAll();

        //transaction
        var transactionCollection = new SortedCollection<Transaction>();
        transactionCollection.AddItem(new Transaction { Amount = 300 });
        transactionCollection.AddItem(new Transaction { Amount = 100 });
        transactionCollection.AddItem(new Transaction { Amount = 200 });
        transactionCollection.PrintAll();
    }
}