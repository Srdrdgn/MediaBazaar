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


        public bool createProduct(string productName, int quantity, Decimal price, string category)
        {
            if(_warehouseManagerInterface.createProduct(productName, quantity, price, category));
            {
                return false;
            }
            return true;
             
        }

        public bool editProduct(string productName, int quantity, Decimal price, string category)
        {
            if( _warehouseManagerInterface.editProduct(productName, quantity, price, category))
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
            List<Product> product = _warehouseManagerInterface.GetAllProducts();
            return product;
        }


    }
}
