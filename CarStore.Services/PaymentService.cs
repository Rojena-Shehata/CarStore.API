using CarStore.Domain.Contracts;
using CarStore.Domain.Entities.OrderModule.RentModule;
using CarStore.Domain.Entities.OrderModule.RentModule.Enum;
using CarStore.ServicesAbstraction;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IUnitOfWork unitOfWork, ILogger<PaymentService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task HandlePaymentIntentSucceededAsync( PaymentIntent paymentIntent)
        {
            // 1. Validate PaymentIntent
            if (paymentIntent == null ||
                string.IsNullOrWhiteSpace(paymentIntent.Id))
            {
                throw new ArgumentException("Invalid PaymentIntent.");
            }

            // 2. Find the related RentalPayment
            var paymentRepository =
                _unitOfWork.GetRepository<RentalPayment, int>();

            var payment = await paymentRepository
                .GetTable()
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(p =>
                    p.StripePaymentIntentId == paymentIntent.Id);

            if (payment == null)
            {
                _logger.LogWarning(
                    "No RentalPayment found for PaymentIntent {PaymentIntentId}",
                    paymentIntent.Id);

                return;
            }

            // 3. Idempotency: don't process an already-paid payment
            if (payment.PaymentStatus == PaymentStatus.Paid)
            {
                _logger.LogInformation(
                    "Payment {PaymentIntentId} is already paid.",
                    paymentIntent.Id);

                return;
            }

            // 4. Validate currency
            if (!string.Equals(
                paymentIntent.Currency,
                "egp",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Payment currency does not match.");
            }

            // 5. Validate amount
            var expectedAmount = payment.Amount * 100m;

            if (expectedAmount != decimal.Truncate(expectedAmount))
            {
                throw new InvalidOperationException(
                    "Payment amount has invalid precision.");
            }

            if (paymentIntent.AmountReceived !=
                decimal.ToInt64(expectedAmount))
            {
                throw new InvalidOperationException(
                    "Received amount does not match expected amount.");
            }

            // 6. Update Payment
            payment.PaymentStatus = PaymentStatus.Paid;
            payment.PaymentDate = DateTime.UtcNow;

            if (payment.Reservation.Status != ReservationStatus.Cancelled)
            {
                payment.Reservation.Status = ReservationStatus.Active;

                // Generate QR Token only once
                if (string.IsNullOrWhiteSpace(payment.Reservation.QrToken))
                {
                    payment.Reservation.QrToken =
                        Guid.NewGuid().ToString("N");
                }
            }
            if (payment.Reservation.Status != ReservationStatus.Cancelled)
            {
                payment.Reservation.Status = ReservationStatus.Active;

                // Generate QR Token only once
                if (string.IsNullOrWhiteSpace(payment.Reservation.QrToken))
                {
                    payment.Reservation.QrToken =
                        Guid.NewGuid().ToString("N");
                }
            }
            // 8. Save changes
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
