namespace Event_Program__Math_class__event_time__
{
    internal class Program
    {
        public struct Event
        {
            public DateTime StartDate;
            public DateTime EndDate;

            public Event(DateTime startDate, DateTime endDate)
            {
                StartDate = startDate;
                EndDate = endDate;
            }

            public int DaysFromNowStarting()
            {
                TimeSpan diff = DateTime.Now - StartDate;
                return Math.Abs((int)diff.TotalDays);
            }

            public double GetDuration()
            {
                TimeSpan duration = EndDate - StartDate;
                return duration.TotalDays;
            }
        }

        public static bool IsOverlapping(Event x, Event y)
        {
            return x.StartDate < y.EndDate && y.StartDate < x.EndDate;
        }
    

        static void Main(string[] args)
        {
            Console.WriteLine("Introduceti evenimentul 1 (yyyy-mm-dd):");
            Console.Write("Data de start: ");
            DateTime start1 = DateTime.Parse(Console.ReadLine());
            Console.Write("Data de sfarsit: ");
            DateTime end1 = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Introduceti evenimentul 2 (yyyy-mm-dd):");
            Console.Write("Data de start: ");
            DateTime start2 = DateTime.Parse(Console.ReadLine());
            Console.Write("Data de sfarsit: ");
            DateTime end2 = DateTime.Parse(Console.ReadLine());

            Event event1 = new Event(start1, end1);
            Event event2 = new Event(start2, end2);

            Console.WriteLine();
            Console.WriteLine($"Evenimentul 1 incepe peste {event1.DaysFromNowStarting()} zile.");
            Console.WriteLine($"Evenimentul 1 dureaza {event1.GetDuration()} zile.");

            Console.WriteLine($"Evenimentul 2 incepe peste {event2.DaysFromNowStarting()} zile.");
            Console.WriteLine($"Evenimentul 2 dureaza {event2.GetDuration()} zile.");

            var program = new Program();
            bool overlap = IsOverlapping(event1, event2);

            if (overlap)
                Console.WriteLine("Cele doua evenimente SE SUPRAPUN.");
            else
                Console.WriteLine("Cele doua evenimente NU se suprapun.");

        }
    }
}



