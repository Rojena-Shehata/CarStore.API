using CarStore.Domain.Contracts;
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
    }
}
