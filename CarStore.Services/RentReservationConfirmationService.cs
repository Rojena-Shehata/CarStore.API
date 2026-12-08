using CarStore.Domain.Contracts;
using CarStore.Domain.Entities.CarModule.Enums;
using CarStore.Domain.Entities.OrderModule.RentModule;
using CarStore.Domain.Entities.OrderModule.RentModule.Enum;
using CarStore.ServicesAbstraction;
using CarStore.Shared.C_DTOs.CarModuleDtos;
using CarStore.Shared.C_DTOs.RentModuleDtos;
using CarStore.Shared.CommonResult;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.Services
{
    public class RentReservationConfirmationService : IRentReservationConfirmationService
    {
        private readonly IUnitOfWork _unitOfWork;
        /*------------------------------------------------------------------------*/
        public RentReservationConfirmationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork; 
        }
        /*------------------------------------------------------------------------*/
        public async Task<Result<BookingConfirmationDto>> GetConfirmationAsync(string userId, int reservationId)
        {
            // 1. Find reservation and load related data
            var reservation = await _unitOfWork
                .GetRepository<Reservation, int>()
                .GetTable()
                .Include(r => r.Car)
                .Include(r => r.PickupOffice)
                .Include(r => r.ReturnOffice)
                .FirstOrDefaultAsync(r =>
                    r.Id == reservationId &&
                    r.UserId == userId);

            if (reservation is null)
            {
                return Error.NotFound(
                    "Reservation.NotFound",
                    $"Reservation with ID {reservationId} was not found.");
            }

            // 2. Make sure payment is completed
            var isPaid = await _unitOfWork
                .GetRepository<RentalPayment, int>()
                .GetTable()
                .AnyAsync(p =>
                    p.ReservationId == reservationId &&
                    p.PaymentStatus == PaymentStatus.Paid);

            if (!isPaid)
            {
                return Error.Validation(
                    "Payment.NotPaid",
                    "Reservation payment has not been completed.");
            }

            // 3. Map reservation data to BookingConfirmationDto
            var confirmation = new BookingConfirmationDto
            {
                ReservationId = reservation.Id,
                BookingReference = reservation.BookingReference,

                CarName = reservation.Car?.Name ?? "Unknown",

                PickupDate = reservation.PickupDate,
                ReturnDate = reservation.ReturnDate,

                PickupOffice = reservation.PickupOffice?.Name ?? "Unknown",
                ReturnOffice = reservation.ReturnOffice?.Name ?? "Not specified",

                RentalDays = reservation.RentnalDurationInDays,
                TotalAmount = reservation.TotalPrice,

                Currency = "EGP",
                PaymentStatus = PaymentStatus.Paid.ToString()
            };

            // 4. Return confirmation
            return confirmation;
        }
    }
}
