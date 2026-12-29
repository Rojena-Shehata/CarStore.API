using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.Shared.C_DTOs.RentModuleDtos
{
    public class BookingConfirmationDto
    {
        public int ReservationId { get; set; }
        public string BookingReference { get; set; } = null!;

        public string CarName { get; set; } = null!;

        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public string PickupOffice { get; set; } = null!;
        public string ReturnOffice { get; set; } = null!;

        public int RentalDays { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "EGP";

        public string PaymentStatus { get; set; } = null!;
        public string QrToken { get; set; } = string.Empty;
    }
}
