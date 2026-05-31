namespace ECommerce.Patterns.Behavioral
{
    public interface IMediator
    {
        void Notify(object sender, string message);
    }
}
