namespace mcd22.Models
{
    public class Order
    {
        public DateTime? StartTime { get; set; }
        public int OrderNumber { get; set; }

        public string Type { get; set; } // VIP or NORMAL

        public string Status { get; set; } // PENDING / PROCESSING / COMPLETE
    }
}
