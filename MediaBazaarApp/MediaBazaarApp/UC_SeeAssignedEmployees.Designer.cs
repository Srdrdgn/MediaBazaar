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
            btnRemove = new Button();
            btnEdit = new Button();
            lBAssignedEmployees = new ListBox();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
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
            // btnEdit
            // 
            btnEdit.Location = new Point(3, 345);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 59);
            label1.Name = "label1";
            label1.Size = new Size(144, 20);
            label1.TabIndex = 8;
            label1.Text = "AssignedEmployees:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(367, 59);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 12;
            // 
            // UC_SeeAssignedEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(lBAssignedEmployees);
            Controls.Add(label1);
            Name = "UC_SeeAssignedEmployees";
            Size = new Size(620, 432);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRemove;
        private Button btnEdit;
        private ListBox lBAssignedEmployees;
        private Label label1;
        private DateTimePicker dateTimePicker1;
    }
}
