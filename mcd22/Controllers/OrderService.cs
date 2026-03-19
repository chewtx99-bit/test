using mcd22.Models;

public class OrderService
{
    public List<Order> PendingOrders = new();
    public List<Order> CompletedOrders = new();
    public List<Bot> Bots = new();

    private int orderCounter = 1;
    private int botCounter = 1;

    private object _lock = new();

    public void AddOrder(string type)
    {
        lock (_lock)
        {
            var order = new Order
            {
                OrderNumber = orderCounter++,
                Type = type,
                Status = "PENDING"
            };

            if (type == "VIP")
            {
                int vipCount = PendingOrders.Count(o => o.Type == "VIP");
                PendingOrders.Insert(vipCount, order);
            }
            else
            {
                PendingOrders.Add(order);
            }
        }
    }

    public void AddBot()
    {
        var bot = new Bot
        {
            BotId = botCounter++
        };

        Bots.Add(bot);

        // Start bot loop
        _ = RunBot(bot);
    }

    public void RemoveBot()
    {
        lock (_lock)
        {
            if (!Bots.Any()) return;

            var bot = Bots.Last();
            bot.IsStopped = true;

            // Return current order to pending
            if (bot.CurrentOrder != null)
            {
                bot.CurrentOrder.Status = "PENDING";
                PendingOrders.Insert(0, bot.CurrentOrder);
            }

            Bots.Remove(bot);
        }
    }

    private async Task RunBot(Bot bot)
    {
        while (!bot.IsStopped)
        {
            Order order = null;

            lock (_lock)
            {
                if (PendingOrders.Any())
                {
                    order = PendingOrders.First();
                    PendingOrders.RemoveAt(0);

                    order.Status = "PROCESSING";
                    order.StartTime = DateTime.Now;
                    bot.CurrentOrder = order;
                }
            }

            if (order == null)
            {
                // IDLE
                await Task.Delay(1000);
                continue;
            }

            // PROCESS ORDER
            await Task.Delay(10000);

            lock (_lock)
            {
                if (!bot.IsStopped)
                {
                    order.Status = "COMPLETE";
                    CompletedOrders.Add(order);
                    bot.CurrentOrder = null;
                }
            }
        }
    }
}