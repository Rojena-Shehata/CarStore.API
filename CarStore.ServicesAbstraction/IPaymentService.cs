using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.ServicesAbstraction
{
    public interface IPaymentService
    {
        Task HandlePaymentIntentSucceededAsync(
        PaymentIntent paymentIntent);
    }
}
