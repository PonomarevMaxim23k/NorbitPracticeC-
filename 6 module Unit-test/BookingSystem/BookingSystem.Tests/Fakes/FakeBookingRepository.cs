using BookingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public class FakeBookingRepository: IBookingRepository
    {
        public Booking? SavedBooking { get; private set; }
        public int SaveCallCount { get; private set; }
        public void Save(Booking booking)
        {
            SavedBooking = booking;
            SaveCallCount++;
        }
    }
}
