using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Utils
{
    public class InputReader
    {
        public double ReadPositiveDouble(string message, double min = 0.0001, double max = double.MaxValue)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double value))
                {
                    if (value >= min && value <= max)
                        return value;

                    Console.WriteLine($"Ошибка! Значение должно быть от {min} до {max}.\n");
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число.\n");
                }
            }
        }

        public int ReadPositiveInt(string message, int min = 1, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    if (value >= min && value <= max)
                        return value;

                    Console.WriteLine($"Ошибка! Значение должно быть от {min} до {max}.\n");
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите целое число.\n");
                }
            }
        }

        public string ReadString(string message)
        {
            Console.Write(message);
            return Console.ReadLine()?.Trim();
        }
    }
}
