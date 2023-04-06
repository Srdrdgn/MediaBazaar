using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementStore
    {
        private IStore _storeManagementInterface;

        public ManagementStore(IStore storeManagementInterface)
        {
            _storeManagementInterface = storeManagementInterface;
        }

        public bool SendRequest(string productName, int stock)
        {
            if(_storeManagementInterface.SendRequest(productName, stock))
            {
                return false;
            }
            return true;
        }

        public List<Store> GetAllRequests()
        {
            return _storeManagementInterface.GetAllRequests();
        }
        public bool RemoveRequest(int productID)
        {
            if(_storeManagementInterface.RemoveRequest(productID))
            {
                return false;
            }
            return true;
        }
    }
}
