
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_16_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] symptoms = new string[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter symptoms for patient {i + 1}: ");
                symptoms[i] = Console.ReadLine().ToLower();

                if (symptoms[i].Contains("fever") || symptoms[i].Contains("cough"))
                    Console.WriteLine("Assigned to: General Medicine\n");
                else if (symptoms[i].Contains("injury") || symptoms[i].Contains("burn"))
                    Console.WriteLine("Assigned to: Emergency\n");
                else
                    Console.WriteLine("Assigned to: Refer to Specialist\n");
            }
        }
    }
}
