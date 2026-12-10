public static class ItemTotalCalculator
{
    public static decimal Calculate(OrderItem item, decimal transformedUnitPrice) => transformedUnitPrice * item.Quantity;
    public static DItemTotalCalculator itemCalculator = ItemTotalCalculator.Calculate;

    //public static decimal Calculate(OrderItem item, decimal transformedUnitPrice)
    //{
    //    var itemTotal = transformedUnitPrice * item.Quantity;
    //    return itemTotal;
    //}
}
public delegate decimal DItemTotalCalculator(OrderItem item, decimal transformedUnitPrice);
