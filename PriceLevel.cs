using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceLevelGrid
{
    internal class PriceLevel
    {
        public PriceLevel(decimal price) 
        {
            this.Price = price;
        }

        /// <summary>
        /// Цена уровня
        /// </summary>
        public decimal Price;

        /// <summary>
        /// Размер позиции
        /// </summary>
        public decimal Lot;

        /// <summary>
        /// Открытый объем на уровне
        /// </summary>
        public decimal Volume;


    }
}
