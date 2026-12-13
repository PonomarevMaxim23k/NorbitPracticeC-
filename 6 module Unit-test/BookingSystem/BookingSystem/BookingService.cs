using BookingSystem.Interfaces;
using BookingSystem.Models;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Reflection.Metadata;

namespace BookingSystem
{
    public sealed class BookingService
    {

        private readonly IEventRepository _eventRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentService _paymentService;
        private readonly IClock _clock;
        private readonly IBookingIdGenerator _idGenerator;

        public BookingService(
            IEventRepository eventRepository,
            IBookingRepository bookingRepository,
            IPaymentService paymentService,
            IClock clock,
            IBookingIdGenerator idGenerator)
        {
            _eventRepository = eventRepository;
            _bookingRepository = bookingRepository;
            _paymentService = paymentService;
            _clock = clock;
            _idGenerator = idGenerator;
        }


        public Booking CreateBooking(BookingRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.EventId <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.EventId), "EventId must be > 0");

            if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains("@"))
                throw new ArgumentException("Invalid Email", nameof(request.CustomerEmail));

            if (request.SeatsCount <= 0 || request.SeatsCount > 10)
                throw new ArgumentOutOfRangeException(nameof(request.SeatsCount), "Seats count must be between 1 and 10.");

            if (request.PricePerSeat <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.PricePerSeat), "Price per seat must be greater than zero.");

            if (!_eventRepository.Exists(request.EventId))
                throw new InvalidOperationException($"Event with id {request.EventId} does not exist.");

            if (_eventRepository.GetAvailableSeats(request.EventId) < request.SeatsCount)
                throw new InvalidOperationException($"Not enough available seats for event with id {request.EventId}.");

            decimal totalAmount = request.SeatsCount * request.PricePerSeat;

            Guid newId = _idGenerator.Create();

            DateTimeOffset now = _clock.UtcNow;

            _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

            try
            {
                if (_paymentService.Charge(request.CustomerEmail, totalAmount))
                {
                    var booking = new Booking(
                        Id: newId,
                        EventId: request.EventId,
                        CustomerEmail: request.CustomerEmail,
                        SeatsCount: request.SeatsCount,
                        TotalAmount: totalAmount,
                        CreatedAt: now,
                        Status: BookingStatus.Confirmed
                    );
                    _bookingRepository.Save(booking);
                    return booking;
                }

                else
                {
                    _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);

                    var booking = new Booking(
                        Id: newId,
                        EventId: request.EventId,
                        CustomerEmail: request.CustomerEmail,
                        SeatsCount: request.SeatsCount,
                        TotalAmount: totalAmount,
                        CreatedAt: now,
                        Status: BookingStatus.PaymentFailed
                    );
                    _bookingRepository.Save(booking);
                    return booking;
                }

            }
            catch
            {
                _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
                throw; 
            }


        }



    }
}
