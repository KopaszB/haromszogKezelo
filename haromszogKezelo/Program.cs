using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace haromszogKezelo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kérem a háromszög oldalait:");
            Console.Write("a =  ");
            int.TryParse(Console.ReadLine(), out int a);

            Console.Write("b =  ");
            int.TryParse(Console.ReadLine(), out int b);

            Console.Write("c =  ");
            int.TryParse(Console.ReadLine(), out int c);

            Haromszog ujHaromszog = new Haromszog(a,b,c);

            if (ujHaromszog.haromszogE()==true)
            {
                Console.WriteLine($"A háromszög területe: {ujHaromszog.Terulet():f2}");
                Console.WriteLine($"A háromszög kerülete: {ujHaromszog.Kerulet()}");
                Console.WriteLine($"{ujHaromszog.haromszogTipusa()}");
            }
            else
            {
                Console.WriteLine("Ezekkel az oldalakkal nem szerkeszthető háromszög!");
            }
            

            Console.ReadKey();
        }
    }
}
