namespace MediaBazaarApp
{
    partial class UC_SeeAssignedEmployees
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
            label1 = new Label();
            lBAssignedEmployees = new ListBox();
            btnEdit = new Button();
            btnRemove = new Button();
            dtFilterCalendar = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(3, 85);
            label1.Name = "label1";
            label1.Size = new Size(155, 31);
            label1.TabIndex = 13;
            label1.Text = "Assigned Employees:";
            // 
            // lBAssignedEmployees
            // 
            lBAssignedEmployees.FormattingEnabled = true;
            lBAssignedEmployees.ItemHeight = 20;
            lBAssignedEmployees.Location = new Point(3, 119);
            lBAssignedEmployees.Name = "lBAssignedEmployees";
            lBAssignedEmployees.Size = new Size(614, 204);
            lBAssignedEmployees.TabIndex = 9;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(3, 345);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(523, 345);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 11;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // dtFilterCalendar
            // 
            dtFilterCalendar.Location = new Point(367, 59);
            dtFilterCalendar.Name = "dtFilterCalendar";
            dtFilterCalendar.Size = new Size(250, 27);
            dtFilterCalendar.TabIndex = 12;
            dtFilterCalendar.ValueChanged += dtFilterCalendar_ValueChanged;
            // 
            // UC_SeeAssignedEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            Controls.Add(dtFilterCalendar);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(lBAssignedEmployees);
            Controls.Add(label1);
            Name = "UC_SeeAssignedEmployees";
            Size = new Size(619, 432);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private ListBox lBAssignedEmployees;
        private Button btnEdit;
        private Button btnRemove;
        private DateTimePicker dtFilterCalendar;
    }
}
