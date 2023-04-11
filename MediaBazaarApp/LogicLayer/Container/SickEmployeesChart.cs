using ChartDirector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class SickEmployeesChart
    {
        private double[] data;

        public string getName() { return "Sick Employees"; }
        
        public string[] labels
        {
            get;
            set;
        }

        public double[] Data
        {
            get
            {
                if (data is null && labels is not null)
                {
                    data = new double[labels.Length];
                }
                return data;
            }
            set
            {
                data = value;
            }
        }

        public void createChart(WinChartViewer viewer)
        {
            XYChart c = new XYChart(500, 450);

            c.setPlotArea(45, 40, 380, 260, 0xffffff, 0xffffff, 0xaaaaaa);


            c.addTitle("Sick Employees");

            c.yAxis().setTitle("Amount of sick employees");

            c.addBarLayer(data, 0x00ff00).set3D();
            c.xAxis().setLabels(labels);

            c.setBackground(Chart.Transparent);

            BarLayer layer = c.addBarLayer2(Chart.Side);
            layer.addDataSet(Data, 0x4aacc5);
            layer.setAggregateLabelFormat("{value}");

            viewer.Chart = c;
            viewer.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}: {value} MBytes'");
        }
    }
}
