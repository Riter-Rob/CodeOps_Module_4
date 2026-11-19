using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AddisEats.Api.Models;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DeliveryController : ControllerBase
{
    private readonly DeliveryOptions _options;
    private readonly IPaymentProvider _paymentProvider;

    public DeliveryController(IOptions<DeliveryOptions> options, IPaymentProvider paymentProvider)
    {
        _options = options.Value;
        _paymentProvider = paymentProvider;
    }

    [HttpGet("options")]
    public IActionResult GetOptions()
    {
        return Ok(new
        {
            freeAboveEtb = _options.FreeAboveEtb,
            defaultFeeEtb = _options.DefaultFeeEtb,
            paymentProvider = _paymentProvider.Name
        });
    }
}
