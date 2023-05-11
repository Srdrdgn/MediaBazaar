namespace MediaBazaarApp
{
    partial class UC_AssignEmployee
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
            this.cKEvening = new System.Windows.Forms.CheckBox();
            this.cKAfternoon = new System.Windows.Forms.CheckBox();
            this.cKMorning = new System.Windows.Forms.CheckBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.lBListOfEmployees = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dTAssignSchedule = new System.Windows.Forms.DateTimePicker();
            this.cKCalendar = new System.Windows.Forms.CheckBox();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.SuspendLayout();
            // 
            // cKEvening
            // 
            this.cKEvening.AutoSize = true;
            this.cKEvening.Location = new System.Drawing.Point(7, 395);
            this.cKEvening.Name = "cKEvening";
            this.cKEvening.Size = new System.Drawing.Size(83, 24);
            this.cKEvening.TabIndex = 16;
            this.cKEvening.Text = "Evening";
            this.cKEvening.UseVisualStyleBackColor = true;
            // 
            // cKAfternoon
            // 
            this.cKAfternoon.AutoSize = true;
            this.cKAfternoon.Location = new System.Drawing.Point(7, 365);
            this.cKAfternoon.Name = "cKAfternoon";
            this.cKAfternoon.Size = new System.Drawing.Size(98, 24);
            this.cKAfternoon.TabIndex = 15;
            this.cKAfternoon.Text = "Afternoon";
            this.cKAfternoon.UseVisualStyleBackColor = true;
            // 
            // cKMorning
            // 
            this.cKMorning.AutoSize = true;
            this.cKMorning.Location = new System.Drawing.Point(7, 335);
            this.cKMorning.Name = "cKMorning";
            this.cKMorning.Size = new System.Drawing.Size(87, 24);
            this.cKMorning.TabIndex = 14;
            this.cKMorning.Text = "Morning";
            this.cKMorning.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(7, 219);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 29);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click_1;
            // 
            // lBListOfEmployees
            // 
            this.lBListOfEmployees.FormattingEnabled = true;
            this.lBListOfEmployees.ItemHeight = 20;
            this.lBListOfEmployees.Location = new System.Drawing.Point(7, 49);
            this.lBListOfEmployees.Name = "lBListOfEmployees";
            this.lBListOfEmployees.Size = new System.Drawing.Size(825, 164);
            this.lBListOfEmployees.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "List of Employees:";
            // 
            // dTAssignSchedule
            // 
            this.dTAssignSchedule.Location = new System.Drawing.Point(614, 294);
            this.dTAssignSchedule.Name = "dTAssignSchedule";
            this.dTAssignSchedule.Size = new System.Drawing.Size(218, 27);
            this.dTAssignSchedule.TabIndex = 17;
            // 
            // cKCalendar
            // 
            cKCalendar.AutoSize = true;
            cKCalendar.Location = new Point(241, 263);
            cKCalendar.Name = "cKCalendar";
            cKCalendar.Size = new Size(168, 44);
            cKCalendar.TabIndex = 18;
            cKCalendar.Text = "    Show Calendar\r\nFor A Range Of Days";
            cKCalendar.UseVisualStyleBackColor = true;
            cKCalendar.CheckedChanged += cKCalendar_CheckedChanged_1;
            // 
            // monthCalendar
            // 
            this.monthCalendar.Location = new System.Drawing.Point(573, 225);
            this.monthCalendar.MaxSelectionCount = 31;
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 20;
            this.monthCalendar.Visible = false;
            // 
            // UC_AssignEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.monthCalendar);
            this.Controls.Add(this.cKCalendar);
            this.Controls.Add(this.dTAssignSchedule);
            this.Controls.Add(this.cKEvening);
            this.Controls.Add(this.cKAfternoon);
            this.Controls.Add(this.cKMorning);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lBListOfEmployees);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_AssignEmployee";
            this.Size = new System.Drawing.Size(835, 432);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CheckBox cKEvening;
        private CheckBox cKAfternoon;
        private CheckBox cKMorning;
        private Button btnCreate;
        private ListBox lBListOfEmployees;
        private Label label1;
        private DateTimePicker dTAssignSchedule;
        private CheckBox cKCalendar;
        private MonthCalendar monthCalendar;
    }
}
