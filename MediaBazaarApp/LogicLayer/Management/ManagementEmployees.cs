using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementEmployees
    {
        private IEmployee IEmployee;

        public ManagementEmployees(IEmployee _iEemployee) 
        {
            IEmployee = _iEemployee;
        }

        public List<Employee> ListEmployees()
        {
            try
            {
                return IEmployee.seeAllEmployees();
            }
            catch(Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
