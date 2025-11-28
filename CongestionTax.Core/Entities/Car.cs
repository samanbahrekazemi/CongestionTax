using CongestionTax.Core.Interfaces;

namespace CongestionTax.Core.Entities
{
    public class Car : IVehicle
    {
        public String GetVehicleType() { return "Car"; }
    }
}
