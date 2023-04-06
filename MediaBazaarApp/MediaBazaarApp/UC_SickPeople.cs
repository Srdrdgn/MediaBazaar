using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class UC_SickPeople : UserControl
    {
        ISickEmployeeDAL iSickEmployeeDAL = new SickEmployeeDAL();
        ManagerSickEmployee managerSick;

        public UC_SickPeople()
        {
            InitializeComponent();
            managerSick = new ManagerSickEmployee(iSickEmployeeDAL);
            lBSickPeople.DataSource = managerSick.ViewAllSickEmployees();
        }

    }
}
