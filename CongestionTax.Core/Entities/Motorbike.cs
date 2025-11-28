using CongestionTax.Core.Interfaces;

namespace CongestionTax.Core.Entities
{
    public class Motorbike : IVehicle
    {
        public string GetVehicleType() { return "Motorbike"; }
    }
}
