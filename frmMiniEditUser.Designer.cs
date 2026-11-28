namespace PizzaProject
{
    partial class frmMiniEditUser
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMiniEditUser));
            this.label1 = new System.Windows.Forms.Label();
            this.lblUserIDValue = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.picUser = new System.Windows.Forms.PictureBox();
            this.lblUserIDTitle = new System.Windows.Forms.Label();
            this.lblPermistionsMessageTile = new System.Windows.Forms.Label();
            this.lblFirstNameTitle = new System.Windows.Forms.Label();
            this.lblTilte = new System.Windows.Forms.Label();
            this.chkbShowPassword = new System.Windows.Forms.CheckBox();
            this.lblOldUserNameValue = new System.Windows.Forms.Label();
            this.OldTitle1 = new System.Windows.Forms.Label();
            this.errPFirstName = new System.Windows.Forms.ErrorProvider(this.components);
            this.richtxtbUserName = new System.Windows.Forms.RichTextBox();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.lblNoteTitle = new System.Windows.Forms.Label();
            this.txtbPassword = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOldPasswordValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPFirstName)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Brown;
            this.label1.Location = new System.Drawing.Point(499, 302);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(197, 24);
            this.label1.TabIndex = 57;
            this.label1.Text = ".Click into Pic. to Select";
            // 
            // lblUserIDValue
            // 
            this.lblUserIDValue.AutoSize = true;
            this.lblUserIDValue.Font = new System.Drawing.Font("Rubik", 15F, System.Drawing.FontStyle.Bold);
            this.lblUserIDValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblUserIDValue.Location = new System.Drawing.Point(586, 75);
            this.lblUserIDValue.Name = "lblUserIDValue";
            this.lblUserIDValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblUserIDValue.Size = new System.Drawing.Size(92, 30);
            this.lblUserIDValue.TabIndex = 56;
            this.lblUserIDValue.Text = "....NONE";
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEdit.Location = new System.Drawing.Point(527, 348);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(146, 57);
            this.btnEdit.TabIndex = 53;
            this.btnEdit.Text = "Save";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Rubik", 16F, System.Drawing.FontStyle.Bold);
            this.lblPasswordTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblPasswordTitle.Location = new System.Drawing.Point(26, 181);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPasswordTitle.Size = new System.Drawing.Size(122, 33);
            this.lblPasswordTitle.TabIndex = 52;
            this.lblPasswordTitle.Text = "Password";
            // 
            // picUser
            // 
            this.picUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picUser.Image = ((System.Drawing.Image)(resources.GetObject("picUser.Image")));
            this.picUser.Location = new System.Drawing.Point(471, 127);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(234, 163);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUser.TabIndex = 51;
            this.picUser.TabStop = false;
            this.picUser.Click += new System.EventHandler(this.picUser_Click);
            // 
            // lblUserIDTitle
            // 
            this.lblUserIDTitle.AutoSize = true;
            this.lblUserIDTitle.Font = new System.Drawing.Font("Rubik", 15F, System.Drawing.FontStyle.Bold);
            this.lblUserIDTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblUserIDTitle.Location = new System.Drawing.Point(561, 45);
            this.lblUserIDTitle.Name = "lblUserIDTitle";
            this.lblUserIDTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblUserIDTitle.Size = new System.Drawing.Size(84, 30);
            this.lblUserIDTitle.TabIndex = 50;
            this.lblUserIDTitle.Text = "User ID";
            // 
            // lblPermistionsMessageTile
            // 
            this.lblPermistionsMessageTile.AutoSize = true;
            this.lblPermistionsMessageTile.Font = new System.Drawing.Font("Rubik", 16F, System.Drawing.FontStyle.Bold);
            this.lblPermistionsMessageTile.ForeColor = System.Drawing.Color.Brown;
            this.lblPermistionsMessageTile.Location = new System.Drawing.Point(26, 242);
            this.lblPermistionsMessageTile.Name = "lblPermistionsMessageTile";
            this.lblPermistionsMessageTile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPermistionsMessageTile.Size = new System.Drawing.Size(371, 33);
            this.lblPermistionsMessageTile.TabIndex = 49;
            this.lblPermistionsMessageTile.Text = ":Give an Permistions to This User";
            // 
            // lblFirstNameTitle
            // 
            this.lblFirstNameTitle.AutoSize = true;
            this.lblFirstNameTitle.Font = new System.Drawing.Font("Rubik", 16F, System.Drawing.FontStyle.Bold);
            this.lblFirstNameTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblFirstNameTitle.Location = new System.Drawing.Point(26, 124);
            this.lblFirstNameTitle.Name = "lblFirstNameTitle";
            this.lblFirstNameTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFirstNameTitle.Size = new System.Drawing.Size(133, 33);
            this.lblFirstNameTitle.TabIndex = 47;
            this.lblFirstNameTitle.Text = "User Name";
            // 
            // lblTilte
            // 
            this.lblTilte.AutoSize = true;
            this.lblTilte.BackColor = System.Drawing.Color.Transparent;
            this.lblTilte.Font = new System.Drawing.Font("Bell MT", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTilte.ForeColor = System.Drawing.Color.Brown;
            this.lblTilte.Location = new System.Drawing.Point(101, 9);
            this.lblTilte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTilte.Name = "lblTilte";
            this.lblTilte.Size = new System.Drawing.Size(453, 74);
            this.lblTilte.TabIndex = 46;
            this.lblTilte.Text = "Mini Edit User";
            // 
            // chkbShowPassword
            // 
            this.chkbShowPassword.AutoSize = true;
            this.chkbShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkbShowPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkbShowPassword.Font = new System.Drawing.Font("Rubik", 10F);
            this.chkbShowPassword.ForeColor = System.Drawing.Color.Brown;
            this.chkbShowPassword.Location = new System.Drawing.Point(165, 217);
            this.chkbShowPassword.Name = "chkbShowPassword";
            this.chkbShowPassword.Size = new System.Drawing.Size(129, 26);
            this.chkbShowPassword.TabIndex = 61;
            this.chkbShowPassword.Text = "Show Password";
            this.chkbShowPassword.UseVisualStyleBackColor = true;
            this.chkbShowPassword.CheckedChanged += new System.EventHandler(this.chkbShowPassword_CheckedChanged);
            // 
            // lblOldUserNameValue
            // 
            this.lblOldUserNameValue.AutoSize = true;
            this.lblOldUserNameValue.Font = new System.Drawing.Font("Rubik", 10F, System.Drawing.FontStyle.Bold);
            this.lblOldUserNameValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblOldUserNameValue.Location = new System.Drawing.Point(272, 102);
            this.lblOldUserNameValue.Name = "lblOldUserNameValue";
            this.lblOldUserNameValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblOldUserNameValue.Size = new System.Drawing.Size(153, 22);
            this.lblOldUserNameValue.TabIndex = 62;
            this.lblOldUserNameValue.Text = "Old First Name Value";
            // 
            // OldTitle1
            // 
            this.OldTitle1.AutoSize = true;
            this.OldTitle1.Font = new System.Drawing.Font("Rubik", 10F, System.Drawing.FontStyle.Bold);
            this.OldTitle1.ForeColor = System.Drawing.Color.SteelBlue;
            this.OldTitle1.Location = new System.Drawing.Point(166, 102);
            this.OldTitle1.Name = "OldTitle1";
            this.OldTitle1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.OldTitle1.Size = new System.Drawing.Size(111, 22);
            this.OldTitle1.TabIndex = 63;
            this.OldTitle1.Text = ":Old UserName";
            // 
            // errPFirstName
            // 
            this.errPFirstName.ContainerControl = this;
            // 
            // richtxtbUserName
            // 
            this.richtxtbUserName.Location = new System.Drawing.Point(165, 127);
            this.richtxtbUserName.Name = "richtxtbUserName";
            this.richtxtbUserName.Size = new System.Drawing.Size(299, 30);
            this.richtxtbUserName.TabIndex = 69;
            this.richtxtbUserName.Text = "";
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(26, 275);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(438, 154);
            this.checkedListBox1.TabIndex = 72;
            // 
            // lblNoteTitle
            // 
            this.lblNoteTitle.AutoSize = true;
            this.lblNoteTitle.Font = new System.Drawing.Font("Rubik", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoteTitle.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblNoteTitle.Location = new System.Drawing.Point(26, 432);
            this.lblNoteTitle.Name = "lblNoteTitle";
            this.lblNoteTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNoteTitle.Size = new System.Drawing.Size(183, 19);
            this.lblNoteTitle.TabIndex = 73;
            this.lblNoteTitle.Text = "Note: Only Admines Can Give";
            // 
            // txtbPassword
            // 
            this.txtbPassword.Location = new System.Drawing.Point(165, 181);
            this.txtbPassword.Multiline = true;
            this.txtbPassword.Name = "txtbPassword";
            this.txtbPassword.PasswordChar = '*';
            this.txtbPassword.Size = new System.Drawing.Size(299, 34);
            this.txtbPassword.TabIndex = 74;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rubik", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(166, 160);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(109, 22);
            this.label2.TabIndex = 76;
            this.label2.Text = ":Old Password";
            // 
            // lblOldPasswordValue
            // 
            this.lblOldPasswordValue.AutoSize = true;
            this.lblOldPasswordValue.Font = new System.Drawing.Font("Rubik", 10F, System.Drawing.FontStyle.Bold);
            this.lblOldPasswordValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblOldPasswordValue.Location = new System.Drawing.Point(272, 160);
            this.lblOldPasswordValue.Name = "lblOldPasswordValue";
            this.lblOldPasswordValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblOldPasswordValue.Size = new System.Drawing.Size(143, 22);
            this.lblOldPasswordValue.TabIndex = 75;
            this.lblOldPasswordValue.Text = "Old PasswordValue";
            // 
            // frmMiniEditUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(709, 451);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblOldPasswordValue);
            this.Controls.Add(this.txtbPassword);
            this.Controls.Add(this.lblNoteTitle);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.richtxtbUserName);
            this.Controls.Add(this.OldTitle1);
            this.Controls.Add(this.lblOldUserNameValue);
            this.Controls.Add(this.chkbShowPassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblUserIDValue);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.lblPasswordTitle);
            this.Controls.Add(this.picUser);
            this.Controls.Add(this.lblUserIDTitle);
            this.Controls.Add(this.lblPermistionsMessageTile);
            this.Controls.Add(this.lblFirstNameTitle);
            this.Controls.Add(this.lblTilte);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMiniEditUser";
            this.Text = "Edit User";
            this.Load += new System.EventHandler(this.frmMiniEditUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPFirstName)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUserIDValue;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.PictureBox picUser;
        private System.Windows.Forms.Label lblUserIDTitle;
        private System.Windows.Forms.Label lblPermistionsMessageTile;
        private System.Windows.Forms.Label lblFirstNameTitle;
        private System.Windows.Forms.Label lblTilte;
        private System.Windows.Forms.CheckBox chkbShowPassword;
        private System.Windows.Forms.Label lblOldUserNameValue;
        private System.Windows.Forms.Label OldTitle1;
        private System.Windows.Forms.ErrorProvider errPFirstName;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.RichTextBox richtxtbUserName;
        private System.Windows.Forms.Label lblNoteTitle;
        private System.Windows.Forms.TextBox txtbPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOldPasswordValue;
    }
}