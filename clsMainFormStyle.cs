using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PizzaProject
{
    // ملف تنسيق منفصل: لا يغيّر الـ Designer ولا المنطق
    public partial class frmMakeYourPizza
    {
        private static readonly Color Brand = Color.FromArgb(200, 40, 40);
        private static readonly Color BrandDark = Color.FromArgb(160, 28, 28);
        private static readonly Color Cream = Color.FromArgb(247, 243, 238);
        private static readonly Color TextDark = Color.FromArgb(45, 45, 45);
        private static readonly Color Muted = Color.FromArgb(120, 120, 120);
        private static readonly Color PriceGreen = Color.FromArgb(46, 125, 50);
        private static readonly Color SoftRed = Color.FromArgb(255, 235, 235);

        private void StyleMainForm()
        {
            BackColor = Cream;
            pnlAllContent.BackColor = Color.Transparent;

            StyleHeader();
            StyleCards();
            StyleSummary();
            StyleBottom();
        }

        // ===== الشريط العلوي الأحمر =====
        private void StyleHeader()
        {
            Panel header = new Panel { BackColor = Brand, Dock = DockStyle.Top, Height = 90 };
            Controls.Add(header);

            int w = ClientSize.Width;

            // العنوان بالنص
            header.Controls.Add(lblTilte);
            lblTilte.AutoSize = true;
            lblTilte.Font = new Font("Script MT Bold", 30F, FontStyle.Bold);
            lblTilte.ForeColor = Color.White;
            lblTilte.BackColor = Color.Transparent;
            lblTilte.Location = new Point((w - lblTilte.Width) / 2, (header.Height - lblTilte.Height) / 2);

            // الأزرار الثلاثة
            foreach (Button b in new[] { btnLogout, btnUserSettings, bntPizzaHisotry })
            {
                header.Controls.Add(b);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = SoftRed;
                b.FlatAppearance.MouseDownBackColor = SoftRed;
                b.BackColor = Color.White;
                b.ForeColor = Brand;
                b.Font = new Font("Rubik", 10F, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
            }

            btnLogout.SetBounds(12, 25, 90, 40);
            bntPizzaHisotry.SetBounds(w - 12 - 130, 25, 130, 40);
            btnUserSettings.SetBounds(w - 12 - 130 - 8 - 130, 25, 130, 40);
            btnUserSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bntPizzaHisotry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        // ===== البطاقات البيضاء (Size / Crust / Toppings / Where) =====
        private void StyleCards()
        {
            foreach (GroupBox gb in pnlAllContent.Controls.OfType<GroupBox>())
            {
                gb.BackColor = Color.White;
                gb.ForeColor = BrandDark;
                gb.Font = new Font("Rubik", 11F, FontStyle.Bold);

                foreach (Control c in gb.Controls)
                {
                    c.ForeColor = TextDark;
                    c.Font = new Font("Rubik", 10F);

                    if (c is RadioButton || c is CheckBox)
                    {
                        c.BackColor = Color.White;
                        c.Cursor = Cursors.Hand;
                    }
                }
            }

            // الأسعار بجانب الخيارات
            Label[] prices =
            {
                lblSmallPizzaValue, lblMeduimPizzaValue, lblLargPizzaValue,
                lblThinPizzaValue, lblThikPizzaValue, lblEatInValue, lblTakeOutValue
            };
            foreach (Label p in prices)
            {
                p.Font = new Font("Rubik", 10F, FontStyle.Bold);
                p.ForeColor = PriceGreen;
            }

            // ترتيب الأزرار الدائرية وأسعارها
            ArrangeOptions(new[] { rbSmall, rbMeduim, rbLarg },
                           new[] { lblSmallPizzaValue, lblMeduimPizzaValue, lblLargPizzaValue });
            ArrangeOptions(new[] { rbThinCrust, rbThikCrust },
                           new[] { lblThinPizzaValue, lblThikPizzaValue });
            ArrangeOptions(new[] { rbEatIn, rbTakeOut },
                           new[] { lblEatInValue, lblTakeOutValue });

            // الإضافات (Toppings) بشبكة مرتبة 2×3
            CheckBox[] left = { chkExtraChees, chkMushrooms, chkTomatoes };
            CheckBox[] right = { chkOnion, chkOlives, chkGreenPeppers };
            for (int i = 0; i < 3; i++)
            {
                left[i].Location = new Point(12, 36 + i * 30);
                right[i].Location = new Point(150, 36 + i * 30);
            }

            lblToppingsPizzaValue.Font = new Font("Rubik", 9.5F, FontStyle.Bold);
            lblToppingsPizzaValue.ForeColor = PriceGreen;
            lblToppingsPizzaValue.Location = new Point(12, 124);
        }

        private void ArrangeOptions(RadioButton[] radios, Label[] values)
        {
            foreach (RadioButton r in radios) r.Left = 12;

            int x = radios.Max(r => r.Right) + 10;
            for (int i = 0; i < radios.Length; i++)
            {
                values[i].Left = x;
                values[i].Top = radios[i].Top + (radios[i].Height - values[i].Height) / 2;
            }
        }

        // ===== بطاقة ملخص الطلب =====
        private void StyleSummary()
        {
            Label[] captions = { lblSize, lblToppings, lblCurstType, lblWhereToEat, lblTotalPrice };
            foreach (Label l in captions)
            {
                l.Font = new Font("Rubik", 10F, FontStyle.Bold);
                l.ForeColor = Muted;
            }

            Label[] values = { lblSizeName, lblCurstTypeName, lblWhereToEatName };
            foreach (Label l in values)
            {
                l.Font = new Font("Rubik", 11F, FontStyle.Bold);
                l.ForeColor = TextDark;
            }

            lblToppingsNames.Font = new Font("Rubik", 10F);
            lblToppingsNames.ForeColor = TextDark;

            lblTotalPriceValue.Font = new Font("Rubik", 22F, FontStyle.Bold);
            lblTotalPriceValue.ForeColor = Brand;

            // نفس عمود البداية لكل القيم
            Label[] caps = { lblSize, lblCurstType, lblWhereToEat, lblTotalPrice };
            Label[] vals = { lblSizeName, lblCurstTypeName, lblWhereToEatName, lblTotalPriceValue };
            int x = caps.Max(c => c.Right) + 8;
            for (int i = 0; i < caps.Length; i++)
            {
                vals[i].Left = x;
                vals[i].Top = caps[i].Top + (caps[i].Height - vals[i].Height) / 2;
            }
        }

        // ===== الأسفل: عدد البيتزا + أزرار الطلب =====
        private void StyleBottom()
        {
            nudNumberOfPizza.Location = new Point(12, 104);

            lblNumberOfPizza.AutoSize = true;
            lblNumberOfPizza.Font = new Font("Rubik", 11F);
            lblNumberOfPizza.ForeColor = TextDark;
            lblNumberOfPizza.Left = nudNumberOfPizza.Right + 10;
            lblNumberOfPizza.Top = nudNumberOfPizza.Top + (nudNumberOfPizza.Height - lblNumberOfPizza.Height) / 2;

            // زر الطلب: أحمر ممتلئ
            btnOrderPizza.FlatStyle = FlatStyle.Flat;
            btnOrderPizza.FlatAppearance.BorderSize = 0;
            btnOrderPizza.FlatAppearance.MouseOverBackColor = BrandDark;
            btnOrderPizza.FlatAppearance.MouseDownBackColor = BrandDark;
            btnOrderPizza.BackColor = Brand;
            btnOrderPizza.ForeColor = Color.White;
            btnOrderPizza.Font = new Font("Rubik", 13F, FontStyle.Bold);
            btnOrderPizza.Cursor = Cursors.Hand;

            // زر Reset: أبيض بإطار أحمر
            btnResetForm.FlatStyle = FlatStyle.Flat;
            btnResetForm.FlatAppearance.BorderSize = 2;
            btnResetForm.FlatAppearance.BorderColor = Brand;
            btnResetForm.FlatAppearance.MouseOverBackColor = SoftRed;
            btnResetForm.FlatAppearance.MouseDownBackColor = SoftRed;
            btnResetForm.BackColor = Color.White;
            btnResetForm.ForeColor = Brand;
            btnResetForm.Font = new Font("Rubik", 13F, FontStyle.Bold);
            btnResetForm.Cursor = Cursors.Hand;

            // النص الصغير بالأسفل
            label1.Font = new Font("Rubik", 9F, FontStyle.Italic);
            label1.ForeColor = Muted;
            label1.Location = new Point(12, 490);
        }
    }
}