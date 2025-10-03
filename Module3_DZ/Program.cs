using System;
using System.Collections.Generic;

namespace DesignPrinciples
{
    // === SRP ===
    public class Order
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
    public class PriceCalculator
    {
        public double CalculateTotalPrice(Order order)
        {
            return order.Quantity * order.Price * 0.9;
        }
    }
    public class PaymentProcessor
    {
        public void ProcessPayment(string paymentDetails)
        {
            Console.WriteLine("Payment processed using: " + paymentDetails);
        }
    }
    public class EmailService
    {
        public void SendConfirmationEmail(string email)
        {
            Console.WriteLine("Confirmation email sent to: " + email);
        }
    }

    // === OCP ===
    public abstract class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public abstract double CalculateSalary();
    }
    public class PermanentEmployee : Employee
    {
        public override double CalculateSalary() => BaseSalary * 1.2;
    }
    public class ContractEmployee : Employee
    {
        public override double CalculateSalary() => BaseSalary * 1.1;
    }
    public class InternEmployee : Employee
    {
        public override double CalculateSalary() => BaseSalary * 0.8;
    }

    // === ISP ===
    public interface IPrinter
    {
        void Print(string content);
    }
    public interface IScanner
    {
        void Scan(string content);
    }
    public interface IFax
    {
        void Fax(string content);
    }
    public class AllInOnePrinter : IPrinter, IScanner, IFax
    {
        public void Print(string content) => Console.WriteLine("Printing: " + content);
        public void Scan(string content) => Console.WriteLine("Scanning: " + content);
        public void Fax(string content) => Console.WriteLine("Faxing: " + content);
    }
    public class BasicPrinter : IPrinter
    {
        public void Print(string content) => Console.WriteLine("Printing: " + content);
    }
    public class PrinterWithScanner : IPrinter, IScanner
    {
        public void Print(string content) => Console.WriteLine("Printing: " + content);
        public void Scan(string content) => Console.WriteLine("Scanning: " + content);
    }

    // === DIP ===
    public interface INotificationSender
    {
        void Send(string message);
    }
    public class EmailSender : INotificationSender
    {
        public void Send(string message) => Console.WriteLine("Email sent: " + message);
    }
    public class SmsSender : INotificationSender
    {
        public void Send(string message) => Console.WriteLine("SMS sent: " + message);
    }
    public class NotificationService
    {
        private readonly IEnumerable<INotificationSender> _senders;
        public NotificationService(IEnumerable<INotificationSender> senders)
        {
            _senders = senders;
        }
        public void SendNotification(string message)
        {
            foreach (var sender in _senders)
            {
                sender.Send(message);
            }
        }
    }

    // === Тест ===
    class Program
    {
        static void Main()
        {
            // SRP
            var order = new Order { ProductName = "Laptop", Quantity = 2, Price = 500 };
            var calculator = new PriceCalculator();
            var total = calculator.CalculateTotalPrice(order);
            Console.WriteLine($"Total price: {total}");
            var payment = new PaymentProcessor();
            payment.ProcessPayment("Credit Card");
            var email = new EmailService();
            email.SendConfirmationEmail("user@mail.com");

            // OCP
            var employees = new List<Employee>
            {
                new PermanentEmployee { Name = "Alice", BaseSalary = 1000 },
                new ContractEmployee { Name = "Bob", BaseSalary = 1000 },
                new InternEmployee { Name = "Charlie", BaseSalary = 1000 }
            };
            foreach (var emp in employees)
                Console.WriteLine($"{emp.Name} salary: {emp.CalculateSalary()}");

            // ISP
            IPrinter printer = new BasicPrinter();
            printer.Print("Hello world");

            var aio = new AllInOnePrinter();
            aio.Print("Doc");
            aio.Scan("Doc");
            aio.Fax("Doc");

            // DIP
            var senders = new List<INotificationSender> { new EmailSender(), new SmsSender() };
            var notificationService = new NotificationService(senders);
            notificationService.SendNotification("System update completed.");
        }
    }
}