
using System;
using System.Collections.Generic;

namespace ECommercePaymentSystem;

internal class Program
{
    static void Main(string[] args)
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>
        {
            new CreditCardProcessor(1500),
            new PayPalProcessor(2500)
        };

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();

            Console.WriteLine("-------------------------");
        }

        Console.ReadLine();
    }
}

