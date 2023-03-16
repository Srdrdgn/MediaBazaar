namespace MediaBazaarApp
{
    partial class UC_Delivery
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
            this.dgwDelivery = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.txtStockAmountDelivery = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgwDelivery)).BeginInit();
            this.SuspendLayout();
            // 
            // dgwDelivery
            // 
            this.dgwDelivery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwDelivery.Location = new System.Drawing.Point(96, 82);
            this.dgwDelivery.Name = "dgwDelivery";
            this.dgwDelivery.RowHeadersWidth = 82;
            this.dgwDelivery.RowTemplate.Height = 41;
            this.dgwDelivery.Size = new System.Drawing.Size(995, 466);
            this.dgwDelivery.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(872, 610);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(284, 96);
            this.button1.TabIndex = 1;
            this.button1.Text = "Send to the Store";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtStockAmountDelivery
            // 
            this.txtStockAmountDelivery.Location = new System.Drawing.Point(433, 639);
            this.txtStockAmountDelivery.Name = "txtStockAmountDelivery";
            this.txtStockAmountDelivery.Size = new System.Drawing.Size(344, 39);
            this.txtStockAmountDelivery.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(114, 636);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 39);
            this.label1.TabIndex = 3;
            this.label1.Text = "Stock Amount :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // UC_Delivery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtStockAmountDelivery);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgwDelivery);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UC_Delivery";
            this.Size = new System.Drawing.Size(1249, 785);
            this.Load += new System.EventHandler(this.UC_Delivery_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwDelivery)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView dgwDelivery;
        private Button button1;
        private TextBox txtStockAmountDelivery;
        private Label label1;
    }
}
