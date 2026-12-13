using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public class FakeBookingIdGenerator: IBookingIdGenerator
    {
        public Guid fixedId {  get; set; } = Guid.NewGuid();
        public Guid Create() => fixedId;
    }
}
