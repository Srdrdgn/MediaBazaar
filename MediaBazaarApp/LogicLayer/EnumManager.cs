using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Business
{
    public class EnumManager
    {
        public EnumTypeOfUser userType(string type)
        {
            EnumTypeOfUser setType = EnumTypeOfUser.EMPLOYEE;

            switch (type)
            {
                case "EMPLOYEE":
                    setType = EnumTypeOfUser.EMPLOYEE;
                    break;
                case "HR":
                    setType = EnumTypeOfUser.HR;
                    break;
                case "STOREMANAGER":
                    setType = EnumTypeOfUser.STOREMANAGER;
                    break;
                case "WAREHOUSEMANAGER":
                    setType = EnumTypeOfUser.WAREHOUSEMANAGER;
                    break;
                case "ADMIN":
                    setType = EnumTypeOfUser.ADMIN;
                    break;

            }
            return setType;
        }
    }
}
