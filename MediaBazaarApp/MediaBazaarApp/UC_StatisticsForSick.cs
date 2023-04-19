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
            DateTime[] sickDates = managerSick.GetAllSickDates().ToArray();
            DateTime[] distinctDates = GetMonths();

            string[] monthNames = new string[distinctDates.Length];
            for (int i = 0; i < distinctDates.Length; i++)
            {
                monthNames[i] = distinctDates[i].ToString("MMMM");
            }
            sickEmployeesChart.labels = monthNames;

            double[] numEmployeesSick = new double[distinctDates.Length];
            foreach (DateTime sickDate in sickDates)
            {
                DateTime monthYear = new DateTime(sickDate.Year, sickDate.Month, 1);
                int index = Array.IndexOf(distinctDates, monthYear);
                numEmployeesSick[index]++;
            }
            sickEmployeesChart.Data = numEmployeesSick;

            sickEmployeesChart.createChart(winChartSickEmployees);
            groupBoxChart.Text = sickEmployeesChart.getName();
        }

        private DateTime[] GetMonths()
        {
            List<DateTime> distinctDates = new List<DateTime>();
            for (int i = 1; i <= 12; i++)
            {
                DateTime monthYear = new DateTime(DateTime.Now.Year, i, 1);
                distinctDates.Add(monthYear);
            }

            return distinctDates.ToArray();
        }


    }
}
