namespace MediaBazaarApp
{
    partial class UC_StatisticsForSick
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            winChartSickEmployees = new ChartDirector.WinChartViewer();
            groupBoxChart = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)winChartSickEmployees).BeginInit();
            groupBoxChart.SuspendLayout();
            SuspendLayout();
            // 
            // winChartSickEmployees
            // 
            winChartSickEmployees.Location = new Point(47, 42);
            winChartSickEmployees.Name = "winChartSickEmployees";
            winChartSickEmployees.Size = new Size(470, 304);
            winChartSickEmployees.TabIndex = 0;
            winChartSickEmployees.TabStop = false;
            // 
            // groupBoxChart
            // 
            groupBoxChart.Controls.Add(winChartSickEmployees);
            groupBoxChart.Location = new Point(3, 3);
            groupBoxChart.Name = "groupBoxChart";
            groupBoxChart.Size = new Size(591, 403);
            groupBoxChart.TabIndex = 1;
            groupBoxChart.TabStop = false;
            groupBoxChart.Text = "groupBoxChart";
            // 
            // UC_StatisticsForSick
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            Controls.Add(groupBoxChart);
            Name = "UC_StatisticsForSick";
            Size = new Size(620, 432);
            ((System.ComponentModel.ISupportInitialize)winChartSickEmployees).EndInit();
            groupBoxChart.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ChartDirector.WinChartViewer winChartSickEmployees;
        private GroupBox groupBoxChart;
    }
}
