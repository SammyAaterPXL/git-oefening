using System.Text;
namespace Galactic_Express_Labo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Geef je naam: ");
            string passengername = (Console.ReadLine());
            passengername = passengername.Trim();

            Console.Write("Geef je bestemming: ");
            string destination = Console.ReadLine();
            destination = destination.Trim();

             if (destination.Trim().Length< 3)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("De bestemming moet minstens 3 letters bevatten");
                Console.ReadLine();
                return;
            }
            Console.Write("Geef de vertrekdatum (yyyy-MM-dd): ");
            string departuredatum = Console.ReadLine();
            

            if (!DateTime.TryParse(departuredatum, out DateTime departuredate))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Ongeldige datum");
                Console.ReadLine();
                return;
            }
            Console.Write("Geef het gewicht van je baggage in kg: ");
            double weight = double.Parse(Console.ReadLine());

            Console.WriteLine(" ");
            StringBuilder boardingpass = new StringBuilder();

            boardingpass.AppendLine("=================================================");
            boardingpass.AppendLine("                 GALACTIC EXPRESS");
            boardingpass.AppendLine("                  BOARDING PASS");
            boardingpass.AppendLine("=================================================");

            Console.WriteLine(" ");

            boardingpass.AppendLine($"Reiziger          : {passengername}");
            boardingpass.AppendLine($"Bestemming        : {destination}");

            string code = destination.Substring(0, 3).ToUpper();

            boardingpass.AppendLine("Code              : " +  code);

            boardingpass.AppendLine($"Vertrekdatum      : {departuredatum}");

            boardingpass.AppendLine($"Vertrekdag        : "  +   departuredate.DayOfWeek);


            TimeSpan duration = departuredate - DateTime.Today;
            boardingpass.AppendLine("Dagen tot vertrek : "  + duration.Days);

            boardingpass.AppendLine("");

            Random random = new Random();
            int gate = random.Next(1, 13);

            boardingpass.AppendLine($"Gate              : {gate}");

            int rij = random.Next(1, 31);
            int stoel = random.Next(1, 7);

            boardingpass.AppendLine($"Stoel             : Rij {rij} - Stoel {stoel}");

            int controlecode = random.Next(1000, 10000);
            boardingpass.AppendLine($"Controlecode      : {controlecode}");

            boardingpass.AppendLine(" ");

            boardingpass.AppendLine($"Bagage            : {weight:F2} kg");

            double standardprice = 89.95;
            double cost = weight * 1.75;
            double extra = 0;

            if(duration.Days < 7)
            {
                extra = 12.50;
            }

            double totalprice = Math.Round(standardprice + cost + extra, 2, MidpointRounding.AwayFromZero);
            boardingpass.AppendLine($"Totale prijs      : €{totalprice:F2} ");

            string bookingcode = passengername.Replace(" ", "-");
            boardingpass.AppendLine($"Boekingscode      : {bookingcode}");

            boardingpass.AppendLine(" ");

            boardingpass.AppendLine($"Retourdatum       : {departuredate.AddDays(7):yyyy-MM-dd}");

            boardingpass.AppendLine("=================================================");
            Console.WriteLine(boardingpass.ToString());
        }

    }
}
