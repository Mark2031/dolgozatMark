using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgozatMark
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] tomb = new int[10];

            int negativ = 0;
            int pozitiv = 0;
            int nulla = 0;


            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(-50, 51);
            }


            Console.WriteLine("A tömböm elemei:");
            foreach (int szam in tomb)
            {
                Console.Write(szam + " ");
                if (szam < 0)
                {
                    negativ++;
                }
                else
                if (szam > 0)
                {
                    pozitiv++;
                }
                else
                {
                    nulla++;
                }
            }

            Console.WriteLine("\nNegatív számok összge: " + negativ);
            Console.WriteLine("Pozitív számok összege: " + pozitiv);
            Console.WriteLine("Nulla tehát nulla: " + nulla);

            Console.ReadKey();
        }
    }
}
