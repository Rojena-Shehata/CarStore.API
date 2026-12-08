using CarStore.Shared.C_DTOs.RentModuleDtos;
using CarStore.Shared.CommonResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.ServicesAbstraction
{
    public interface IRentReservationConfirmationService 
    {
        Task<Result<BookingConfirmationDto>> GetConfirmationAsync( string userId, int reservationId);
    }
}
