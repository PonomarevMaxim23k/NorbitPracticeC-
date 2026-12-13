using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Interfaces
{
    public class FakeEventRepository: IEventRepository
    {
        public bool EventExists { get; set; }
        public int AvailableSeats { get; set; }
        public int ReserveSeatsCallCount { get; private set; }
        public int ReleaseSeatsCallCount { get; private set; }
        public int? LastReservedEventId { get; private set; }
        public int? LastReleasedEventId { get; private set; }

        public bool Exists(int eventId) => EventExists;

        public int GetAvailableSeats(int eventId) => AvailableSeats;

        public void ReserveSeats(int eventId, int seatsCount)
        {
            ReserveSeatsCallCount++;
            LastReservedEventId = eventId;
        }

        public void ReleaseSeats(int eventId, int seatsCount)
        {
            ReleaseSeatsCallCount++;
            LastReleasedEventId = eventId;
        }
    }
}
