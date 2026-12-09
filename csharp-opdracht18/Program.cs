namespace csharp_opdracht18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            foreach (Klant k in Klant.Initialiseer())
            {
                Console.WriteLine($"{k.printklant()}");
            }
        }
    }
}
