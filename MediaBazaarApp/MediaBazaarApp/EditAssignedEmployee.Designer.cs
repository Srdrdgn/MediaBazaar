namespace MediaBazaarApp
{
    partial class EditAssignedEmployee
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
            btnEditEmployee = new Button();
            cBMorning = new CheckBox();
            cBAfternoon = new CheckBox();
            cBEvening = new CheckBox();
            dTEditShift = new DateTimePicker();
            SuspendLayout();
            // 
            // btnEditEmployee
            // 
            btnEditEmployee.Location = new Point(23, 244);
            btnEditEmployee.Name = "btnEditEmployee";
            btnEditEmployee.Size = new Size(94, 29);
            btnEditEmployee.TabIndex = 0;
            btnEditEmployee.Text = "Edit";
            btnEditEmployee.UseVisualStyleBackColor = true;
            btnEditEmployee.Click += btnEditEmployee_Click;
            // 
            // cBMorning
            // 
            cBMorning.AutoSize = true;
            cBMorning.Location = new Point(23, 136);
            cBMorning.Name = "cBMorning";
            cBMorning.Size = new Size(87, 24);
            cBMorning.TabIndex = 1;
            cBMorning.Text = "Morning";
            cBMorning.UseVisualStyleBackColor = true;
            // 
            // cBAfternoon
            // 
            cBAfternoon.AutoSize = true;
            cBAfternoon.Location = new Point(23, 166);
            cBAfternoon.Name = "cBAfternoon";
            cBAfternoon.Size = new Size(98, 24);
            cBAfternoon.TabIndex = 2;
            cBAfternoon.Text = "Afternoon";
            cBAfternoon.UseVisualStyleBackColor = true;
            // 
            // cBEvening
            // 
            cBEvening.AutoSize = true;
            cBEvening.Location = new Point(23, 196);
            cBEvening.Name = "cBEvening";
            cBEvening.Size = new Size(83, 24);
            cBEvening.TabIndex = 3;
            cBEvening.Text = "Evening";
            cBEvening.UseVisualStyleBackColor = true;
            // 
            // dTEditShift
            // 
            dTEditShift.Location = new Point(23, 88);
            dTEditShift.Name = "dTEditShift";
            dTEditShift.Size = new Size(250, 27);
            dTEditShift.TabIndex = 4;
            // 
            // EditAssignedEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(294, 295);
            Controls.Add(dTEditShift);
            Controls.Add(cBEvening);
            Controls.Add(cBAfternoon);
            Controls.Add(cBMorning);
            Controls.Add(btnEditEmployee);
            Name = "EditAssignedEmployee";
            Text = "EditAssignedEmployee";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEditEmployee;
        private CheckBox cBMorning;
        private CheckBox cBAfternoon;
        private CheckBox cBEvening;
        private DateTimePicker dTEditShift;
    }
}