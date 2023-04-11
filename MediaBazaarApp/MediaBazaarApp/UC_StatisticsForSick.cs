using Syncfusion.Windows.Forms.Chart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogicLayer.Interface;
using DataLayer;
using LogicLayer.Management;
using System.Globalization;
using LogicLayer.Container;
using LogicLayer;

namespace MediaBazaarApp
{
    public partial class UC_StatisticsForSick : UserControl
    {
        ISickEmployeeDAL sickEmployeeDAL = new SickEmployeeDAL();
        ManagerSickEmployee managerSick;
        private SickEmployeesChart sickEmployeesChart;

        public UC_StatisticsForSick()
        {
            InitializeComponent();
            managerSick = new(sickEmployeeDAL);
            FillChartSickEmployees();
        }

        public void FillChartSickEmployees()
        {
            sickEmployeesChart = new SickEmployeesChart();
            sickEmployeesChart.createChart(winChartSickEmployees);
            RefreshAmountDepChart();
        }

        private void RefreshAmountDepChart()
        {
            string[] sickemployees = managerSick.GetAllSickDates().ToArray();
            sickEmployeesChart.labels = sickemployees;

            for (int i = 0; i < sickemployees.Length; i++)
            {
                sickEmployeesChart.Data[i] = managerSick.GetNumEmployeesPerDate(sickemployees[i]);
            }
            sickEmployeesChart.createChart(winChartSickEmployees);
            groupBoxChart.Text = sickEmployeesChart.getName();
        }
    }
}
