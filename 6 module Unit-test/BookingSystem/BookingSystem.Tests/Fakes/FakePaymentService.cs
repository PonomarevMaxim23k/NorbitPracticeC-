using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public class FakePaymentService: IPaymentService
    {
        public bool ShouldReturnSuccess { get; set; } = true;
        public Exception? ExceptionToThrow {  get; set; }

        public int ChargeCallCount { get; private set; }
        public decimal LastChangedAmount { get; private set; }
        public string? LastChargedEmail { get; private set; }




        public bool Charge(string customerEmail, decimal amount)
        {
            ChargeCallCount++;
            LastChargedEmail = customerEmail;
            LastChangedAmount = amount;
            if (ExceptionToThrow != null) 
            {
                throw ExceptionToThrow;
            }
            return ShouldReturnSuccess;
        }

    }

}
