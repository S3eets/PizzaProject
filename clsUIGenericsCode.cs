using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public class clsUIGenericsCode
    {
        public static void SetGenericFormStyle(Form form)
        {
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.StartPosition = FormStartPosition.CenterScreen;
        }


        public static readonly Color Brand = Color.FromArgb(178, 34, 34);
        public static readonly Color BrandDark = Color.FromArgb(139, 26, 26);
        public static readonly Color Cream = Color.FromArgb(154, 179, 209); // نفس أزرقك الحالي

        public static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = BrandDark;
            btn.BackColor = Brand;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 12);
        }

    }
}
