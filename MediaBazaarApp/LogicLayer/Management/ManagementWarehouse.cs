using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementWarehouse 
    {
        private IWarehouse _warehouseManagerInterface;

        public ManagementWarehouse(IWarehouse warehouseManagerInterface)
        {
            _warehouseManagerInterface = warehouseManagerInterface;
        }

        public bool createProduct(string productName, int stock, Decimal price, string category)
        {
            if(_warehouseManagerInterface.createProduct(productName, stock, price, category))
            {
                return false;
            }
            return true;
             
        }

        public bool editProduct(Product product/*int productID, string productName, int stock, Decimal price, string category*/)
        {
            if( _warehouseManagerInterface.editProduct(product/*productID, productName, stock, price, category*/))
            {
                return false;
            }
            return true;
        }

        public Product getProduct(int productID)
        {
            Product product = _warehouseManagerInterface.getProduct(productID);
            return product;
        }
        public bool removeProduct(int productID)
        {
            if(_warehouseManagerInterface.removeProduct(productID) != null)
            {
                return false;
            }
            return true;
        }
        public List<Product> GetAllProduct()
        {
            return _warehouseManagerInterface.GetAllProducts();
        }

        public List<ProductDisplay> displayDeliveryProduct()
        {
            return _warehouseManagerInterface.displayDeliveryProduct();
        }

        public bool delivery(string productName, int stock)
        {
            if (_warehouseManagerInterface.delivery(productName, stock))
            {
                return false;
            }
            return true;
        }
    }
}
