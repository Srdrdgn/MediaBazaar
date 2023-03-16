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

        //public ManagementWarehouse(IWarehouse? productManagerInterface = null)
        //{
        //    DataBaseConnection manager = new();
        //    _warehouseManagerInterface = productManagerInterface ?? new (manager.Conn);
        //}

        //public Product createProduct(Product product)
        //{
        //    return _warehouseManagerInterface.createProduct(product);
        //}



    }
}
