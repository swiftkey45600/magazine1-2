namespace ECommerce.Patterns.Structural
{
    public interface IPaymentGateway
    {
        void ProcessPayment(decimal amount);
    }
}
