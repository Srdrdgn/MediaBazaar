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
            this.btnCreate.Location = new System.Drawing.Point(7, 219);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(94, 29);
            this.btnCreate.TabIndex = 11;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = true;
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
            this.cKCalendar.AutoSize = true;
            this.cKCalendar.Location = new System.Drawing.Point(241, 263);
            this.cKCalendar.Name = "cKCalendar";
            this.cKCalendar.Size = new System.Drawing.Size(168, 44);
            this.cKCalendar.TabIndex = 18;
            this.cKCalendar.Text = "    Show Calendar\r\nFor A Range Of Days";
            this.cKCalendar.UseVisualStyleBackColor = true;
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
