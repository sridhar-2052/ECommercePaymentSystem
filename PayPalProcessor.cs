using System;
namespace ECommercePaymentSystem;
public class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }
    public override void ProcessPayment()
    {
        Console.WriteLine("Processing PayPal Payment...");
        Console.WriteLine("PayPal login verification successful.");
    }
}
