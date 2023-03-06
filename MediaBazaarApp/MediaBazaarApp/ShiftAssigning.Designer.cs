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
            this.label1 = new System.Windows.Forms.Label();
            this.lBListOfEmployees = new System.Windows.Forms.ListBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.cKMorning = new System.Windows.Forms.CheckBox();
            this.cKAfternoon = new System.Windows.Forms.CheckBox();
            this.cKEvening = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "List of Employees:";
            // 
            // lBListOfEmployees
            // 
            this.lBListOfEmployees.FormattingEnabled = true;
            this.lBListOfEmployees.ItemHeight = 20;
            this.lBListOfEmployees.Location = new System.Drawing.Point(94, 66);
            this.lBListOfEmployees.Name = "lBListOfEmployees";
            this.lBListOfEmployees.Size = new System.Drawing.Size(575, 164);
            this.lBListOfEmployees.TabIndex = 2;
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(67, 278);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(94, 29);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(347, 278);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(94, 29);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(630, 278);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(94, 29);
            this.btnRemove.TabIndex = 5;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // cKMorning
            // 
            this.cKMorning.AutoSize = true;
            this.cKMorning.Location = new System.Drawing.Point(60, 345);
            this.cKMorning.Name = "cKMorning";
            this.cKMorning.Size = new System.Drawing.Size(87, 24);
            this.cKMorning.TabIndex = 6;
            this.cKMorning.Text = "Morning";
            this.cKMorning.UseVisualStyleBackColor = true;
            // 
            // cKAfternoon
            // 
            this.cKAfternoon.AutoSize = true;
            this.cKAfternoon.Location = new System.Drawing.Point(60, 375);
            this.cKAfternoon.Name = "cKAfternoon";
            this.cKAfternoon.Size = new System.Drawing.Size(98, 24);
            this.cKAfternoon.TabIndex = 7;
            this.cKAfternoon.Text = "Afternoon";
            this.cKAfternoon.UseVisualStyleBackColor = true;
            // 
            // cKEvening
            // 
            this.cKEvening.AutoSize = true;
            this.cKEvening.Location = new System.Drawing.Point(60, 405);
            this.cKEvening.Name = "cKEvening";
            this.cKEvening.Size = new System.Drawing.Size(83, 24);
            this.cKEvening.TabIndex = 8;
            this.cKEvening.Text = "Evening";
            this.cKEvening.UseVisualStyleBackColor = true;
            // 
            // ShiftAssigning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cKEvening);
            this.Controls.Add(this.cKAfternoon);
            this.Controls.Add(this.cKMorning);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lBListOfEmployees);
            this.Controls.Add(this.label1);
            this.Name = "ShiftAssigning";
            this.Text = "ShiftAssigning";
            this.ResumeLayout(false);
            this.PerformLayout();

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