using Pizza_logic;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmMiniEditUser : Form
    {
        public delegate void UserDataBackEventHandler(object sender, User userInfo);
        public event UserDataBackEventHandler DataBack;

        public frmMiniEditUser()
        {
            InitializeComponent();

            clsUIGenericsCode.SetGenericFormStyle(this);
            StyleEditForm();
        }

        private Pizza_logic.User user;
        public frmMiniEditUser(Pizza_logic.User user) : this()
        {
            this.user = user;
        }

        private void frmMiniEditUser_Load(object sender, EventArgs e)
        {
            lblUserIDValue.Text = user.Info.ID.ToString();
            lblOldUserNameValue.Text = user.Info.UserName;
            lblOldPasswordValue.Text = user.Info.Password;
        }

        private void chkbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtbPassword.PasswordChar = chkbShowPassword.Checked ? '\0' : '*';
        }

        private string selectedImagePath;
        private void picUser_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Choose Picture";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var temp = new Bitmap(openFileDialog.FileName))
                    {
                        picUser.Image = new Bitmap(temp);
                    }
                    selectedImagePath = openFileDialog.FileName;
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(richtxtbUserName.Text))
            {
                MessageBox.Show("User Name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (String.IsNullOrEmpty(txtbPassword.Text))
            {
                MessageBox.Show("Password cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult Result = MessageBox.Show(
                "Are you sure you want to edit this user?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

            if (Result == DialogResult.Yes)
            {
                // التعديل صار هنا (بعد التأكيد) حتى لا يتغير الكائن بالذاكرة لو ضغط No
                user.Info.UserName = richtxtbUserName.Text;
                user.Info.Password = txtbPassword.Text;
                //user.Info.Permistions; we want to add this one. 

                if (User.Update(user))
                {
                    MessageBox.Show("User saved successfuly", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataBack?.Invoke(this, user);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("User Unsaved, Message The admin.", "UnSaved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ===================== التنسيق =====================
        private static readonly Color Brand     = Color.FromArgb(200, 40, 40);
        private static readonly Color BrandDark = Color.FromArgb(160, 28, 28);
        private static readonly Color Cream     = Color.FromArgb(247, 243, 238);
        private static readonly Color Muted     = Color.FromArgb(120, 120, 120);

        private void StyleEditForm()
        {
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(709, 451);

            StyleHeader();
            StyleLeftColumn();
            StyleRightColumn();

            // خط فاصل بين الحقول والصورة
            Controls.Add(new Panel { BackColor = Color.Gainsboro, Bounds = new Rectangle(452, 88, 1, 304) });
        }

        // الشريط الأحمر العلوي + رقم المستخدم
        private void StyleHeader()
        {
            Panel header = new Panel { BackColor = Brand, Dock = DockStyle.Top, Height = 70 };
            Controls.Add(header);
            header.Controls.Add(lblTilte);
            header.Controls.Add(lblUserIDTitle);
            header.Controls.Add(lblUserIDValue);

            lblTilte.AutoSize = true;
            lblTilte.Text = "Edit User";
            lblTilte.Font = new Font("Script MT Bold", 26F, FontStyle.Bold);
            lblTilte.ForeColor = Color.White;
            lblTilte.BackColor = Color.Transparent;
            lblTilte.Location = new Point(20, (header.Height - lblTilte.Height) / 2);

            lblUserIDTitle.RightToLeft = RightToLeft.No;
            lblUserIDTitle.AutoSize = false;
            lblUserIDTitle.Text = "USER ID";
            lblUserIDTitle.Font = new Font("Rubik", 8F, FontStyle.Bold);
            lblUserIDTitle.ForeColor = Color.FromArgb(255, 225, 225);
            lblUserIDTitle.BackColor = Color.Transparent;
            lblUserIDTitle.TextAlign = ContentAlignment.MiddleRight;
            lblUserIDTitle.SetBounds(ClientSize.Width - 24 - 110, 11, 110, 18);

            lblUserIDValue.RightToLeft = RightToLeft.No;
            lblUserIDValue.AutoSize = false;
            lblUserIDValue.Font = new Font("Rubik", 16F, FontStyle.Bold);
            lblUserIDValue.ForeColor = Color.White;
            lblUserIDValue.BackColor = Color.Transparent;
            lblUserIDValue.TextAlign = ContentAlignment.MiddleRight;
            lblUserIDValue.SetBounds(ClientSize.Width - 24 - 110, 29, 110, 30);
        }

        // العمود الأيسر: الاسم، كلمة المرور، الصلاحيات
        private void StyleLeftColumn()
        {
            // --- User Name ---
            StyleCaption(lblFirstNameTitle, "USER NAME", 88);
            StyleOld(OldTitle1, lblOldUserNameValue, lblFirstNameTitle);

            richtxtbUserName.Multiline = false;
            richtxtbUserName.BorderStyle = BorderStyle.FixedSingle;
            richtxtbUserName.Font = new Font("Segoe UI", 11F);
            richtxtbUserName.SetBounds(24, 110, 410, 30);

            // --- Password ---
            StyleCaption(lblPasswordTitle, "PASSWORD", 156);
            StyleOld(label2, lblOldPasswordValue, lblPasswordTitle);

            txtbPassword.Multiline = false;
            txtbPassword.BorderStyle = BorderStyle.FixedSingle;
            txtbPassword.Font = new Font("Segoe UI", 11F);
            txtbPassword.SetBounds(24, 178, 410, 30);

            chkbShowPassword.Font = new Font("Rubik", 9.5F);
            chkbShowPassword.ForeColor = BrandDark;
            chkbShowPassword.Cursor = Cursors.Hand;
            chkbShowPassword.Location = new Point(24, txtbPassword.Bottom + 6);

            // --- Permissions ---
            StyleCaption(lblPermistionsMessageTile, "PERMISSIONS", 252);

            checkedListBox1.BorderStyle = BorderStyle.FixedSingle;
            checkedListBox1.Font = new Font("Rubik", 10F);
            checkedListBox1.SetBounds(24, 274, 410, 96);

            lblNoteTitle.RightToLeft = RightToLeft.No;
            lblNoteTitle.AutoSize = true;
            lblNoteTitle.Text = "Note: only admins can give permissions.";
            lblNoteTitle.Font = new Font("Rubik", 8.5F, FontStyle.Italic);
            lblNoteTitle.ForeColor = Muted;
            lblNoteTitle.Location = new Point(24, checkedListBox1.Bottom + 6);
        }

        // العمود الأيمن: الصورة وزر الحفظ
        private void StyleRightColumn()
        {
            picUser.SetBounds(470, 88, 215, 160);
            picUser.SizeMode = PictureBoxSizeMode.Zoom;
            picUser.BackColor = Cream;
            picUser.BorderStyle = BorderStyle.FixedSingle;
            picUser.Cursor = Cursors.Hand;

            label1.RightToLeft = RightToLeft.No;
            label1.AutoSize = false;
            label1.Text = "Click the picture to select";
            label1.Font = new Font("Rubik", 8.5F, FontStyle.Italic);
            label1.ForeColor = Muted;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.SetBounds(470, 252, 215, 22);

            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatAppearance.MouseOverBackColor = BrandDark;
            btnEdit.FlatAppearance.MouseDownBackColor = BrandDark;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.BackColor = Brand;
            btnEdit.ForeColor = Color.White;
            btnEdit.Font = new Font("Rubik", 12F, FontStyle.Bold);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.SetBounds(470, 296, 215, 48);
        }

        // ===== دوال مساعدة =====
        private void StyleCaption(Label caption, string text, int top)
        {
            caption.RightToLeft = RightToLeft.No;
            caption.AutoSize = true;
            caption.Text = text;
            caption.Font = new Font("Rubik", 9F, FontStyle.Bold);
            caption.ForeColor = Muted;
            caption.Location = new Point(24, top);
        }

        // سطر "Current: القيمة القديمة" بجانب العنوان
        private void StyleOld(Label oldTitle, Label oldValue, Label caption)
        {
            oldTitle.RightToLeft = RightToLeft.No;
            oldTitle.AutoSize = true;
            oldTitle.Text = "Current:";
            oldTitle.Font = new Font("Rubik", 8.5F);
            oldTitle.ForeColor = Muted;
            oldTitle.Location = new Point(caption.Right + 14, caption.Top + 1);

            oldValue.RightToLeft = RightToLeft.No;
            oldValue.AutoSize = true;
            oldValue.Font = new Font("Rubik", 8.5F, FontStyle.Bold);
            oldValue.ForeColor = BrandDark;
            oldValue.Location = new Point(oldTitle.Right + 2, caption.Top + 1);
        }
    }
}