using System;
using System.Collections.Generic;
using System.Text;

namespace _5_1.Models
{
    public sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);
}
