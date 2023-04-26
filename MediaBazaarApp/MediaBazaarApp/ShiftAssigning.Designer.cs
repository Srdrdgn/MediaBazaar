namespace MediaBazaarApp
{
    partial class ShiftAssigning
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
            label1 = new Label();
            lBListOfEmployees = new ListBox();
            btnCreate = new Button();
            btnEdit = new Button();
            btnRemove = new Button();
            cKMorning = new CheckBox();
            cKAfternoon = new CheckBox();
            cKEvening = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 28);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 0;
            label1.Text = "List of Employees:";
            // 
            // lBListOfEmployees
            // 
            lBListOfEmployees.FormattingEnabled = true;
            lBListOfEmployees.ItemHeight = 20;
            lBListOfEmployees.Location = new Point(94, 66);
            lBListOfEmployees.Name = "lBListOfEmployees";
            lBListOfEmployees.Size = new Size(575, 164);
            lBListOfEmployees.TabIndex = 2;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(67, 278);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 29);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(347, 278);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(630, 278);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // cKMorning
            // 
            cKMorning.AutoSize = true;
            cKMorning.Location = new Point(60, 345);
            cKMorning.Name = "cKMorning";
            cKMorning.Size = new Size(87, 24);
            cKMorning.TabIndex = 6;
            cKMorning.Text = "Morning";
            cKMorning.UseVisualStyleBackColor = true;
            // 
            // cKAfternoon
            // 
            cKAfternoon.AutoSize = true;
            cKAfternoon.Location = new Point(60, 375);
            cKAfternoon.Name = "cKAfternoon";
            cKAfternoon.Size = new Size(98, 24);
            cKAfternoon.TabIndex = 7;
            cKAfternoon.Text = "Afternoon";
            cKAfternoon.UseVisualStyleBackColor = true;
            // 
            // cKEvening
            // 
            cKEvening.AutoSize = true;
            cKEvening.Location = new Point(60, 405);
            cKEvening.Name = "cKEvening";
            cKEvening.Size = new Size(83, 24);
            cKEvening.TabIndex = 8;
            cKEvening.Text = "Evening";
            cKEvening.UseVisualStyleBackColor = true;
            // 
            // ShiftAssigning
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(800, 450);
            Controls.Add(cKEvening);
            Controls.Add(cKAfternoon);
            Controls.Add(cKMorning);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(btnCreate);
            Controls.Add(lBListOfEmployees);
            Controls.Add(label1);
            Name = "ShiftAssigning";
            Text = "ShiftAssigning";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lBListOfEmployees;
        private Button btnCreate;
        private Button btnEdit;
        private Button btnRemove;
        private CheckBox cKMorning;
        private CheckBox cKAfternoon;
        private CheckBox cKEvening;
    }
}