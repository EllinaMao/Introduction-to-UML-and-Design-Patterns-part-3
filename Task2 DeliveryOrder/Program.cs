namespace Task2_Observer
{/*Задание 2
Создайте систему, которая уведомляет подписчиков об изменении статуса доставки заказа.

Классы:

DeliveryOrder — объект, за которым наблюдают.
Методы: AddObserver(IDeliveryObserver observer), RemoveObserver(IDeliveryObserver observer), NotifyObservers().
Свойство: Status (например, "Processed", "Shipped", "Delivered"). При изменении вызывается NotifyObservers().
IDeliveryObserver — интерфейс для наблюдателей.
Метод: Update(string status).
Customer — конкретный наблюдатель, реализующий IDeliveryObserver.
Пример использования:

DeliveryOrder order = new DeliveryOrder("Order №4578");

Customer customer1 = new Customer("John");
Customer customer2 = new Customer("Emma");

order.AddObserver(customer1);
order.AddObserver(customer2);

order.Status = "Shipped";
// John notified: Order №4578 is now Shipped
// Emma notified: Order №4578 is now Shipped*/
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryOrder order = new DeliveryOrder("Order №4578");

            Customer customer1 = new Customer("John");
            Customer customer2 = new Customer("Emma");

            order.AddObserver(customer1);
            order.AddObserver(customer2);

            order.Status = "Shipped";
            // John notified: Order №4578 is now Shipped
            // Emma notified: Order №4578 is now Shipped
        }
    }
}
