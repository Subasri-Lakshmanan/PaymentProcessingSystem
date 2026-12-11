
using PaymentProcessingSystem.Models;

namespace PaymentProcessingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("   E-COMMERCE PAYMENT SYSTEM");
            Console.WriteLine("=================================\n");

            List<PaymentProcessor> payments = new List<PaymentProcessor>
            {
                new CreditCardProcessor(2500),
                new PayPalProcessor(1500),
                new CreditCardProcessor(3000)
            };

            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();

                payment.PrintReceipt();

                Console.WriteLine("---------------------------------");
            }

            Console.WriteLine("\nAll payments processed!");
        }
    }
}
