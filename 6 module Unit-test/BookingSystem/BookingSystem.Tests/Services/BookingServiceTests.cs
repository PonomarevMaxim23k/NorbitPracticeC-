using BookingSystem.Interfaces;
using BookingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Tests.Services
{
    [TestClass]
    public class BookingServiceTests
    {
        private FakeEventRepository _fakeEventRepository;
        private FakeBookingRepository _fakeBookingRepository;
        private FakePaymentService _fakePaymentService;
        private FakeClock _fakeClock;
        private FakeBookingIdGenerator _fakeBookingIdGenerator;
        private BookingService _sut;


        [TestInitialize]
        public void Setup()
        {
            _fakeEventRepository = new FakeEventRepository();
            _fakeBookingRepository = new FakeBookingRepository();
            _fakePaymentService = new FakePaymentService();
            _fakeClock = new FakeClock();
            _fakeBookingIdGenerator = new FakeBookingIdGenerator();

            _sut = new BookingService(
                _fakeEventRepository,
                _fakeBookingRepository,
                _fakePaymentService,
                _fakeClock,
                _fakeBookingIdGenerator);

        }

        // Тест 1 успешное бронирование
        [TestMethod]
        public void CreateBooking_ValidRequest_ReturnsConfirmedBooking()
        {
            // Arrange
            _fakeEventRepository.EventExists = true;
            _fakeEventRepository.AvailableSeats = 5;
            _fakePaymentService.ShouldReturnSuccess = true;
            _fakeClock.FixedTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            _fakeBookingIdGenerator.fixedId = Guid.Parse("11111111-1111-1111-1111-111111111111");

            var request = new BookingRequest(
                EventId: 1,
                CustomerEmail: "qweqwe@mail.com",
                SeatsCount: 2,
                PricePerSeat: 100);
            // Act
            var result = _sut.CreateBooking(request);

            // Assert
            Assert.AreEqual(BookingStatus.Confirmed, result.Status);
            Assert.AreEqual(200m, result.TotalAmount);
            Assert.AreEqual(_fakeClock.FixedTime, result.CreatedAt);
            Assert.AreEqual(1, _fakeEventRepository.ReserveSeatsCallCount);
            Assert.AreEqual(0, _fakeEventRepository.ReleaseSeatsCallCount);
            Assert.IsNotNull(_fakeBookingRepository.SavedBooking);

        }

        // Тест 2 Отказ оплаты
        [TestMethod]
        public void CreateBooking_PaymentFails_ReleasesSeatsAndSavesFailedBooking()
        {
            // Arrange
            _fakeEventRepository.EventExists = true;
            _fakeEventRepository.AvailableSeats = 5;
            _fakePaymentService.ShouldReturnSuccess = false;


            _fakeClock.FixedTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            _fakeBookingIdGenerator.fixedId = Guid.Parse("11111111-1111-1111-1111-111111111111");


            var request = new BookingRequest(1, "qweqwe@mail.com", 2, 150);
            // Act
            var result = _sut.CreateBooking(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_fakeBookingIdGenerator.fixedId, result.Id);
            Assert.AreEqual(1, result.EventId);
            Assert.AreEqual("qweqwe@mail.com",result.CustomerEmail);
            Assert.AreEqual(2, result.SeatsCount);
            Assert.AreEqual(300m, result.TotalAmount);
            Assert.AreEqual(_fakeClock.FixedTime, result.CreatedAt);
            Assert.AreEqual(BookingStatus.PaymentFailed, result.Status);
        }

        // Тест 3 Отмена платежа и отмена брони
        [TestMethod]
        public void CreateBooking_PaymentThrowsException_ReleasesSeatsAndThrows()
        {
            // Arrange
            _fakeEventRepository.EventExists = true;
            _fakeEventRepository.AvailableSeats = 5;
            _fakePaymentService.ExceptionToThrow = new InvalidOperationException("Ошибка оплаты");

            var request = new BookingRequest(1, "qweqwe@mail.com", 2, 100);

            // Assert => Act

            Assert.Throws<InvalidOperationException>(() => _sut.CreateBooking(request));
            Assert.AreEqual(1, _fakeEventRepository.ReleaseSeatsCallCount);
            Assert.IsNull(_fakeBookingRepository.SavedBooking);
        }


        // Тест 4 валидация
        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(11)]
        [DataRow(100)]
        public void CreateBooking_InvalidSeatsCount_ThrowsArgumentOutOfRangeException(int invalidSeatsCount)
        {
            // Arrange

            var request = new BookingRequest(
                EventId: 1,
                CustomerEmail: "qweqwe@mail.com",
                SeatsCount: invalidSeatsCount,
                PricePerSeat: 100);

            // Assert => Act

            Assert.Throws<ArgumentOutOfRangeException>(() => _sut.CreateBooking(request));


            // Assert
            Assert.AreEqual(0, _fakeEventRepository.ReserveSeatsCallCount);
            Assert.AreEqual(0, _fakePaymentService.ChargeCallCount);
        }
        // Тест 5 проверка доступности
        [TestMethod]
        [DataRow(false, 10, 2, "EventDoesNotExist")]
        [DataRow(true, 1, 3, "NotEnoughSeats")]
        public void CreateBooking_AvailabilityCheckFails_ThrowsInvalidOperationException(
            bool eventExists,
            int availableSeats,
            int requestedSeats,
            string testCase)
        {
            //Arrange
            _fakeEventRepository.EventExists = eventExists;
            _fakeEventRepository.AvailableSeats = availableSeats;

            var request = new BookingRequest(1, "qweqwe@mail.com", requestedSeats, 100);

            // Assert => Act
            Assert.Throws<InvalidOperationException>(
                () => _sut.CreateBooking(request));
            Assert.AreEqual(0, _fakeEventRepository.ReserveSeatsCallCount);
            Assert.AreEqual(0, _fakeEventRepository.ReleaseSeatsCallCount);
            Assert.AreEqual(0, _fakePaymentService.ChargeCallCount);
            Assert.IsNull(_fakeBookingRepository.SavedBooking);
        }


        // Тест 6 рассчет суммы
        [TestMethod]
        [DataRow(1, 100, 100)]
        [DataRow(2, 500, 1000)]
        [DataRow(3, 1250, 3750)]
        public void CreateBooking_CalculateTotalAmountCorrectly(int seatsCount, int pricePerSeat, int totalAmount)
        {
            {
                // Arrange
                _fakeEventRepository.EventExists = true;
                _fakeEventRepository.AvailableSeats = 10;
                _fakePaymentService.ShouldReturnSuccess = true;

                var request = new BookingRequest(1, "qweqwe@mail.com", seatsCount, pricePerSeat);

                // Act
                var result = _sut.CreateBooking(request);

                // Assert
                Assert.AreEqual(totalAmount, result.TotalAmount);

                Assert.AreEqual(BookingStatus.Confirmed, result.Status);
                
            }
        }
    }
}
