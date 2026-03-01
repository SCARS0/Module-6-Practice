//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1.practice6
//{
//    public interface ICostCalculationStrategy
//    {
//        double CalculateCost(TravelRequest request);
//    }

//    public class TravelRequest
//    {
//        public double Distance { get; set; }
//        public int Passengers { get; set; }
//        public string ServiceClass { get; set; }
//        public bool HasDiscount { get; set; }
//        public int BaggageCount { get; set; }
//    }

//    public class PlaneCostStrategy : ICostCalculationStrategy
//    {
//        public double CalculateCost(TravelRequest request)
//        {
//            double basePrice = request.Distance * 0.5;

//            if (request.ServiceClass == "Business")
//                basePrice *= 2;

//            basePrice += request.BaggageCount * 30;

//            if (request.HasDiscount)
//                basePrice *= 0.9;

//            return basePrice * request.Passengers;
//        }
//    }

//    public class TrainCostStrategy : ICostCalculationStrategy
//    {
//        public double CalculateCost(TravelRequest request)
//        {
//            double basePrice = request.Distance * 0.2;

//            if (request.ServiceClass == "Business")
//                basePrice *= 1.5;

//            basePrice += request.BaggageCount * 10;

//            if (request.HasDiscount)
//                basePrice *= 0.9;

//            return basePrice * request.Passengers;
//        }
//    }

//    public class BusCostStrategy : ICostCalculationStrategy
//    {
//        public double CalculateCost(TravelRequest request)
//        {
//            double basePrice = request.Distance * 0.1;

//            basePrice += request.BaggageCount * 5;

//            if (request.HasDiscount)
//                basePrice *= 0.85;

//            return basePrice * request.Passengers;
//        }
//    }

//    public class TravelBookingContext
//    {
//        private ICostCalculationStrategy strategy;

//        public void SetStrategy(ICostCalculationStrategy strategy)
//        {
//            this.strategy = strategy;
//        }

//        public double CalculateTripCost(TravelRequest request)
//        {
//            if (strategy == null)
//                throw new Exception("Strategy not selected");

//            return strategy.CalculateCost(request);
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            try
//            {
//                TravelBookingContext context =
//                    new TravelBookingContext();

//                Console.WriteLine("Select transport:");
//                Console.WriteLine("1 - Plane");
//                Console.WriteLine("2 - Train");
//                Console.WriteLine("3 - Bus");

//                string choice = Console.ReadLine();

//                switch (choice)
//                {
//                    case "1":
//                        context.SetStrategy(new PlaneCostStrategy());
//                        break;
//                    case "2":
//                        context.SetStrategy(new TrainCostStrategy());
//                        break;
//                    case "3":
//                        context.SetStrategy(new BusCostStrategy());
//                        break;
//                    default:
//                        Console.WriteLine("Invalid transport");
//                        return;
//                }

//                TravelRequest request = new TravelRequest();

//                Console.Write("Distance (km): ");
//                request.Distance =
//                    double.Parse(Console.ReadLine());

//                Console.Write("Passengers: ");
//                request.Passengers =
//                    int.Parse(Console.ReadLine());

//                Console.Write("Service class (Economy/Business): ");
//                request.ServiceClass =
//                    Console.ReadLine();

//                Console.Write("Discount? (yes/no): ");
//                request.HasDiscount =
//                    Console.ReadLine().ToLower() == "yes";

//                Console.Write("Baggage count: ");
//                request.BaggageCount =
//                    int.Parse(Console.ReadLine());

//                double total =
//                    context.CalculateTripCost(request);

//                Console.WriteLine(
//                    $"Total trip cost: {total}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error: {ex.Message}");
//            }
//        }
//    }
//}
