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
            this.btnEditEmployee = new System.Windows.Forms.Button();
            this.cBMorning = new System.Windows.Forms.CheckBox();
            this.cBAfternoon = new System.Windows.Forms.CheckBox();
            this.cBEvening = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnEditEmployee
            // 
            this.btnEditEmployee.Location = new System.Drawing.Point(24, 185);
            this.btnEditEmployee.Name = "btnEditEmployee";
            this.btnEditEmployee.Size = new System.Drawing.Size(94, 29);
            this.btnEditEmployee.TabIndex = 0;
            this.btnEditEmployee.Text = "Edit";
            this.btnEditEmployee.UseVisualStyleBackColor = true;
            // 
            // cBMorning
            // 
            this.cBMorning.AutoSize = true;
            this.cBMorning.Location = new System.Drawing.Point(24, 77);
            this.cBMorning.Name = "cBMorning";
            this.cBMorning.Size = new System.Drawing.Size(87, 24);
            this.cBMorning.TabIndex = 1;
            this.cBMorning.Text = "Morning";
            this.cBMorning.UseVisualStyleBackColor = true;
            // 
            // cBAfternoon
            // 
            this.cBAfternoon.AutoSize = true;
            this.cBAfternoon.Location = new System.Drawing.Point(24, 107);
            this.cBAfternoon.Name = "cBAfternoon";
            this.cBAfternoon.Size = new System.Drawing.Size(98, 24);
            this.cBAfternoon.TabIndex = 2;
            this.cBAfternoon.Text = "Afternoon";
            this.cBAfternoon.UseVisualStyleBackColor = true;
            // 
            // cBEvening
            // 
            this.cBEvening.AutoSize = true;
            this.cBEvening.Location = new System.Drawing.Point(24, 137);
            this.cBEvening.Name = "cBEvening";
            this.cBEvening.Size = new System.Drawing.Size(83, 24);
            this.cBEvening.TabIndex = 3;
            this.cBEvening.Text = "Evening";
            this.cBEvening.UseVisualStyleBackColor = true;
            // 
            // EditAssignedEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(161, 269);
            this.Controls.Add(this.cBEvening);
            this.Controls.Add(this.cBAfternoon);
            this.Controls.Add(this.cBMorning);
            this.Controls.Add(this.btnEditEmployee);
            this.Name = "EditAssignedEmployee";
            this.Text = "EditAssignedEmployee";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnEditEmployee;
        private CheckBox cBMorning;
        private CheckBox cBAfternoon;
        private CheckBox cBEvening;
    }
}