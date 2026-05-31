using System;
using ECommerce.Models;
using ECommerce.Services;

namespace ECommerce.Facades
{
    public class OrderProcessingFacade
    {
        private readonly InventorySystem _inventory;
        private readonly PaymentSystem _payment;
        private readonly DeliverySystem _delivery;
        private readonly NotificationSystem _notification;

        public OrderProcessingFacade()
        {
            _inventory = new InventorySystem();
            _payment = new PaymentSystem();
            _delivery = new DeliverySystem();
            _notification = new NotificationSystem();
        }

        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Facade: Starting order processing...");
            _inventory.CheckInventory();
            _payment.ProcessPayment(order.TotalAmount);
            _delivery.ScheduleDelivery();
            _notification.SendNotification();
            Console.WriteLine("Facade: Order processed successfully.");
        }
    }
}
