using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public class FakeClock: IClock
    {

        public DateTimeOffset FixedTime { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UtcNow => FixedTime;
    }
}
