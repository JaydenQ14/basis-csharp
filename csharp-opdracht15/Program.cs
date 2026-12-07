using System.Threading.Channels;

namespace csharp_opdracht15
{
    internal class Program
    {
        public static int Optellen(int number1, int number2)
        {
            return number1 + number2;


        }
        static void Main(string[] args)
        {
            Console.WriteLine("kies 2 getallen");
            int number1 = int.Parse(Console.ReadLine());
            int number2 = int.Parse(Console.ReadLine());
            int optellen = Optellen(number1, number2);
            Console.WriteLine($"het antwoord is: {optellen}");
        }
           
        

    }
    }
