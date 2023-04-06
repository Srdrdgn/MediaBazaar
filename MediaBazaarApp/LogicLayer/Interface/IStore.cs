using LogicLayer.Container;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface IStore
    {
        public bool SendRequest(string productName, int stock);

        public List<Store> GetAllRequests();

        public bool RemoveRequest(int productID);
    }
}
