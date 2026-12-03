// See https://aka.ms/new-console-template for more information

using AdventOfCode.Common;
using System.Diagnostics;

using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

foreach (Type dayType in typeof(IDay).Assembly.GetTypes()
    .Where(type => type.IsClass && !type.IsAbstract && typeof(IDay).IsAssignableFrom(type)))
{
    services.AddTransient(typeof(IDay), dayType);
}

using var provider = services.BuildServiceProvider();

IEnumerable<IDay> allDays = provider.GetServices<IDay>().ToArray();

List<int> years = new List<int> { 2026 };
List<int> days = new List<int> { 3 };

foreach (int year in years)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"{year}");
    Console.ForegroundColor = ConsoleColor.White;

    foreach (int day in days)
    {
        Console.Write($"Day ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"{day}");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();

        for (int part = 1; part <= 2; part++)
        {
            IDay selectedDay = allDays.FirstOrDefault(d => d.Day == day && d.Year == year && d.Part == part);

            if (selectedDay == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{part}: ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"NOT CREATED");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                continue;
            }

            try
            { 
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{part}: ");
                Console.ForegroundColor = ConsoleColor.White;

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                string value = selectedDay.Execute();
                Console.Write(value);
                stopwatch.Stop();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($" in {stopwatch.Elapsed.TotalMilliseconds}ms");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"NOT CREATED");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        Console.WriteLine();
    }

    Console.WriteLine();
}

Console.WriteLine();