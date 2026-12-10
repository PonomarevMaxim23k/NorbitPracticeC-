using System;
using System.Collections.Generic;
using System.Text;

namespace _5_1.Models
{
    public sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
}
