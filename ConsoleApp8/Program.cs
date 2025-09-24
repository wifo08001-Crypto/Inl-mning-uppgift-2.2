using System;
namespace inlämning_2._2
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hur langt hoppade Elin i meter?");
            int Elin = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur langt hoppade Alma i meter?");
            int Alma = int.Parse(Console.ReadLine());
            int differens = Elin - Alma;
            Console.WriteLine($"elin hoppade {differens} meter längre än alma");
        }
    }
}d