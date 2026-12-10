namespace _4_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var processor = new OrderProcessor();
            var journal = new List<string>();
            Action<string> log = message => journal.Add(message);

            EventHandler<OrderProcessedEventArgs> orderProcessed = (sender, e) => Console.WriteLine($"Отчёт готов. Всего: {e.Total:C2}");
            processor.OrderProcessed += orderProcessed;

            var items = new List<OrderItem>
                {
                new("Клавиатура", 2000m, 1),
                new("Мышь", 1200m, 2),
                new("Монитор", 15000m, 1),
                new("Кабель USB", 100.25m, 4),
                new("Подарочная упаковка", 300m, 3),
                };
            
            double sale = 20; // скидка 20%
            Func<double, double> saleCoef = sale => 1 - (sale * 0.01);


            
            
            
            processor.Process(
                orderId: 1,
                items: items,
                shouldProcess: processor.ShouldProcessPredicate(150),
                transformPrice: price => price * (decimal)saleCoef(sale),
                calculateItemTotal: ItemTotalCalculator.itemCalculator,
                log: message => Console.WriteLine(message)
            );

        }

        
    }
}
