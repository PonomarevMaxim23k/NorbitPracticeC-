using BookingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public interface IBookingRepository
    {
        void Save(Booking booking);
    }
}
