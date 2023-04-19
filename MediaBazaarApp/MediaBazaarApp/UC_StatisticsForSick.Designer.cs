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
            this.winChartSickEmployees = new ChartDirector.WinChartViewer();
            this.groupBoxChart = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.winChartSickEmployees)).BeginInit();
            this.groupBoxChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // winChartSickEmployees
            // 
            this.winChartSickEmployees.Location = new System.Drawing.Point(41, 32);
            this.winChartSickEmployees.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.winChartSickEmployees.Name = "winChartSickEmployees";
            this.winChartSickEmployees.Size = new System.Drawing.Size(815, 394);
            this.winChartSickEmployees.TabIndex = 0;
            this.winChartSickEmployees.TabStop = false;
            // 
            // groupBoxChart
            // 
            this.groupBoxChart.Controls.Add(this.winChartSickEmployees);
            this.groupBoxChart.Location = new System.Drawing.Point(3, 2);
            this.groupBoxChart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxChart.Name = "groupBoxChart";
            this.groupBoxChart.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxChart.Size = new System.Drawing.Size(889, 466);
            this.groupBoxChart.TabIndex = 1;
            this.groupBoxChart.TabStop = false;
            this.groupBoxChart.Text = "groupBoxChart";
            // 
            // UC_StatisticsForSick
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.groupBoxChart);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UC_StatisticsForSick";
            this.Size = new System.Drawing.Size(913, 480);
            ((System.ComponentModel.ISupportInitialize)(this.winChartSickEmployees)).EndInit();
            this.groupBoxChart.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ChartDirector.WinChartViewer winChartSickEmployees;
        private GroupBox groupBoxChart;
    }
}
