
namespace PaymentProcessingSystem.Models
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        // Abstract method: derived classes must implement this
        public abstract void ProcessPayment();

        // Concrete method: common implementation
        public void PrintReceipt()
        {
            Console.WriteLine($"Receipt: Payment of ₹{Amount} processed.");
        }
    }
}
