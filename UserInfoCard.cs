using Pizza_logic;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class miniUserInfoCard : UserControl
    {
        public delegate void DataBackEventHandler(Object sender, User userInfo);
        public event DataBackEventHandler DataBack;

        public event EventHandler EditButtonClicked;

        public miniUserInfoCard()
        {
            InitializeComponent();
        }

        private Pizza_logic.User user;

        // كان ينقصه InitializeComponent، لذلك أضفت : this()
        public miniUserInfoCard(Pizza_logic.User user) : this()
        {
            this.user = user;
        }

        public int ID
        {
            get { return int.Parse(lblUserIDValue.Text); }
            set { lblUserIDValue.Text = value.ToString(); }
        }

        public string UserName
        {
            get { return lblUserNameValue.Text; }
            set { lblUserNameValue.Text = value; }
        }

        public string Password
        {
            get { return lblPasswordValue.Text; }
            set { lblPasswordValue.Text = value; }
        }

        public string Permistions
        {
            get { return lblPermistionValue.Text; }
            set { lblPermistionValue.Text = value; }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditButtonClicked?.Invoke(this, EventArgs.Empty);
            DataBack?.Invoke(this, user);
        }

        // ===================== التنسيق =====================
        private static readonly Color Brand = Color.FromArgb(200, 40, 40);
        private static readonly Color BrandDark = Color.FromArgb(160, 28, 28);
        private static readonly Color Cream = Color.FromArgb(247, 243, 238);
        private static readonly Color TextDark = Color.FromArgb(45, 45, 45);
        private static readonly Color Muted = Color.FromArgb(120, 120, 120);
        private static readonly Color SoftRed = Color.FromArgb(255, 235, 235);

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode) StyleCard();   // لا يغيّر شكل الـ Designer
        }

        private void StyleCard()
        {
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            StyleHeader();

            // الحقول على اليسار: عنوان صغير + قيمة كبيرة
            StyleRow(lblUserNameTitle, "USER NAME", lblUserNameValue, 84);
            StyleRow(lblPasswordTitle, "PASSWORD", lblPasswordValue, 150);
            StyleRow(lblPermistionTitle, "PERMISSIONS", lblPermistionValue, 216);

            // خط فاصل بين الحقول والصورة
            Controls.Add(new Panel { BackColor = Color.Gainsboro, Bounds = new Rectangle(384, 84, 1, 222) });

            StyleRightSide();
        }

        // الشريط الأحمر العلوي + رقم المستخدم
        private void StyleHeader()
        {
            Panel header = new Panel { BackColor = Brand, Dock = DockStyle.Top, Height = 64 };
            Controls.Add(header);
            header.Controls.Add(lblTilte);
            header.Controls.Add(lblUserIDTitle);
            header.Controls.Add(lblUserIDValue);

            lblTilte.AutoSize = true;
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
            lblUserIDTitle.SetBounds(Width - 24 - 110, 8, 110, 18);
            lblUserIDTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lblUserIDValue.RightToLeft = RightToLeft.No;
            lblUserIDValue.AutoSize = false;
            lblUserIDValue.Font = new Font("Rubik", 16F, FontStyle.Bold);
            lblUserIDValue.ForeColor = Color.White;
            lblUserIDValue.BackColor = Color.Transparent;
            lblUserIDValue.TextAlign = ContentAlignment.MiddleRight;
            lblUserIDValue.SetBounds(Width - 24 - 110, 26, 110, 30);
            lblUserIDValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void StyleRow(Label caption, string text, Label value, int top)
        {
            caption.RightToLeft = RightToLeft.No;
            caption.AutoSize = true;
            caption.Text = text;
            caption.Font = new Font("Rubik", 9F, FontStyle.Bold);
            caption.ForeColor = Muted;
            caption.Location = new Point(24, top);

            value.RightToLeft = RightToLeft.No;
            value.AutoSize = false;
            value.AutoEllipsis = true;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.Font = new Font("Rubik", 14F, FontStyle.Bold);
            value.ForeColor = TextDark;
            value.SetBounds(24, top + 20, 340, 30);
        }

        // الصورة + نص التلميح + زر التعديل
        private void StyleRightSide()
        {
            picUser.SetBounds(408, 80, 200, 140);
            picUser.SizeMode = PictureBoxSizeMode.Zoom;
            picUser.BackColor = Cream;
            picUser.BorderStyle = BorderStyle.FixedSingle;

            label1.RightToLeft = RightToLeft.No;
            label1.AutoSize = false;
            label1.Text = "Click to select a picture";
            label1.Font = new Font("Rubik", 8.5F, FontStyle.Italic);
            label1.ForeColor = Muted;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.SetBounds(408, 224, 200, 22);

            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatAppearance.MouseOverBackColor = BrandDark;
            btnEdit.FlatAppearance.MouseDownBackColor = BrandDark;
            btnEdit.BackColor = Brand;
            btnEdit.ForeColor = Color.White;
            btnEdit.Font = new Font("Rubik", 11F, FontStyle.Bold);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.SetBounds(408, 262, 200, 44);
        }
    }
}