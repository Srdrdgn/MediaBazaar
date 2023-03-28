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
        int stock;
        Decimal price;
        string category;

        public Product(int productID, string productName, int stock, Decimal price, string category)
        {
            this.ProductID = productID;
            this.ProductName = productName;
            this.Stock = stock;
            this.Price = price;
            this.Category = category;
        }

        public int ProductID { get => productID; set => productID = value; }
        public string ProductName { get => productName; set => productName = value; }
        public int Stock { get => stock; set => stock = value; }
        public Decimal Price { get => price; set => price = value; }
        public string Category { get => category; set => category = value; }


        public Product()
        {
        }

        public override string ToString()
        {
            return $"ID: {ProductID}, Name: {ProductName}, Stock: {Stock}, Price: {Price}, Category: {Category}";
        }
    }
   
}
