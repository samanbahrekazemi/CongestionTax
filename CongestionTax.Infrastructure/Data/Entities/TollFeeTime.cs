namespace CongestionTax.Infrastructure.Data.Entities
{
    public class TollFeeTime : BaseEntity
    {

        public int StartHour { get; set; }
        public int StartMinute { get; set; }
        public int EndHour { get; set; }
        public int EndMinute { get; set; }
        public int Amount { get; set; }

    }
}
