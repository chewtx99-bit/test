namespace mcd22.Models
{
    public class Bot
    {
        public int BotId { get; set; }

        public Order CurrentOrder { get; set; }

        public bool IsStopped { get; set; } = false;
    }
}
