using CongestionTax.Core.Interfaces;

namespace CongestionTax.Application.Services
{
    public class CongestionTaxService : ICongestionTaxService
    {
        private readonly ITollFeeRepository _repository;

        public CongestionTaxService(ITollFeeRepository repository)
        {
            _repository = repository;
        }

        public int GetTax(IVehicle vehicle, DateTime[] dates)
        {
            // Skip calculation for toll-free vehicles.
            if (_repository.IsTollFreeVehicle(vehicle.GetVehicleType()))
                return 0;

            // Group timestamps by day because daily tax cap (60 SEK) applies per calendar day.
            var groupedByDay = dates
                .GroupBy(d => d.Date)
                .OrderBy(g => g.Key);

            int totalFee = 0;

            foreach (var group in groupedByDay)
            {
                var dayDates = group.OrderBy(d => d).ToArray();

                int dailyFee = CalculateDailyFee(dayDates);

                //Max 60 SEK/day

                dailyFee = Math.Min(dailyFee, _repository.GetMaxDailyFee());

                totalFee += dailyFee;
            }

            return totalFee;
        }
        private int CalculateDailyFee(DateTime[] dates)
        {
            DateTime intervalStart = dates[0];
            int totalFee = 0;
            int maxFeeInInterval = 0;

            foreach (var date in dates)
            {
                // Skip toll-free days (weekends, holidays, etc)
                if (_repository.IsTollFreeDate(date)) continue;

                int currentFee = _repository.GetTollFeeAmount(date);

                bool withinSameInterval = (date - intervalStart).TotalMinutes <= 60;

                if (withinSameInterval)
                {
                    maxFeeInInterval = Math.Max(maxFeeInInterval, currentFee);
                }
                else
                {
                    totalFee += maxFeeInInterval;

                    intervalStart = date;
                    maxFeeInInterval = currentFee;
                }
            }

            totalFee += maxFeeInInterval;

            return totalFee;
        }
    }
}
