using Pizza_logic;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmLogin : Form
    {
        private static readonly Color Brand = Color.FromArgb(200, 40, 40);
        private static readonly Color BrandDark = Color.FromArgb(160, 28, 28);

        public frmLogin()
        {
            InitializeComponent();

            clsUIGenericsCode.SetGenericFormStyle(this);
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            StyleLogin();
        }

        // ===== التنسيق (يعمل بعد SetGenericFormStyle حتى لا يتعارض معه) =====
        private void StyleLogin()
        {
            BackColor = Color.White;
            pnlLeft.BackColor = Brand;
            pnlRight.BackColor = Color.White;
            pnlCard.BackColor = Color.White;

            // الأزرار
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = BrandDark;
            btnLogin.FlatAppearance.MouseDownBackColor = BrandDark;
            btnLogin.BackColor = Brand;
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;

            // حقول النص
            foreach (TextBox t in new[] { txtbUserFirstName, txtbUserPassword })
            {
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = new Font("Segoe UI", 12);
                t.Width = 330;
            }

            AcceptButton = btnLogin;   // زر Enter يسجل الدخول
            CenterLeft();
            CenterCard();
        }

        // توسيط مجموعة (الشعار + الاسم + الشعار النصي) عمودياً بالجهة اليسرى
        private void CenterLeft()
        {
            int total = lblLogo.Height + lblTilte.Height + lblSubTitle.Height;
            int top = (pnlLeft.ClientSize.Height - total) / 2;

            foreach (Label l in new[] { lblLogo, lblTilte, lblSubTitle })
            {
                l.Left = 0;
                l.Width = pnlLeft.ClientSize.Width;
                l.Top = top;
                top += l.Height;
            }
        }

        // توسيط البطاقة بالجهة اليمنى
        private void CenterCard()
        {
            pnlCard.Left = (pnlRight.ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (pnlRight.ClientSize.Height - pnlCard.Height) / 2;
        }

        private void pnlLeft_Resize(object sender, EventArgs e) { CenterLeft(); }
        private void pnlRight_Resize(object sender, EventArgs e) { CenterCard(); }

        // ===== تسجيل الدخول =====
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string UserName = txtbUserFirstName.Text.Trim();
            string Password = txtbUserPassword.Text.Trim();

            if (String.IsNullOrEmpty(UserName) || String.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Please enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtbUserFirstName.Focus();
                return;
            }

            int UserID = -1;

            if (!Pizza_logic.User.exists(UserName, Password, ref UserID))
            {
                MessageBox.Show("Invalid username or password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbUserPassword.Clear();
                txtbUserPassword.Focus();
                return;
            }

            this.Hide();
            frmMakeYourPizza frmMakeYourPizza = new frmMakeYourPizza(UserID);
            frmMakeYourPizza.ShowDialog();
            this.Close();
        }

        private void chkbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtbUserPassword.PasswordChar = chkbShowPassword.Checked ? '\0' : '●';
        }
    }
}