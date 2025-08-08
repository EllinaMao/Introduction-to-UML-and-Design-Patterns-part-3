
namespace Task2_Observer
{
    internal class DeliveryOrder
    {
        public string Order { get; }
        private string _status;
        //нужны были конкретные методы так что я сделала по ним, а так думаю можно было  просто в Status поставить инвок и все
        public event Action<string>? StatusChanged;

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                NotifyObservers();
            }
        }

        public DeliveryOrder(string order , string status = "Processed")
        {
            Order = order ?? throw new ArgumentNullException(nameof(order));
            _status = status;
        }

        public void AddObserver(IDeliveryObserver observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            StatusChanged+= observer.Update;
        }

        public void RemoveObserver(IDeliveryObserver observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            StatusChanged -= observer.Update;
        }

        public void NotifyObservers()
        {
            StatusChanged?.Invoke($"{Order} is now {_status}");
        }
    }
}