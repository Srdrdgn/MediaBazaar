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
        private int stock;

        public string ProductName { get => productName; set => productName = value; }
        public int Stock { get => stock; set => stock = value; }

        public ProductDisplay(string productName, int stock)
        {
            this.ProductName = productName;
            this.Stock = stock;
        }
    }
}
