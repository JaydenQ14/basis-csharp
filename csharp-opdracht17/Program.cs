namespace csharp_opdracht17
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("voer een getal in: ");

            try
            {
                int user_choice = int.Parse(Console.ReadLine());
                Console.Clear();

                int[] user_array = new int[user_choice];

                for (int i = 0; i < user_choice; i++)
                {
                    user_array[i] = i + 1;
                    Console.WriteLine(user_array[i]);
                }

            }
            catch (FormatException)
            {
                Console.WriteLine("ongeldig getal.");

            }
            catch (OverflowException)
            {
                Console.WriteLine("getal is te groot.");
            }
        }
    }
}