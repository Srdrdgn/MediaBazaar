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
        public bool createProduct( string productName, int stocks, Decimal price, string category);

        public bool editProduct(Product product/*int productID, string productName, int stocks, Decimal price, string category*/);

        public Product getProduct(int productID);

        public bool removeProduct(int productID);

        public List<Product> GetAllProducts();

        public List<ProductDisplay> displayDeliveryProduct();

        public bool delivery(string productName, int stocks);

    }
}
