using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmPizzaHisotry : Form
    {
        public frmPizzaHisotry()
        {
            InitializeComponent();

            clsUIGenericsCode.SetGenericFormStyle(this);
            StyleHistoryForm();
        }

        // ===================== التنسيق =====================
        private static readonly Color Brand = Color.FromArgb(200, 40, 40);
        private static readonly Color BrandDark = Color.FromArgb(160, 28, 28);
        private static readonly Color Cream = Color.FromArgb(247, 243, 238);
        private static readonly Color TextDark = Color.FromArgb(45, 45, 45);
        private static readonly Color Muted = Color.FromArgb(120, 120, 120);
        private static readonly Color SoftRed = Color.FromArgb(255, 235, 235);

        private readonly Label lblCount = new Label();

        private void StyleHistoryForm()
        {
            BackColor = Cream;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(930, 589);

            // --- الشريط الأحمر العلوي: العنوان + زر Close ---
            Panel header = new Panel { BackColor = Brand, Dock = DockStyle.Top, Height = 80 };
            Controls.Add(header);
            header.Controls.Add(lblOrderHistory);
            header.Controls.Add(btnCloseForm);

            lblOrderHistory.AutoSize = true;
            lblOrderHistory.Font = new Font("Script MT Bold", 30F, FontStyle.Bold);
            lblOrderHistory.ForeColor = Color.White;
            lblOrderHistory.BackColor = Color.Transparent;
            lblOrderHistory.Location = new Point(24, (header.Height - lblOrderHistory.Height) / 2);

            btnCloseForm.FlatStyle = FlatStyle.Flat;
            btnCloseForm.FlatAppearance.BorderSize = 0;
            btnCloseForm.FlatAppearance.MouseOverBackColor = SoftRed;
            btnCloseForm.FlatAppearance.MouseDownBackColor = SoftRed;
            btnCloseForm.UseVisualStyleBackColor = false;
            btnCloseForm.BackColor = Color.White;
            btnCloseForm.ForeColor = Brand;
            btnCloseForm.Font = new Font("Rubik", 10F, FontStyle.Bold);
            btnCloseForm.Cursor = Cursors.Hand;
            btnCloseForm.SetBounds(ClientSize.Width - 24 - 110, 20, 110, 40);
            btnCloseForm.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // --- صف البحث ---
            Label caption = new Label
            {
                Text = "SEARCH BY PIZZA ID",
                AutoSize = true,
                Font = new Font("Rubik", 9F, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Location = new Point(24, 98)
            };
            Controls.Add(caption);

            txtbFindValue.Multiline = false;
            txtbFindValue.BorderStyle = BorderStyle.FixedSingle;
            txtbFindValue.Font = new Font("Segoe UI", 11F);
            txtbFindValue.SetBounds(24, 120, 160, 30);

            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.FlatAppearance.BorderSize = 0;
            btnFind.FlatAppearance.MouseOverBackColor = BrandDark;
            btnFind.FlatAppearance.MouseDownBackColor = BrandDark;
            btnFind.UseVisualStyleBackColor = false;
            btnFind.BackColor = Brand;
            btnFind.ForeColor = Color.White;
            btnFind.Font = new Font("Rubik", 10F, FontStyle.Bold);
            btnFind.Cursor = Cursors.Hand;
            btnFind.SetBounds(194, 120, 150, 30);
            btnFind.Text = "Find Order";

            AcceptButton = btnFind;   // Enter يبحث

            // عدّاد الطلبات على اليمين
            lblCount.AutoSize = false;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.Font = new Font("Rubik", 10F, FontStyle.Bold);
            lblCount.ForeColor = BrandDark;
            lblCount.BackColor = Color.Transparent;
            lblCount.Text = "Orders: 0";
            lblCount.SetBounds(ClientSize.Width - 24 - 220, 120, 220, 30);
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(lblCount);

            // --- الجدول ---
            dgViewPizzasHisotry.SetBounds(24, 168, ClientSize.Width - 48, ClientSize.Height - 168 - 24);
            dgViewPizzasHisotry.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Cream;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.Gainsboro;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // العناوين
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Brand;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Brand;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Rubik", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // الصفوف
            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 224);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 248, 246);

            // عناوين الأعمدة وعرضها النسبي
            SetColumn(dgv, "PizzaID", "Pizza ID", 60);
            SetColumn(dgv, "TotalPizza", "Total Pizza", 70);
            SetColumn(dgv, "Toppings", "Toppings", 220);
            SetColumn(dgv, "Size", "Size", 80);
            SetColumn(dgv, "CrustType", "Crust Type", 100);
            SetColumn(dgv, "WhereToEat", "Where To Eat", 100);

            // Toppings نص طويل: محاذاة يسار والتفاف
            if (dgv.Columns.Contains("Toppings"))
            {
                DataGridViewColumn c = dgv.Columns["Toppings"];
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                c.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
                dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void SetColumn(DataGridView dgv, string name, string header, float weight)
        {
            if (!dgv.Columns.Contains(name)) return;
            dgv.Columns[name].HeaderText = header;
            dgv.Columns[name].FillWeight = weight;
        }

        private void UpdateCount()
        {
            lblCount.Text = "Orders: " + _dataTable.DefaultView.Count;
        }

        // ===================== المنطق =====================
        private DataTable _dataTable = new DataTable();

        private DataTable InitDataGridViewPizzasHistory()
        {
            _dataTable.Columns.Add("PizzaID", typeof(int));
            _dataTable.Columns.Add("TotalPizza", typeof(int));
            _dataTable.Columns.Add("Toppings", typeof(string));
            _dataTable.Columns.Add("Size", typeof(string));
            _dataTable.Columns.Add("CrustType", typeof(string));
            _dataTable.Columns.Add("WhereToEat", typeof(string));

            return Pizza_logic.Pizza.GetPizzas(ref _dataTable);
        }

        private ComboBox InitSotredByComboBox()
        {
            ComboBox comboBox = new ComboBox();

            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox.Items.Insert(0, "Sort By?");
            comboBox.Items.Insert(1, "PizzaID");
            comboBox.Items.Insert(2, "TotalPizza"); ;
            comboBox.SelectedIndex = 0;

            return comboBox;
        }

        private void frmPizzaHisotry_Load(object sender, EventArgs e)
        {
            dgViewPizzasHisotry.DataSource = InitDataGridViewPizzasHistory();
            StyleDataGridView(dgViewPizzasHisotry);
            UpdateCount();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string text = txtbFindValue.Text.Trim();

            if (text == "")
            {
                _dataTable.DefaultView.RowFilter = "";   // الحقل فارغ: رجّع كل الطلبات بدون رسالة خطأ
            }
            else if (int.TryParse(text, out int id))
            {
                _dataTable.DefaultView.RowFilter = $"PizzaID = {id}";
            }
            else
            {
                _dataTable.DefaultView.RowFilter = "";
                MessageBox.Show("Please enter a valid numeric Pizza ID.", "Wrong Enter",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbFindValue.Focus();
                txtbFindValue.SelectAll();
            }

            UpdateCount();
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}