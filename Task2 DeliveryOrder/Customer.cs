namespace Task2_Observer
{
    internal class Customer: IDeliveryObserver
    {
        public string Name { get; private set; }
        public Customer(string name)
        {
            Name = name;
        }

        public void Update(string status)
        {
            Console.WriteLine($"Customer {Name} notified: {status}");
        }
    }
}