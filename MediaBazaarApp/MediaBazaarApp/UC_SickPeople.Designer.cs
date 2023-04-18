namespace MediaBazaarApp
{
    partial class UC_SickPeople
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
            lBSickPeople = new ListBox();
            lbText = new Label();
            SuspendLayout();
            // 
            // lBSickPeople
            // 
            lBSickPeople.FormattingEnabled = true;
            lBSickPeople.ItemHeight = 20;
            lBSickPeople.Location = new Point(3, 85);
            lBSickPeople.Name = "lBSickPeople";
            lBSickPeople.Size = new Size(1094, 204);
            lBSickPeople.TabIndex = 0;
            // 
            // lbText
            // 
            lbText.AutoSize = true;
            lbText.Location = new Point(30, 50);
            lbText.Name = "lbText";
            lbText.Size = new Size(87, 20);
            lbText.TabIndex = 1;
            lbText.Text = "Sick People:";
            // 
            // UC_SickPeople
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            Controls.Add(lbText);
            Controls.Add(lBSickPeople);
            Name = "UC_SickPeople";
            Size = new Size(1100, 432);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lBSickPeople;
        private Label lbText;
    }
}
