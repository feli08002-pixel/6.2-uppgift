using System;

namespace _6._2_uppgift
{
    class Program
    {
        static void störst(int tal1, int tal2)
            {
            if (tal1 > tal2)
            {
                Console.WriteLine(tal1 + " är störst");
            }
            else
            {
                Console.WriteLine(tal2 + " är störst");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ange två tal:");
            int tal1  = int.Parse(Console.ReadLine());
            int tal2 = int.Parse(Console.ReadLine());
            störst(tal1, tal2);

        }
    }
}
