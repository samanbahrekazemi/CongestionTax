using CongestionTax.Core.Entities;
using CongestionTax.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CongestionTax.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaxController : ControllerBase
    {
        private readonly ICongestionTaxService _taxService;

        public TaxController(ICongestionTaxService taxService)
        {
            _taxService = taxService;
        }

        public class TaxCalculationRequest
        {
            public DateTime[] Dates { get; set; } = [];
            public required string VehicleType { get; set; } // Car, Motorbike, Bus, etc.
        }

        [HttpPost("calculate")]
        public IActionResult CalculateTax([FromBody] TaxCalculationRequest request)
        {
            IVehicle vehicle = request.VehicleType.ToLower() switch
            {
                "car" => new Car(),
                "motorbike" => new Motorbike(),
                //"bus" => new Bus(),
                //"emergency" => new EmergencyVehicle(),
                //"diplomat" => new DiplomatVehicle(),
                //"military" => new MilitaryVehicle(),
                //"foreign" => new ForeignVehicle(),
                _ => throw new ArgumentException($"Unsupported vehicle type: {request.VehicleType}")
            };


            var totalTax = _taxService.GetTax(vehicle, request.Dates);
            return Ok(new { TotalTax = totalTax });
        }
    }
}
