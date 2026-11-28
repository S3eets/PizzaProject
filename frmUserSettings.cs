using Pizza_logic;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmUserSettings : Form
    {
        public frmUserSettings()
        {
            InitializeComponent();

            clsUIGenericsCode.SetGenericFormStyle(this);
            StyleSettingsForm();

            OwnUserInfoControl.EditButtonClicked += OwnUserInfoControl_EditButtonClicked;
        }

        private int _UserID;
        private Pizza_logic.User _user;

        public frmUserSettings(int UserID) : this()
        {
            this._UserID = UserID;
        }

        // ===== التنسيق =====
        private void StyleSettingsForm()
        {
            BackColor = Color.FromArgb(247, 243, 238);   // خلفية كريمية تبرز البطاقة البيضاء
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(662, 392);

            // حجم البطاقة الأصلي وتوسيطها داخل الفورم
            OwnUserInfoControl.Size = new Size(632, 342);
            OwnUserInfoControl.Location = new Point(
                (ClientSize.Width - OwnUserInfoControl.Width) / 2,
                (ClientSize.Height - OwnUserInfoControl.Height) / 2);
        }

        // ===== عرض البيانات =====
        private void ShowUserInfo(User user)
        {
            OwnUserInfoControl.ID = user.Info.ID;
            OwnUserInfoControl.UserName = user.Info.UserName;
            OwnUserInfoControl.Password = user.Info.Password;
            OwnUserInfoControl.Permistions = user.Info.Permistions.ToString(); // كان لا يُعرض أبداً
        }

        private void frmUserSettings_Load(object sender, EventArgs e)
        {
            _user = Pizza_logic.User.Find(_UserID);

            if (_user != null)
                ShowUserInfo(_user);
        }

        private void OwnUserInfoControl_EditButtonClicked(object sender, EventArgs eventArgs)
        {
            if (_user == null)
                return;

            frmMiniEditUser minEditUser = new frmMiniEditUser(_user);
            minEditUser.DataBack += UserInfoCard_DataBack;
            minEditUser.ShowDialog(this);
        }

        private void UserInfoCard_DataBack(object sender, User userInfo)
        {
            ShowUserInfo(userInfo);
        }
    }
}