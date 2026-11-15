using CarStore.ServicesAbstraction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStore.Presentation.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ApiBaseController
    {
        //& "C:\Tools\stripe_extracted\stripe.exe" trigger payment_intent.succeeded

        private readonly IConfiguration _configuration;
        private readonly IPaymentService _paymentservice;
        private readonly ILogger<PaymentsController> _logger;


        /*-------------------------------------------------------------*/
        public PaymentsController(IConfiguration configuration, IPaymentService paymentService, ILogger<PaymentsController> logger)
        {
            _configuration = configuration;
            _paymentservice = paymentService;
            _logger = logger;
        }
        /*-------------------------------------------------------------*/
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(Request.Body)
                .ReadToEndAsync();

            var signature = Request.Headers["Stripe-Signature"]
                .ToString();

            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            if (string.IsNullOrWhiteSpace(webhookSecret))
            {
                _logger.LogError("Stripe webhook secret is missing.");
                return StatusCode(500);
            }

            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signature,
                    webhookSecret,
                    throwOnApiVersionMismatch: false
                );
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Invalid Stripe webhook signature.");
                return BadRequest();
            }

            try
            {
                switch (stripeEvent.Type)
                {
                    case "payment_intent.succeeded":

                        var paymentIntent =
                            stripeEvent.Data.Object as PaymentIntent;

                        if (paymentIntent == null)
                            return BadRequest();

                        await _paymentservice
                            .HandlePaymentIntentSucceededAsync(paymentIntent);

                        break;

                    default:
                        _logger.LogInformation(
                            "Unhandled Stripe event: {EventType}",
                            stripeEvent.Type);
                        break;
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process Stripe event {EventId}",
                    stripeEvent.Id);

                return StatusCode(500);
            }

        }
    }
}
