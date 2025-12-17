using System;
using System.Collections.Generic;


namespace PriceLevelGrid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var topPriceLevel = UserInput("Введите верхний уровень цены: ");
            var bottomPriceLevel = UserInput("Введите нижний уровень цены: ");
            var priceStep = UserInput("Введите шаг цены: ");

            var levels = new List<decimal>();
            while (topPriceLevel >= bottomPriceLevel)
            {
                levels.Add(topPriceLevel);
                topPriceLevel -= priceStep;
            }

            Console.WriteLine("\nКоличество уровней: {0}", levels.Count);
            for (var i = 0; i < levels.Count; i++)
            {
                Console.WriteLine("Price level {0}: {1}", i+1, levels[i]);
            }
        }

        static decimal UserInput(string msg) 
        {
            while (true)
            {
                Console.Write(msg);
                var input = Console.ReadLine();
                try
                {
                    return decimal.Parse(input);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Ошибка: {0}", e.Message);
                    continue;
                }
            }
        }

    }
}
