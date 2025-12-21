using System;
using System.Collections.Generic;


namespace PriceLevelGrid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var topPriceLevel = GetUserInput("Введите верхний уровень цены: ");
            var bottomPriceLevel = GetUserInput("Введите нижний уровень цены: ");
            var priceStep = GetUserInput("Введите шаг цены: ");
            var levels = BuildPriceLevels(topPriceLevel, bottomPriceLevel, priceStep);
            PrintPriceLevels(levels);
        }

        static List<PriceLevel> BuildPriceLevels(decimal topLevel, decimal bottomLevel, decimal step)
        {
            var levels = new List<PriceLevel>();
            while (topLevel >= bottomLevel)
            {
                var level = new PriceLevel(topLevel);
                levels.Add(level);
                topLevel -= step;
            }

            return levels;
        }

        static void PrintPriceLevels(List<PriceLevel> levels) 
        {
            Console.WriteLine("\nКоличество уровней: {0}", levels.Count);
            for (var i = 0; i < levels.Count; i++)
            {
                Console.WriteLine("Price level {0}: {1}", i + 1, levels[i].Price);
            }
        }

        static decimal GetUserInput(string msg)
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
