using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public interface IPaymentService
    {
        bool Charge(string customerEmail, decimal amount);
    }
}
