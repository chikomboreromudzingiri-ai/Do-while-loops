using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Do_while_loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Number of iterations: ");
            int iIterations = int.Parse(Console.ReadLine());

            Console.Write("Number 1: ");
            double dNum1 = double.Parse(Console.ReadLine());
            Console.Write("Number 2: ");
            double dNum2 = double.Parse(Console.ReadLine());

            Console.WriteLine("#\tNum 1\tNum 2\tRatio");

            int iCounter = 1;

            do
            {
                double dRatio = (dNum1 + dNum2) / dNum2;
                double dnumn1 = dNum2;
                double dnumn2 = dNum1 + dNum2;
                Console.WriteLine("\n" + iCounter.ToString().PadLeft(8) + dNum1.ToString("F3").PadLeft(10) + dNum2.ToString("F3").PadLeft(12) + dRatio.ToString("F3").PadLeft(14));
                dNum1 = dnumn1;
                dNum2 = dnumn2;
                iCounter++;
            } while (iCounter <= iIterations);


            while (iCounter <= iIterations)
            {
                double dRatio = (dNum1 + dNum2) / dNum2;
                double dnumn1 = dNum2;
                double dnumn2 = dNum1 + dNum2;
                Console.WriteLine("\n" + iCounter.ToString().PadLeft(8) + dNum1.ToString("F3").PadLeft(10) + dNum2.ToString("F3").PadLeft(12) + dRatio.ToString("F3").PadLeft(14));
                dNum1 = dnumn1;
                dNum2 = dnumn2;
                iCounter++;
            }
            for (int i = 1; i <= iIterations; i++)
            {
                double dRatio = (dNum1 + dNum2) / dNum2;

                double dnumn1 = dNum2;
                double dnumn2 = dNum1 + dNum2;

                Console.WriteLine("\n" + i.ToString().PadLeft(8) + dNum1.ToString("F3").PadLeft(10) + dNum2.ToString("F3").PadLeft(12) + dRatio.ToString("F3").PadLeft(14));

                dNum1 = dnumn1;
                dNum2 = dnumn2;
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
