namespace MediaBazaarApp
{
    partial class UC_Stock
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
            this.dtwStocks = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtwStocks)).BeginInit();
            this.SuspendLayout();
            // 
            // dtwStocks
            // 
            this.dtwStocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtwStocks.Location = new System.Drawing.Point(75, 91);
            this.dtwStocks.Name = "dtwStocks";
            this.dtwStocks.RowHeadersWidth = 82;
            this.dtwStocks.RowTemplate.Height = 41;
            this.dtwStocks.Size = new System.Drawing.Size(1534, 626);
            this.dtwStocks.TabIndex = 0;
            this.dtwStocks.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button1.Location = new System.Drawing.Point(599, 767);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(496, 72);
            this.button1.TabIndex = 1;
            this.button1.Text = "Delete Product";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // UC_Stock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dtwStocks);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UC_Stock";
            this.Size = new System.Drawing.Size(1705, 886);
            this.Load += new System.EventHandler(this.UC_Stock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtwStocks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DataGridView dtwStocks;
        private Button button1;
    }
}
