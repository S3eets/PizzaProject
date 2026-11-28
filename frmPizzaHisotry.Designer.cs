namespace PizzaProject
{
    partial class frmPizzaHisotry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPizzaHisotry));
            this.dgViewPizzasHisotry = new System.Windows.Forms.DataGridView();
            this.lblOrderHistory = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.txtbFindValue = new System.Windows.Forms.TextBox();
            this.btnCloseForm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewPizzasHisotry)).BeginInit();
            this.SuspendLayout();
            // 
            // dgViewPizzasHisotry
            // 
            this.dgViewPizzasHisotry.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgViewPizzasHisotry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgViewPizzasHisotry.GridColor = System.Drawing.Color.Brown;
            this.dgViewPizzasHisotry.Location = new System.Drawing.Point(12, 217);
            this.dgViewPizzasHisotry.Name = "dgViewPizzasHisotry";
            this.dgViewPizzasHisotry.Size = new System.Drawing.Size(906, 368);
            this.dgViewPizzasHisotry.TabIndex = 4;
            // 
            // lblOrderHistory
            // 
            this.lblOrderHistory.AutoSize = true;
            this.lblOrderHistory.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderHistory.Font = new System.Drawing.Font("Script MT Bold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderHistory.ForeColor = System.Drawing.Color.Brown;
            this.lblOrderHistory.Location = new System.Drawing.Point(299, 9);
            this.lblOrderHistory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOrderHistory.Name = "lblOrderHistory";
            this.lblOrderHistory.Size = new System.Drawing.Size(315, 58);
            this.lblOrderHistory.TabIndex = 1;
            this.lblOrderHistory.Text = "Orders History";
            // 
            // btnFind
            // 
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFind.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.Brown;
            this.btnFind.Location = new System.Drawing.Point(89, 166);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(120, 34);
            this.btnFind.TabIndex = 2;
            this.btnFind.Text = "Find PizzaID";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // txtbFindValue
            // 
            this.txtbFindValue.Location = new System.Drawing.Point(12, 166);
            this.txtbFindValue.Multiline = true;
            this.txtbFindValue.Name = "txtbFindValue";
            this.txtbFindValue.Size = new System.Drawing.Size(71, 34);
            this.txtbFindValue.TabIndex = 1;
            // 
            // btnCloseForm
            // 
            this.btnCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCloseForm.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Bold);
            this.btnCloseForm.ForeColor = System.Drawing.Color.Brown;
            this.btnCloseForm.Location = new System.Drawing.Point(798, 151);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(120, 48);
            this.btnCloseForm.TabIndex = 3;
            this.btnCloseForm.Text = "Close";
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // frmPizzaHisotry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(930, 589);
            this.Controls.Add(this.btnCloseForm);
            this.Controls.Add(this.txtbFindValue);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.lblOrderHistory);
            this.Controls.Add(this.dgViewPizzasHisotry);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPizzaHisotry";
            this.Text = "Log Hisotry";
            this.Load += new System.EventHandler(this.frmPizzaHisotry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewPizzasHisotry)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgViewPizzasHisotry;
        private System.Windows.Forms.Label lblOrderHistory;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.TextBox txtbFindValue;
        private System.Windows.Forms.Button btnCloseForm;
    }
}