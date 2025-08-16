using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_25
{
    internal class Program
    {    
        class ParkingSession
        {
            public DateTime Entry { get; private set; }
            public DateTime Exit { get; private set; }

            public ParkingSession(string entry, string exit)
            {
                Entry = DateTime.Parse(entry);
                Exit = DateTime.Parse(exit);

                if (Exit < Entry)
                {
                    Console.WriteLine("Error: Exit time is before entry time!");
                    throw new Exception("Invalid times");
                }
            }

            public int Hours()
            {
                // Round up partial hours
                return (int)Math.Ceiling((Exit - Entry).TotalHours);
            }

            public double Hourly(double rate) => Hours() * rate;
            public double Flat(double rate) => rate;
            public double Progressive(double firstHour, double nextHour)
            {
                int h = Hours();
                if (h <= 1) return firstHour;
                return firstHour + (h - 1) * nextHour;
            }

            public string BestPlan(double hourlyRate, double flatRate, double firstHour, double nextHour)
            {
                double h = Hourly(hourlyRate);
                double f = Flat(flatRate);
                double p = Progressive(firstHour, nextHour);

                double min = h;
                string plan = "Hourly";

                if (f < min) { min = f; plan = "Flat"; }
                if (p < min) { min = p; plan = "Progressive"; }

                return plan + " ($" + min + ")";
            }
        }

        static void Main()
        {
            Console.WriteLine("Enter entry time (yyyy-MM-dd HH:mm):");
            string entry = Console.ReadLine();
            Console.WriteLine("Enter exit time (yyyy-MM-dd HH:mm):");
            string exit = Console.ReadLine();

            ParkingSession session;
            try
            {
                session = new ParkingSession(entry, exit);
            }
            catch { return; }

            double hourlyRate = 5.0, flatRate = 20.0, firstHour = 6.0, nextHour = 4.0;

            Console.WriteLine("\nHours parked: " + session.Hours());
            Console.WriteLine("Hourly fee: $" + session.Hourly(hourlyRate));
            Console.WriteLine("Flat fee: $" + session.Flat(flatRate));
            Console.WriteLine("Progressive fee: $" + session.Progressive(firstHour, nextHour));
            Console.WriteLine("Best Plan: " + session.BestPlan(hourlyRate, flatRate, firstHour, nextHour));
        }
    }
}

        