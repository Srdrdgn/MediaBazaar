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

        public bool createProduct(string productName, int stocks, Decimal price, string category)
        {
            if(_warehouseManagerInterface.createProduct(productName, stocks, price, category))
            {
                return false;
            }
            return true;
             
        }

        public bool editProduct(string productName, int stocks, Decimal price, string category)
        {
            if( _warehouseManagerInterface.editProduct(productName, stocks, price, category))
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

        //public bool displayDeliveryProduct(string productName, int stocks)
        //{
        //    if(_warehouseManagerInterface.displayDeliveryProduct(productName, stocks))
        //    {
        //        return false;
        //    }
        //    return true;
        //}
        
        //public bool delivery(string productName, int stocks)
        //{
        //    if(_warehouseManagerInterface.delivery(productName, stocks))
        //    {
        //        return false;
        //    }
        //    return true;
        //}
    }
}
