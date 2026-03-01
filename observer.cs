using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.practice6
{
    public interface IObserver
    {
        string Name { get; }
        void Update(string stock, double price);
    }

    public interface ISubject
    {
        void Subscribe(string stock, IObserver observer);
        void Unsubscribe(string stock, IObserver observer);
        Task NotifyAsync(string stock, double price);
    }

    public class StockExchange : ISubject
    {
        private Dictionary<string, List<IObserver>> subscribers =
            new Dictionary<string, List<IObserver>>();

        private Dictionary<string, double> stockPrices =
            new Dictionary<string, double>();

        public void Subscribe(string stock, IObserver observer)
        {
            if (!subscribers.ContainsKey(stock))
                subscribers[stock] = new List<IObserver>();

            subscribers[stock].Add(observer);

            Console.WriteLine(
                $"LOG: {observer.Name} subscribed to {stock}");
        }

        public void Unsubscribe(string stock, IObserver observer)
        {
            if (subscribers.ContainsKey(stock))
            {
                subscribers[stock].Remove(observer);
                Console.WriteLine(
                    $"LOG: {observer.Name} unsubscribed from {stock}");
            }
        }

        public async Task NotifyAsync(string stock, double price)
        {
            if (!subscribers.ContainsKey(stock))
                return;

            var tasks = new List<Task>();

            foreach (var observer in subscribers[stock])
            {
                tasks.Add(Task.Run(() =>
                    observer.Update(stock, price)));
            }

            await Task.WhenAll(tasks);
        }

        public async Task SetStockPrice(string stock, double price)
        {
            stockPrices[stock] = price;

            Console.WriteLine(
                $"\nMARKET UPDATE: {stock} = {price}");

            await NotifyAsync(stock, price);
        }

        public void GenerateReport()
        {
            Console.WriteLine("\n--- Subscription Report ---");

            foreach (var pair in subscribers)
            {
                Console.WriteLine($"Stock: {pair.Key}");
                foreach (var obs in pair.Value)
                    Console.WriteLine($"  - {obs.Name}");
            }
        }
    }

    public class Trader : IObserver
    {
        public string Name { get; }

        public Trader(string name)
        {
            Name = name;
        }

        public void Update(string stock, double price)
        {
            Console.WriteLine(
                $"Trader {Name}: {stock} price = {price}");
        }
    }

    public class TradingRobot : IObserver
    {
        public string Name { get; }
        private double buyBelow;
        private double sellAbove;

        public TradingRobot(
            string name,
            double buyBelow,
            double sellAbove)
        {
            Name = name;
            this.buyBelow = buyBelow;
            this.sellAbove = sellAbove;
        }

        public void Update(string stock, double price)
        {
            if (price < buyBelow)
                Console.WriteLine(
                    $"Robot {Name}: BUY {stock}");

            else if (price > sellAbove)
                Console.WriteLine(
                    $"Robot {Name}: SELL {stock}");
        }
    }

    public class MobileAppObserver : IObserver
    {
        public string Name { get; }

        public MobileAppObserver(string name)
        {
            Name = name;
        }

        public void Update(string stock, double price)
        {
            Console.WriteLine(
                $"Mobile App {Name}: Notification {stock} -> {price}");
        }
    }

    class Program
    {
        static async Task Main()
        {
            StockExchange exchange = new StockExchange();

            Trader trader1 = new Trader("Alex");
            TradingRobot robot =
                new TradingRobot("BotX", 90, 150);
            MobileAppObserver app =
                new MobileAppObserver("PhoneApp");

            exchange.Subscribe("AAPL", trader1);
            exchange.Subscribe("AAPL", robot);
            exchange.Subscribe("GOOG", app);
            exchange.Subscribe("GOOG", trader1);

            await exchange.SetStockPrice("AAPL", 120);
            await exchange.SetStockPrice("AAPL", 80);
            await exchange.SetStockPrice("GOOG", 200);

            exchange.Unsubscribe("AAPL", trader1);

            await exchange.SetStockPrice("AAPL", 160);

            exchange.GenerateReport();
        }
    }
}
