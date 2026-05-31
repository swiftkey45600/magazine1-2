using System;
using ECommerce.Models;
using ECommerce.Patterns.Structural;
using ECommerce.Patterns.Behavioral;
using ECommerce.Factories;
using ECommerce.Facades;
using ECommerce.Handlers;
using ECommerce.Interpreters;
using ECommerce.Collections;
using ECommerce.Modules;

namespace ECommerce
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== MVP: Минимально жизнеспособный продукт ===");
            TestMVP();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 1: Flyweight - Оптимизация каталога ===");
            TestFlyweight();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 2: Bridge - Платежные системы ===");
            TestBridge();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 3: Facade - Упрощение обработки заказа ===");
            TestFacade();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 4: Chain of Responsibility - Проверка заказа ===");
            TestChainOfResponsibility();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 5: Interpreter - Обработка скидочных кодов ===");
            TestInterpreter();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 6: Iterator - Обход каталога продуктов ===");
            TestIterator();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 7: Mediator - Координация между подсистемами ===");
            TestMediator();
            Console.WriteLine();

            Console.WriteLine("=== Шаг 8: Visitor - Генерация отчёта по заказам ===");
            TestVisitor();
            Console.WriteLine();
        }

        static void TestMVP()
        {
            Product p1 = new(1, "Laptop", 1500m);
            Product p2 = new(2, "Smartphone", 800m);
            Product p3 = new(3, "Headphones", 150m);

            Order order = new();
            order.AddProduct(p1);
            order.AddProduct(p2);
            order.AddProduct(p3);

            Console.WriteLine("MVP Order Total: $" + order.GetTotalAmount());
        }

        static void TestFlyweight()
        {
            var flyweight = ProductFlyweightFactory.GetFlyweight("BrandA", "High Quality", "image.jpg");
            Product p1 = new(1, "Laptop", 1500m, flyweight);
            Product p2 = new(2, "Smartphone", 800m, flyweight);
            Product p3 = new(3, "Headphones", 150m, flyweight);

            Order order = new();
            order.AddProduct(p1);
            order.AddProduct(p2);
            order.AddProduct(p3);

            Console.WriteLine("Order Total (Flyweight): $" + order.GetTotalAmount());
            Console.WriteLine($"Flyweight used: {flyweight.Brand}, {flyweight.Description}");
        }

        static void TestBridge()
        {
            IPaymentGateway gateway = new PayPalGateway();
            PaymentProcessor processor = new OnlinePaymentProcessor(gateway);
            processor.ProcessPayment(2450m);
        }

        static void TestFacade()
        {
            Order order = new() { TotalAmount = 2450m };
            OrderProcessingFacade facade = new();
            facade.ProcessOrder(order);
        }

        static void TestChainOfResponsibility()
        {
            Order order = new() { TotalAmount = 2450m };

            IOrderHandler inventoryHandler = new InventoryCheckHandler();
            IOrderHandler paymentHandler = new PaymentValidationHandler();
            IOrderHandler shippingHandler = new ShippingValidationHandler();

            inventoryHandler.SetNext(paymentHandler);
            paymentHandler.SetNext(shippingHandler);

            inventoryHandler.Handle(order);
        }

        static void TestInterpreter()
        {
            decimal orderAmount = 2450m;
            string discountCode = "DISCOUNT 10% ON ALL";

            DiscountInterpreter interpreter = new();
            decimal discount = interpreter.Interpret(discountCode, orderAmount);
            Console.WriteLine($"Interpreter: Discount applied: ${discount}");
        }

        static void TestIterator()
        {
            ProductCatalog catalog = new();
            catalog.AddProduct(new Product(1, "Laptop", 1500m));
            catalog.AddProduct(new Product(2, "Smartphone", 800m));
            catalog.AddProduct(new Product(3, "Headphones", 150m));

            Console.WriteLine("Iterator: Listing products in catalog:");
            foreach (var product in catalog)
            {
                Console.WriteLine($" - {product.Name} (${product.Price})");
            }
        }

        static void TestMediator()
        {
            IMediator mediator = new OrderMediator();
            InventoryModule inventory = new(mediator);

            inventory.CheckInventory();
        }

        static void TestVisitor()
        {
            List<Order> orders = new()
            {
                new Order { TotalAmount = 1000m },
                new Order { TotalAmount = 1500m },
                new Order { TotalAmount = 800m }
            };

            OrderReportVisitor visitor = new();
            foreach (var order in orders)
            {
                order.Accept(visitor);
            }
            visitor.PrintReport();
        }
    }
}
