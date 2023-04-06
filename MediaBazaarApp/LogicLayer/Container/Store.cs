using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Store
    {
        int productID;
        string productName;
        int stock;

        public Store(string productName, int stock, int productID)
        {
            this.ProductName = productName;
            this.Stock = stock;
            this.productID = productID;
        }

        public string ProductName { get => productName; set => productName = value; }
        public int Stock { get => stock; set => stock = value; }
        public int ProductID { get => productID; set => productID = value; }

        public override string ToString()
        {
            return $"Name: {ProductName}, Stock: {Stock}";
        }
    }
}
