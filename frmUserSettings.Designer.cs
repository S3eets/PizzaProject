namespace PizzaProject
{
    partial class frmUserSettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUserSettings));
            this.OwnUserInfoControl = new PizzaProject.miniUserInfoCard();
            this.SuspendLayout();
            // 
            // OwnUserInfoControl
            // 
            this.OwnUserInfoControl.BackColor = System.Drawing.Color.LightGray;
            this.OwnUserInfoControl.Location = new System.Drawing.Point(12, 12);
            this.OwnUserInfoControl.Name = "OwnUserInfoControl";
            this.OwnUserInfoControl.Password = "....NONE";
            this.OwnUserInfoControl.Permistions = "....NONE";
            this.OwnUserInfoControl.Size = new System.Drawing.Size(638, 352);
            this.OwnUserInfoControl.TabIndex = 0;
            this.OwnUserInfoControl.UserName = "....NONE";
            // 
            // frmUserSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 392);
            this.Controls.Add(this.OwnUserInfoControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmUserSettings";
            this.Text = "User Settings";
            this.Load += new System.EventHandler(this.frmUserSettings_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private miniUserInfoCard OwnUserInfoControl;
    }
}