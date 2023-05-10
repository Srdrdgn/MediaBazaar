namespace MediaBazaarApp
{
    partial class UC_AbsentRequest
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
            this.btnReject = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.dgvAbsenceRequests = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbsenceRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnReject.FlatAppearance.BorderSize = 0;
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(780, 329);
            this.btnReject.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(121, 35);
            this.btnReject.TabIndex = 223;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnAccept
            // 
            this.btnAccept.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.btnAccept.FlatAppearance.BorderSize = 0;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(294, 329);
            this.btnAccept.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(121, 35);
            this.btnAccept.TabIndex = 222;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = false;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // dgvAbsenceRequests
            // 
            this.dgvAbsenceRequests.AllowUserToAddRows = false;
            this.dgvAbsenceRequests.AllowUserToDeleteRows = false;
            this.dgvAbsenceRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvAbsenceRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAbsenceRequests.Location = new System.Drawing.Point(199, 58);
            this.dgvAbsenceRequests.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAbsenceRequests.Name = "dgvAbsenceRequests";
            this.dgvAbsenceRequests.ReadOnly = true;
            this.dgvAbsenceRequests.RowHeadersWidth = 51;
            this.dgvAbsenceRequests.RowTemplate.Height = 29;
            this.dgvAbsenceRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAbsenceRequests.Size = new System.Drawing.Size(850, 233);
            this.dgvAbsenceRequests.TabIndex = 224;
            // 
            // UC_AbsentRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.dgvAbsenceRequests);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnAccept);
            this.Name = "UC_AbsentRequest";
            this.Size = new System.Drawing.Size(1170, 422);
            this.Load += new System.EventHandler(this.UC_AbsentRequest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbsenceRequests)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Button btnReject;
        private Button btnAccept;
        private DataGridView dgvAbsenceRequests;
    }
}
