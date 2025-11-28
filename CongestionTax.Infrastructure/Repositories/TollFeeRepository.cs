using CongestionTax.Core.Interfaces;
using CongestionTax.Infrastructure.Data;

namespace CongestionTax.Infrastructure.Repositories
{
    public class TollFeeRepository : ITollFeeRepository
    {
        private readonly ApplicationDbContext _context;

        public TollFeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool IsTollFreeVehicle(string vehicleType)
        {
            return _context.TollFreeVehicles
                .Any(v => v.VehicleType.ToLower() == vehicleType.ToLower());
        }

        public bool IsTollFreeDate(DateTime date)
        {
            // 1. آخر هفته‌ها
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                return true;

            // 2. ماه جولای
            if (date.Month == 7)
                return true;

            // تاریخ امروز: (فقط سال، ماه، روز مهم است)
            var currentDate = date.Date;

            // بررسی تعطیلات رسمی
            if (_context.TollFreeDates.Any(d => d.Date.Date == currentDate))
                return true;

            // بررسی روز قبل از تعطیلات رسمی
            var tomorrow = currentDate.AddDays(1);
            if (_context.TollFreeDates.Any(d => d.Date.Date == tomorrow))
            {
                // برای روز قبل از تعطیلات، عوارض تا ساعت 18:30 دریافت می‌شود، اما بر اساس
                // قانون اصلی Gothenburg، مالیات در "روز قبل از تعطیلات عمومی" اخذ نمی‌شود.
                return true;
            }

            return false;
        }

        public int GetTollFeeAmount(DateTime date)
        {
            // خواندن مبلغ عوارض از جدول TollFeeTimes بر اساس ساعت و دقیقه
            int hour = date.Hour;
            int minute = date.Minute;

            var rule = _context.TollFeeTimes
                .FirstOrDefault(t =>
                    // شرط شروع: ساعت عبور باید بزرگتر یا مساوی ساعت شروع باشد
                    (hour > t.StartHour || (hour == t.StartHour && minute >= t.StartMinute)) &&
                    // شرط پایان: ساعت عبور باید کوچکتر از ساعت پایان باشد
                    // یا اگر ساعت مساوی ساعت پایان است، دقیقه باید کوچکتر از دقیقه پایان باشد
                    (hour < t.EndHour || (hour == t.EndHour && minute <= t.EndMinute))
                );

            return rule?.Amount ?? 0; // اگر قانونی پیدا نشد، 0 برمی‌گرداند.
        }

        public int GetMaxDailyFee() => 60;
    }
}
