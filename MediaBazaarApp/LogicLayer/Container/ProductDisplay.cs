using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class ProductDisplay
    {
        private string productName;
        private int stocks;

        public string ProductName { get => productName; set => productName = value; }
        public int Stocks { get => stocks; set => stocks = value; }

        public ProductDisplay(string productName, int stocks)
        {
            this.ProductName = productName;
            this.Stocks = stocks;
        }
    }
}
