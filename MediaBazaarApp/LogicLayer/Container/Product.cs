using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Product
    {
        int productID;
        string productName;
        int stocks;
        Decimal price;
        string category;

        public Product(int productID, string productName, int stocks, Decimal price, string category)
        {
            this.ProductID = productID;
            this.ProductName = productName;
            this.Stocks = stocks;
            this.Price = price;
            this.Category = category;
        }

        public int ProductID { get => productID; set => productID = value; }
        public string ProductName { get => productName; set => productName = value; }
        public int Stocks { get => stocks; set => stocks = value; }
        public Decimal Price { get => price; set => price = value; }
        public string Category { get => category; set => category = value; }


        public Product()
        {
        }

        public override string ToString()
        {
            return $"ID: {ProductID}, Name: {ProductName}, Stocks: {Stocks}, Price: {Price}, Category: {Category}";
        }
    }
   
}
