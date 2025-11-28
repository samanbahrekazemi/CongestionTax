namespace CongestionTax.Core.Interfaces
{
    public interface ICongestionTaxService
    {
        int GetTax(IVehicle vehicle, DateTime[] dates);
    }
}
