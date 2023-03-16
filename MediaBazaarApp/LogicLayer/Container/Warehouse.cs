using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Warehouse
    {
        int stockAmount;

        public Warehouse(int stockAmount)
        {
            this.StockAmount = stockAmount;
        }

        public int StockAmount { get => stockAmount; set => stockAmount = value; }
    }
}
