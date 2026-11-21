using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmMakeYourPizza : Form
    {
        public frmMakeYourPizza()
        {
            InitializeComponent();

            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CalcaulteTotalPrice(dynamic Control)
        {
            short rbValue = Convert.ToInt16(Control.Tag);

            if (Control.Checked) 
                lblTotalPriceValue.Tag = (Convert.ToInt32(lblTotalPriceValue.Tag) + rbValue);
            else 
                lblTotalPriceValue.Tag = (Convert.ToInt32(lblTotalPriceValue.Tag) - rbValue);

            lblTotalPriceValue.Text = "$" + Convert.ToString(lblTotalPriceValue.Tag);

        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            lblSizeName.Text = rbSmall.Text;
            CalcaulteTotalPrice(rbSmall);
        }
        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {

            lblSizeName.Text = rbMeduim.Text;
            CalcaulteTotalPrice(rbMeduim);
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {

            lblSizeName.Text = rbLarg.Text;
            CalcaulteTotalPrice(rbLarg);
        }


        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            lblCurstTypeName.Text = rbThinCrust.Text;
            CalcaulteTotalPrice(rbThinCrust);
        }

        private void rbThikCrust_CheckedChanged(object sender, EventArgs e)
        {
            lblCurstTypeName.Text = rbThikCrust.Text;
            CalcaulteTotalPrice(rbThikCrust);
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            lblWhereToEatName.Text = rbEatIn.Text;
            CalcaulteTotalPrice(rbEatIn);
        }

        private void rbEatOut_CheckedChanged(object sender, EventArgs e)
        {

            lblWhereToEatName.Text = rbTakeOut.Text;
            CalcaulteTotalPrice(rbTakeOut);
        }

        List<string> ToppingIteams = new List<string>();

        private void GetToppingsNames(out string ToppingStr)
        {
            ToppingStr = "";
            for (sbyte i = 0; i < ToppingIteams.Count - 1; i++)
            {
                ToppingStr += ToppingIteams[i] + ", ";
            }

            if (ToppingIteams.Count > 0) ToppingStr += ToppingIteams[ToppingIteams.Count - 1] + ".";
        }

        private void AddCheckedRemoveUnchecked(CheckBox checkBox)
        {
            if (checkBox.Checked == true)
                ToppingIteams.Add(checkBox.Text);
            else
                ToppingIteams.Remove(checkBox.Text);
        }

        private void HandalToppingIteam(CheckBox checkBox)
        {
            AddCheckedRemoveUnchecked(checkBox);

            string ToppingsNames;
            GetToppingsNames(out ToppingsNames);
            lblToppingsNames.Text = ToppingsNames;

            CalcaulteTotalPrice(checkBox);
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkExtraChees);
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkMushrooms);
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkTomatoes);
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkOnion);
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkOlives);
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            HandalToppingIteam(chkGreenPeppers);
        }

        private string GetOrderPizza()
        {
            string OrderPizzaStr = "";
            OrderPizzaStr += $"Size        : {lblSizeName.Text}";
            OrderPizzaStr += $"\nCurstType : {lblCurstTypeName.Text}";
            OrderPizzaStr += $"\nWhereToEat: {lblWhereToEatName.Text}";
            OrderPizzaStr += $"\nToppings  : {lblToppingsNames.Text}\n";
            return OrderPizzaStr;
        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
           DialogResult Result = MessageBox.Show("Are you sure you want to Ordered?", "Question", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if(Result == DialogResult.Yes)
            {
                if (Convert.ToInt16(lblTotalPriceValue.Tag) == 0)
                { 
                    MessageBox.Show("You should select Pizza Chooice.","Select Pizza Chooice");
                    return;
                }

                MessageBox.Show(GetOrderPizza(), "Pizza Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlAllContent.Enabled = false;

                ntfyOrderPizza.BalloonTipIcon = ToolTipIcon.Info;
                ntfyOrderPizza.BalloonTipTitle = "Order Successful";
                ntfyOrderPizza.BalloonTipText = "Your Order added to System";
                ntfyOrderPizza.ShowBalloonTip(1000);
            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
           DialogResult Result = MessageBox.Show("Are you sure you want restart?", "Sure?",MessageBoxButtons.YesNo
               ,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);

            if (Result == DialogResult.No) return;

            rbSmall.Checked = false;
            rbMeduim.Checked = false;
            rbLarg.Checked = false;

            rbThinCrust.Checked = false;
            rbThikCrust.Checked = false;

            rbEatIn.Checked = false;
            rbTakeOut.Checked = false;

            chkExtraChees.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPeppers.Checked = false;

            pnlAllContent.Enabled = true;

            MessageBox.Show("The Page Restarted Successfuly.", "Restart The Page");
        }

        private void frmMakeYourPizza_Load(object sender, EventArgs e)
        {
            lblSmallPizzaValue.Text = "$" + rbSmall.Tag.ToString();
            lblLargPizzaValue.Text = "$" + rbLarg.Tag.ToString();
            lblMeduimPizzaValue.Text = "$" + rbMeduim.Tag.ToString();

            lblThinPizzaValue.Text = "$" + rbThinCrust.Tag.ToString();
            lblThikPizzaValue.Text = "$" + rbThikCrust.Tag.ToString();

            lblEatInValue.Text = "$" + rbEatIn.Tag.ToString();
            lblTakeOutValue.Text = "$" + rbTakeOut.Tag.ToString();

            lblToppingsPizzaValue.Text = "All Topping on $" + gbToppings.Tag.ToString();
        }


    }
}