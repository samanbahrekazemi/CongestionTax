namespace CongestionTax.Core.Interfaces
{
    public interface ITollFeeRepository
    {
        int GetTollFeeAmount(DateTime date);
        bool IsTollFreeVehicle(string vehicleType);
        bool IsTollFreeDate(DateTime date);
        int GetMaxDailyFee();
    }
}
