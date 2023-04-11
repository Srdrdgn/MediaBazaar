namespace MediaBazaarApp
{
    partial class ShiftScheduling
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnSickPeople = new Button();
            btnSSbackToForm = new Button();
            btnAssignedEmployees = new Button();
            btnAssign = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panelDesktopSS = new Panel();
            btnStatisticsSick = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(btnStatisticsSick);
            panel1.Controls.Add(btnSickPeople);
            panel1.Controls.Add(btnSSbackToForm);
            panel1.Controls.Add(btnAssignedEmployees);
            panel1.Controls.Add(btnAssign);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(158, 474);
            panel1.TabIndex = 0;
            // 
            // btnSickPeople
            // 
            btnSickPeople.Cursor = Cursors.Hand;
            btnSickPeople.FlatAppearance.BorderSize = 0;
            btnSickPeople.FlatStyle = FlatStyle.Flat;
            btnSickPeople.Font = new Font("Franklin Gothic Demi", 13F, FontStyle.Regular, GraphicsUnit.Point);
            btnSickPeople.ForeColor = Color.White;
            btnSickPeople.Location = new Point(0, 214);
            btnSickPeople.Margin = new Padding(2);
            btnSickPeople.Name = "btnSickPeople";
            btnSickPeople.Size = new Size(153, 76);
            btnSickPeople.TabIndex = 9;
            btnSickPeople.Text = "Sick People";
            btnSickPeople.UseVisualStyleBackColor = true;
            btnSickPeople.Click += btnSickPeople_Click;
            // 
            // btnSSbackToForm
            // 
            btnSSbackToForm.FlatAppearance.BorderSize = 0;
            btnSSbackToForm.FlatStyle = FlatStyle.Flat;
            btnSSbackToForm.Font = new Font("Franklin Gothic Demi", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnSSbackToForm.ForeColor = Color.White;
            btnSSbackToForm.Location = new Point(10, 437);
            btnSSbackToForm.Margin = new Padding(2);
            btnSSbackToForm.Name = "btnSSbackToForm";
            btnSSbackToForm.Size = new Size(90, 27);
            btnSSbackToForm.TabIndex = 8;
            btnSSbackToForm.Text = "Back";
            btnSSbackToForm.UseVisualStyleBackColor = true;
            btnSSbackToForm.Click += btnSSbackToForm_Click;
            // 
            // btnAssignedEmployees
            // 
            btnAssignedEmployees.Cursor = Cursors.Hand;
            btnAssignedEmployees.FlatAppearance.BorderSize = 0;
            btnAssignedEmployees.FlatStyle = FlatStyle.Flat;
            btnAssignedEmployees.Font = new Font("Franklin Gothic Demi", 13F, FontStyle.Regular, GraphicsUnit.Point);
            btnAssignedEmployees.ForeColor = Color.White;
            btnAssignedEmployees.Location = new Point(3, 125);
            btnAssignedEmployees.Margin = new Padding(2);
            btnAssignedEmployees.Name = "btnAssignedEmployees";
            btnAssignedEmployees.Size = new Size(153, 76);
            btnAssignedEmployees.TabIndex = 4;
            btnAssignedEmployees.Text = "Assigned Employees";
            btnAssignedEmployees.UseVisualStyleBackColor = true;
            btnAssignedEmployees.Click += btnAssignedEmployees_Click;
            // 
            // btnAssign
            // 
            btnAssign.Cursor = Cursors.Hand;
            btnAssign.FlatAppearance.BorderSize = 0;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.Font = new Font("Franklin Gothic Demi", 13F, FontStyle.Regular, GraphicsUnit.Point);
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(2, 42);
            btnAssign.Margin = new Padding(2);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(153, 79);
            btnAssign.TabIndex = 3;
            btnAssign.Text = "Assign Employee";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Highlight;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(158, 0);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(620, 42);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Demi", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(234, 7);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(212, 34);
            label1.TabIndex = 2;
            label1.Text = "Shift Scheduling";
            // 
            // panelDesktopSS
            // 
            panelDesktopSS.Dock = DockStyle.Fill;
            panelDesktopSS.Location = new Point(158, 42);
            panelDesktopSS.Margin = new Padding(2);
            panelDesktopSS.Name = "panelDesktopSS";
            panelDesktopSS.Size = new Size(620, 432);
            panelDesktopSS.TabIndex = 2;
            // 
            // btnStatisticsSick
            // 
            btnStatisticsSick.Cursor = Cursors.Hand;
            btnStatisticsSick.FlatAppearance.BorderSize = 0;
            btnStatisticsSick.FlatStyle = FlatStyle.Flat;
            btnStatisticsSick.Font = new Font("Franklin Gothic Demi", 13F, FontStyle.Regular, GraphicsUnit.Point);
            btnStatisticsSick.ForeColor = Color.White;
            btnStatisticsSick.Location = new Point(0, 294);
            btnStatisticsSick.Margin = new Padding(2);
            btnStatisticsSick.Name = "btnStatisticsSick";
            btnStatisticsSick.Size = new Size(153, 76);
            btnStatisticsSick.TabIndex = 10;
            btnStatisticsSick.Text = "Statistics Sick";
            btnStatisticsSick.UseVisualStyleBackColor = true;
            btnStatisticsSick.Click += btnStatisticsSick_Click;
            // 
            // ShiftScheduling
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 474);
            Controls.Add(panelDesktopSS);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "ShiftScheduling";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShiftScheduling";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Button btnAssignedEmployees;
        private Button btnAssign;
        private Button btnSSbackToForm;
        private Panel panelDesktopSS;
        private Button btnSickPeople;
        private Button btnStatisticsSick;
    }
}