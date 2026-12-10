using System;
using System.Collections.Generic;
using System.Text;

namespace _5_1.Models
{
    public sealed record Supplier(
    int Id,
    string Name,
    decimal Rating);
}
