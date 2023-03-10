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
            cKEvening = new CheckBox();
            cKAfternoon = new CheckBox();
            cKMorning = new CheckBox();
            btnCreate = new Button();
            lBListOfEmployees = new ListBox();
            label1 = new Label();
            dTAssignSchedule = new DateTimePicker();
            SuspendLayout();
            // 
            // cKEvening
            // 
            cKEvening.AutoSize = true;
            cKEvening.Location = new Point(3, 396);
            cKEvening.Name = "cKEvening";
            cKEvening.Size = new Size(83, 24);
            cKEvening.TabIndex = 16;
            cKEvening.Text = "Evening";
            cKEvening.UseVisualStyleBackColor = true;
            // 
            // cKAfternoon
            // 
            cKAfternoon.AutoSize = true;
            cKAfternoon.Location = new Point(3, 366);
            cKAfternoon.Name = "cKAfternoon";
            cKAfternoon.Size = new Size(98, 24);
            cKAfternoon.TabIndex = 15;
            cKAfternoon.Text = "Afternoon";
            cKAfternoon.UseVisualStyleBackColor = true;
            // 
            // cKMorning
            // 
            cKMorning.AutoSize = true;
            cKMorning.Location = new Point(3, 336);
            cKMorning.Name = "cKMorning";
            cKMorning.Size = new Size(87, 24);
            cKMorning.TabIndex = 14;
            cKMorning.Text = "Morning";
            cKMorning.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(254, 286);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 29);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // lBListOfEmployees
            // 
            lBListOfEmployees.FormattingEnabled = true;
            lBListOfEmployees.ItemHeight = 20;
            lBListOfEmployees.Location = new Point(3, 74);
            lBListOfEmployees.Name = "lBListOfEmployees";
            lBListOfEmployees.Size = new Size(613, 164);
            lBListOfEmployees.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 37);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 9;
            label1.Text = "List of Employees:";
            // 
            // dTAssignSchedule
            // 
            dTAssignSchedule.Location = new Point(366, 349);
            dTAssignSchedule.Name = "dTAssignSchedule";
            dTAssignSchedule.Size = new Size(250, 27);
            dTAssignSchedule.TabIndex = 17;
            // 
            // UC_AssignEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            Controls.Add(dTAssignSchedule);
            Controls.Add(cKEvening);
            Controls.Add(cKAfternoon);
            Controls.Add(cKMorning);
            Controls.Add(btnCreate);
            Controls.Add(lBListOfEmployees);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "UC_AssignEmployee";
            Size = new Size(620, 432);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox cKEvening;
        private CheckBox cKAfternoon;
        private CheckBox cKMorning;
        private Button btnCreate;
        private ListBox lBListOfEmployees;
        private Label label1;
        private DateTimePicker dTAssignSchedule;
    }
}
