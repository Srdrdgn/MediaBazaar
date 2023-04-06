namespace MediaBazaarApp
{
    partial class UC_RequestWarehouse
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
            this.lbRequestsWarehouse = new System.Windows.Forms.ListBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSent = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbRequestsWarehouse
            // 
            this.lbRequestsWarehouse.FormattingEnabled = true;
            this.lbRequestsWarehouse.ItemHeight = 32;
            this.lbRequestsWarehouse.Location = new System.Drawing.Point(114, 128);
            this.lbRequestsWarehouse.Name = "lbRequestsWarehouse";
            this.lbRequestsWarehouse.Size = new System.Drawing.Size(1203, 356);
            this.lbRequestsWarehouse.TabIndex = 0;
            this.lbRequestsWarehouse.SelectedIndexChanged += new System.EventHandler(this.lbRequestsWarehouse_SelectedIndexChanged);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(875, 553);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(239, 79);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(489, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "REQUESTS FROM STORE";
            // 
            // btnSent
            // 
            this.btnSent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnSent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSent.ForeColor = System.Drawing.Color.White;
            this.btnSent.Location = new System.Drawing.Point(307, 553);
            this.btnSent.Name = "btnSent";
            this.btnSent.Size = new System.Drawing.Size(239, 79);
            this.btnSent.TabIndex = 3;
            this.btnSent.Text = "Mark as Sent";
            this.btnSent.UseVisualStyleBackColor = false;
            this.btnSent.Click += new System.EventHandler(this.btnSent_Click);
            // 
            // UC_RequestWarehouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.btnSent);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.lbRequestsWarehouse);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UC_RequestWarehouse";
            this.Size = new System.Drawing.Size(1465, 703);
            this.Load += new System.EventHandler(this.UC_RequestWarehouse_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListBox lbRequestsWarehouse;
        private Button btnRemove;
        private Label label1;
        private Button btnSent;
    }
}
