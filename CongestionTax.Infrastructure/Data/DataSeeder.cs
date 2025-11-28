using CongestionTax.Infrastructure.Data.Entities;

namespace CongestionTax.Infrastructure.Data
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedTollFreeVehicles();
            await SeedTollFeeTimes();
            await SeedTollFreeDates();

            await _context.SaveChangesAsync();
        }

        private async Task SeedTollFreeVehicles()
        {
            if (_context.TollFreeVehicles.Any()) return;

            var vehicles = new List<TollFreeVehicle>
            {
                new() { Id = 1, VehicleType = "Motorbike" },
                new() { Id = 2, VehicleType = "Emergency" },
                new() { Id = 3, VehicleType = "Bus" },
                new() { Id = 4, VehicleType = "Diplomat" },
                new() { Id = 5, VehicleType = "Military" },
                new() { Id = 6, VehicleType = "Foreign" }
            };

            await _context.TollFreeVehicles.AddRangeAsync(vehicles);
        }

        private async Task SeedTollFeeTimes()
        {
            if (_context.TollFeeTimes.Any()) return;

            var times = new List<TollFeeTime>
            {
                new() { Id = 1,  StartHour = 6, StartMinute = 0,  EndHour = 6, EndMinute = 29, Amount = 8 },
                new() { Id = 2,  StartHour = 6, StartMinute = 30, EndHour = 6, EndMinute = 59, Amount = 13 },
                new() { Id = 3,  StartHour = 7, StartMinute = 0,  EndHour = 7, EndMinute = 59, Amount = 18 },
                new() { Id = 4,  StartHour = 8, StartMinute = 0,  EndHour = 8, EndMinute = 29, Amount = 13 },
                new() { Id = 5,  StartHour = 8, StartMinute = 30, EndHour = 14, EndMinute = 59, Amount = 8 },
                new() { Id = 6,  StartHour = 15, StartMinute = 0, EndHour = 15, EndMinute = 29, Amount = 13 },
                new() { Id = 7,  StartHour = 15, StartMinute = 30, EndHour = 16, EndMinute = 59, Amount = 18 },
                new() { Id = 8,  StartHour = 17, StartMinute = 0, EndHour = 17, EndMinute = 59, Amount = 13 },
                new() { Id = 9,  StartHour = 18, StartMinute = 0, EndHour = 18, EndMinute = 29, Amount = 8 },
                new() { Id = 10, StartHour = 18, StartMinute = 30, EndHour = 5, EndMinute = 59, Amount = 0 }
            };

            await _context.TollFeeTimes.AddRangeAsync(times);
        }

        private async Task SeedTollFreeDates()
        {
            if (_context.TollFreeDates.Any()) return;

            var dates = new List<TollFreeDate>
            {
                new() { Id = 1,  Date = new DateTime(2013, 1, 1) },
                new() { Id = 2,  Date = new DateTime(2013, 3, 28) },
                new() { Id = 3,  Date = new DateTime(2013, 3, 29) },
                new() { Id = 4,  Date = new DateTime(2013, 4, 1) },
                new() { Id = 5,  Date = new DateTime(2013, 4, 30) },
                new() { Id = 6,  Date = new DateTime(2013, 5, 1) },
                new() { Id = 7,  Date = new DateTime(2013, 5, 8) },
                new() { Id = 8,  Date = new DateTime(2013, 5, 9) },
                new() { Id = 9,  Date = new DateTime(2013, 6, 5) },
                new() { Id = 10, Date = new DateTime(2013, 6, 6) },
                new() { Id = 11, Date = new DateTime(2013, 6, 21) }
            };

            await _context.TollFreeDates.AddRangeAsync(dates);
        }
    }
}
