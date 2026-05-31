namespace ECommerce.Patterns.Structural
{
    public abstract class PaymentProcessor
    {
        protected readonly IPaymentGateway _gateway;

        protected PaymentProcessor(IPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public abstract void ProcessPayment(decimal amount);
    }
}
