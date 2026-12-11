
namespace PaymentProcessingSystem.Models
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment:");
            Console.WriteLine("Checking PayPal login...");
            Console.WriteLine("Verifying PayPal account...");
            Console.WriteLine("PayPal payment successful!");
        }
    }
}
