using System;
namespace ECommercePaymentSystem;
public class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }
    public override void ProcessPayment()
    {
        Console.WriteLine("Processing Credit Card Payment...");
        Console.WriteLine("Card authorization successful.");
    }
}
