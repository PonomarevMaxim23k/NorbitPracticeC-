public sealed class OrderProcessor
{
    private int counter = 0;
    public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

    public decimal Process(
    int orderId,
    IEnumerable<OrderItem> items,
    Predicate<OrderItem> shouldProcess,
    Func<decimal, decimal> transformPrice,
    DItemTotalCalculator calculateItemTotal,
    Action<string>? log = null)
    {

        decimal totalPrice = 0;
        foreach (OrderItem item in items)
        {
            if (!shouldProcess(item))
            {
                log?.Invoke($"Элемент '{item.Name}' был пропущен.");
                continue;
            }
            decimal transformedUnitPrice = transformPrice(item.Price);
            decimal itemTotalPrice = calculateItemTotal(item, transformedUnitPrice);
            log?.Invoke($"Элемент '{item.Name}' обработан. Цена: {item.Price:C2}, Количество: {item.Quantity}, Итого: {itemTotalPrice:C2}");
            totalPrice += itemTotalPrice;

        }
        counter++;
        OnOrderProcessed(new OrderProcessedEventArgs(counter, totalPrice, 0, DateTimeOffset.UtcNow));
        return totalPrice;
    }
    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        OrderProcessed?.Invoke(this, e);
    }
    public bool ShouldProcess(OrderItem item, decimal priceThreshold)
    {
        return (item.Price > priceThreshold && item.Quantity > 0 && item.Name != null && item.Name != string.Empty);
    }
    public Predicate<OrderItem> ShouldProcessPredicate(decimal priceThreshold)
    {
        return item => ShouldProcess(item, priceThreshold);
    }
    // Реализуйте остальные члены самостоятельно.
}