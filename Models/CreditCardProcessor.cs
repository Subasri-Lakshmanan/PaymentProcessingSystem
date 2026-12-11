
namespace PaymentProcessingSystem.Models
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment:");
            Console.WriteLine("Validating card details...");
            Console.WriteLine("Authorizing card payment...");
            Console.WriteLine("Credit Card payment successful!");
        }
    }
}
