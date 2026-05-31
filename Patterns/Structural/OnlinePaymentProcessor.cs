namespace ECommerce.Patterns.Structural
{
    public class OnlinePaymentProcessor : PaymentProcessor
    {
        public OnlinePaymentProcessor(IPaymentGateway gateway) : base(gateway)
        {
        }

        public override void ProcessPayment(decimal amount)
        {
            _gateway.ProcessPayment(amount);
        }
    }
}
