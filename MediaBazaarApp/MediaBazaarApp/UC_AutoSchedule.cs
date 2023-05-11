using DataLayer;
using LogicLayer;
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
    public partial class UC_AutoSchedule : UserControl
    {
        IShiftAssigning _shiftAssigning = new DALShiftAssigning();
        ManagementShift shiftManager;
        IEmployeeDAL _employee = new DALEmployeeAdministration();
        
        public UC_AutoSchedule()
        {
            InitializeComponent();
            shiftManager = new ManagementShift(_shiftAssigning, _employee);

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            //Employee employee = new Employee();
            //string date = DTPdate.Text;
            //bool morning = true;
            //bool afternoon = false;
            //bool evening = false;


            //shiftManager.AutoSchedule(date, morning, afternoon, evening);
            //MessageBox.Show("5 least working employee has assigned to their new shifts successfully !");

        }
    }
}
