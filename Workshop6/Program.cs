using System;
using System.Linq;
using System.Collections.Generic;

namespace Workshop6
{
    internal delegate int Calculate(int x, int y);
    internal delegate double DiscountStrategy(double price);

    internal class Program
    {
        static void Main(string[] args)
        {
            // Rectangle demo from previous task
            var rect = new Rectangle(3.5, 4.2);
            Console.WriteLine($"Width: {rect.Width}, Height: {rect.Height}");
            Console.WriteLine($"Area: {rect.Area()}");
            Console.WriteLine($"Perimeter: {rect.Perimeter()}");
            Console.WriteLine();

            // Delegate Calculate demonstration
            Calculate calc = Add;
            Console.WriteLine($"Add(7, 3) = {calc(7, 3)}");
            calc = Subtract;
            Console.WriteLine($"Subtract(7, 3) = {calc(7, 3)}");
            Console.WriteLine();

            // DiscountStrategy demonstration
            double price = 100.0;
            DiscountStrategy discount = FestivalDiscount;
            Console.WriteLine($"FestivalDiscount on {price:C} => {discount(price):C}");
            discount = SeasonalDiscount;
            Console.WriteLine($"SeasonalDiscount on {price:C} => {discount(price):C}");
            discount = NoDiscount;
            Console.WriteLine($"NoDiscount on {price:C} => {discount(price):C}");
            Console.WriteLine();

            // 2.2 Call CalculateFinalPrice passing each discount strategy method
            Console.WriteLine($"CalculateFinalPrice with FestivalDiscount => {CalculateFinalPrice(price, FestivalDiscount):C}");
            Console.WriteLine($"CalculateFinalPrice with SeasonalDiscount => {CalculateFinalPrice(price, SeasonalDiscount):C}");
            Console.WriteLine($"CalculateFinalPrice with NoDiscount => {CalculateFinalPrice(price, NoDiscount):C}");
            Console.WriteLine();

            // 2.3 Call CalculateFinalPrice with a lambda that grants 30% discount
            Console.WriteLine($"CalculateFinalPrice with 30% lambda discount => {CalculateFinalPrice(price, p => p * 0.70):C}");
            Console.WriteLine();

            // New: ProcessNumbers demonstration
            int[] numbers = { 1, 2, 3, 4, 10, 12, 15, 20 };

            Console.WriteLine("Only even numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);
            Console.WriteLine();

            Console.WriteLine("Only numbers greater than 10:");
            ProcessNumbers(numbers, n => n > 10);
            Console.WriteLine();

            // Selecting / Projection: square numbers using LINQ
            var list = new List<int> { 1, 2, 3, 4, 5 };
            var squared = list.Select(n => n * n).ToList();
            Console.WriteLine("Squared numbers: " + string.Join(", ", squared));
            Console.WriteLine();

            // Filtering (Where): filter premium books priced above Rs. 1000
            var books = new List<Book>
            {
                new Book("Clean Code", 950),
                new Book("Pro C# 10", 1500),
                new Book("Design Patterns", 1200),
                new Book("Learning LINQ", 750),
                new Book("Advanced .NET", 1800)
            };
            var premiumBooks = books.Where(b => b.Price > 1000).ToList();
            Console.WriteLine("Premium books (Price > Rs. 1000):");
            foreach (var b in premiumBooks) Console.WriteLine($"{b.Title} - Rs. {b.Price}");
            Console.WriteLine();

            // Sorting (OrderBy): sort student names alphabetically and award top 10
            var students = new List<Student>
            {
                new Student("Zara"),
                new Student("Alex"),
                new Student("Monica"),
                new Student("Brian"),
                new Student("Charlie"),
                new Student("Nina"),
                new Student("Yusuf"),
                new Student("Isha"),
                new Student("Omar"),
                new Student("Liam"),
                new Student("Sophia"),
                new Student("Ethan")
            };
            var winners = students.OrderBy(s => s.Name).Take(10).ToList();
            Console.WriteLine("AAA scholarship winners (alphabetically sorted, top 10):");
            foreach (var w in winners) Console.WriteLine(w.Name);
            Console.WriteLine();

            // --- Travel company: bookings and transformation as requested ---
            var bookings = new List<TourBooking>
            {
                new TourBooking("Alice", "Kathmandu", 8000, 3, false),
                new TourBooking("Bob", "Paris", 25000, 7, true),
                new TourBooking("Chetan", "Pokhara", 12000, 5, false),
                new TourBooking("Diana", "Tokyo", 15000, 4, true),
                new TourBooking("Eve", "Chitwan", 5000, 2, false),
                new TourBooking("Frank", "Sydney", 20000, 10, true),
                new TourBooking("Gita", "Lumbini", 11000, 6, false)
            };

            // Apply filters: Price > 10000 OR DurationInDay > 4 (if you mean both, use &&)
            // The scenario earlier requested both filters individually; here we create one combined filtered set (either condition).
            var filtered = bookings
                .Where(t => t.Price > 10000 || t.DurationInDay > 4);

            // Transform (project) into the required shape, include Price for sorting/display
            var projected = filtered
                .Select(t => new
                {
                    CustomName = t.CustomerName,
                    t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    t.Price,
                    t.DurationInDay
                })
                // Sort: Domestic first, then International — explicit key ensures Domestic comes first
                .OrderBy(p => p.Category == "International") // false (Domestic) before true (International)
                .ThenBy(p => p.Price)
                .ToList();

            // Display each element in a clean format
            Console.WriteLine("Transformed and sorted bookings (Domestic first, then International; sorted by Price):");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"{"Customer",-15} | {"Destination",-15} | {"Category",-13} | {"Duration",-8} | {"Price",12}");
            Console.WriteLine(new string('-', 80));
            foreach (var p in projected)
            {
                Console.WriteLine($"{p.CustomName,-15} | {p.Destination,-15} | {p.Category,-13} | {p.DurationInDay,8} | Rs. {p.Price,9:N2}");
            }
            Console.WriteLine(new string('-', 80));
        }

        // Calculate delegate methods
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;

        // DiscountStrategy methods
        public static double FestivalDiscount(double price) => price * 0.80; // 20% off
        public static double SeasonalDiscount(double price) => price * 0.90; // 10% off
        public static double NoDiscount(double price) => price;

        // 2.1 CalculateFinalPrice: accepts original price and a DiscountStrategy delegate, returns final payable amount
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy) => strategy(originalPrice);

        // New method: ProcessNumbers - uses Func<int,bool> condition to decide which numbers to print
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            if (numbers == null) return;
            foreach (var n in numbers)
            {
                if (condition(n))
                {
                    Console.WriteLine(n);
                }
            }
        }
    }

    internal class Rectangle
    {
        private double _width;
        private double _height;

        // Expression-bodied constructor
        public Rectangle(double width, double height) => (_width, _height) = (width, height);

        // Properties with expression-bodied accessors
        public double Width { get => _width; set => _width = value; }
        public double Height { get => _height; set => _height = value; }

        // Methods converted to expression-bodied members
        public double Area() => Width * Height;

        // Perimeter method, expression-bodied
        public double Perimeter() => 2 * (Width + Height);
    }

    internal class Book
    {
        public string Title { get; }
        public double Price { get; }

        public Book(string title, double price) => (Title, Price) = (title, price);
    }

    internal class Student
    {
        public string Name { get; }
        public Student(string name) => Name = name;
    }

    internal class TourBooking
    {
        public string CustomerName { get; }
        public string Destination { get; }
        public double Price { get; }
        public int DurationInDay { get; }
        public bool IsInternational { get; }

        public TourBooking(string customerName, string destination, double price, int durationInDay, bool isInternational) =>
            (CustomerName, Destination, Price, DurationInDay, IsInternational) = (customerName, destination, price, durationInDay, isInternational);
    }
}
