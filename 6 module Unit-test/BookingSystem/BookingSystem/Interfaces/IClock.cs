using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public interface IClock
    {
        DateTimeOffset UtcNow { get; }
    }
}
