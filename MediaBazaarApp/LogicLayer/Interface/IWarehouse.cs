using LogicLayer.Container;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface IWarehouse
    {
        public bool createProduct(int productID,string productName,int quantity, int price, string category);
        public bool editProduct(int productID, string productName, int quantity, int price, string category);
        public Product getProduct(int productID);
        public bool removeProduct(int productID);
        public List<Product> GetAllProducts();

    }
}
