namespace DIYSol_WorkScheduleGenerator
{
    internal class Program
    {
        // DayOfWeek enum
        enum DayOfWeek
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }

        // Shift enum
        enum Shift
        {
            Morning,
            Evening,
            Night,
            Off
        }

        // method to map days to shifts
        static Shift GetShiftForDay(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday:
                case DayOfWeek.Tuesday:
                    return Shift.Morning;

                case DayOfWeek.Wednesday:
                case DayOfWeek.Thursday:
                    return Shift.Evening;

                case DayOfWeek.Friday:
                    return Shift.Night;

                case DayOfWeek.Saturday:
                case DayOfWeek.Sunday:
                    return Shift.Off;

                default:
                    return Shift.Off;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Weekly Work Schedule:\n");

            // Enum.GetValues(typeof(Days)) returns all values of the Days enum
            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                Shift shift = GetShiftForDay(day);
                Console.WriteLine($"{day,-10}: {shift}");
            }

            // challenge: user input
            Console.Write("\nEnter a day of the week (e.g., Monday): ");
            if (Enum.TryParse(Console.ReadLine(), true, out DayOfWeek chosenDay))
            {
                Shift shift = GetShiftForDay(chosenDay);
                Console.WriteLine($"\nOn {chosenDay}, your shift is: {shift}");
            }
            else
            {
                Console.WriteLine("\nInvalid day entered.");
            }
        }
    }
}
