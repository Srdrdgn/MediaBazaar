namespace MediaBazaarApp
{
    partial class UC_RequestStore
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
            this.lbxCart = new System.Windows.Forms.ListBox();
            this.tbQuantity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbxProducts = new System.Windows.Forms.ListBox();
            this.btnAddtoLB = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnClearLb = new System.Windows.Forms.Button();
            this.btnRequest = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbxCart
            // 
            this.lbxCart.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbxCart.FormattingEnabled = true;
            this.lbxCart.ItemHeight = 45;
            this.lbxCart.Location = new System.Drawing.Point(42, 52);
            this.lbxCart.Name = "lbxCart";
            this.lbxCart.Size = new System.Drawing.Size(511, 184);
            this.lbxCart.TabIndex = 0;
            // 
            // tbQuantity
            // 
            this.tbQuantity.Font = new System.Drawing.Font("Franklin Gothic Demi", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tbQuantity.Location = new System.Drawing.Point(188, 347);
            this.tbQuantity.Name = "tbQuantity";
            this.tbQuantity.Size = new System.Drawing.Size(235, 41);
            this.tbQuantity.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Demi", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(38, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 38);
            this.label1.TabIndex = 3;
            this.label1.Text = "Product";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Demi", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(38, 352);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 38);
            this.label2.TabIndex = 4;
            this.label2.Text = "Quantity";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbxProducts);
            this.groupBox1.Controls.Add(this.btnAddtoLB);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.tbQuantity);
            this.groupBox1.Font = new System.Drawing.Font("Franklin Gothic Demi", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBox1.Location = new System.Drawing.Point(146, 108);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(484, 540);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Product";
            // 
            // lbxProducts
            // 
            this.lbxProducts.FormattingEnabled = true;
            this.lbxProducts.ItemHeight = 43;
            this.lbxProducts.Location = new System.Drawing.Point(188, 74);
            this.lbxProducts.Name = "lbxProducts";
            this.lbxProducts.Size = new System.Drawing.Size(235, 176);
            this.lbxProducts.TabIndex = 6;
            // 
            // btnAddtoLB
            // 
            this.btnAddtoLB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnAddtoLB.Font = new System.Drawing.Font("Franklin Gothic Demi", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAddtoLB.ForeColor = System.Drawing.Color.White;
            this.btnAddtoLB.Location = new System.Drawing.Point(168, 438);
            this.btnAddtoLB.Name = "btnAddtoLB";
            this.btnAddtoLB.Size = new System.Drawing.Size(146, 44);
            this.btnAddtoLB.TabIndex = 5;
            this.btnAddtoLB.Text = "Add";
            this.btnAddtoLB.UseVisualStyleBackColor = false;
            this.btnAddtoLB.Click += new System.EventHandler(this.btnAddtoLB_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnClearLb);
            this.groupBox2.Controls.Add(this.lbxCart);
            this.groupBox2.Font = new System.Drawing.Font("Franklin Gothic Demi", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBox2.Location = new System.Drawing.Point(887, 108);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(595, 422);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cart";
            // 
            // btnClearLb
            // 
            this.btnClearLb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnClearLb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLb.Font = new System.Drawing.Font("Franklin Gothic Demi", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnClearLb.ForeColor = System.Drawing.Color.White;
            this.btnClearLb.Location = new System.Drawing.Point(222, 352);
            this.btnClearLb.Name = "btnClearLb";
            this.btnClearLb.Size = new System.Drawing.Size(146, 44);
            this.btnClearLb.TabIndex = 1;
            this.btnClearLb.Text = "Clear";
            this.btnClearLb.UseVisualStyleBackColor = false;
            this.btnClearLb.Click += new System.EventHandler(this.btnClearLb_Click);
            // 
            // btnRequest
            // 
            this.btnRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnRequest.Font = new System.Drawing.Font("Franklin Gothic Demi", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRequest.ForeColor = System.Drawing.Color.White;
            this.btnRequest.Location = new System.Drawing.Point(588, 744);
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Size = new System.Drawing.Size(343, 76);
            this.btnRequest.TabIndex = 7;
            this.btnRequest.Text = "Request";
            this.btnRequest.UseVisualStyleBackColor = false;
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // 
            // UC_RequestStore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.btnRequest);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "UC_RequestStore";
            this.Size = new System.Drawing.Size(1706, 886);
            this.Load += new System.EventHandler(this.UC_RequestStore_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ListBox lbxCart;
        private TextBox tbQuantity;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnAddtoLB;
        private GroupBox groupBox2;
        private Button btnClearLb;
        private Button btnRequest;
        private ListBox lbxProducts;
    }
}
