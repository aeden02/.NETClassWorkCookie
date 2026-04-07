using System.Diagnostics.Eventing.Reader;

namespace Notes020526
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void price_tab1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CalcPrice_Btn_Click(object sender, EventArgs e)
        {
            double result = 0;
            double price = 0;
            int qty = 0;

            price = Convert.ToDouble(Price_Txt.Text);
            qty = Convert.ToInt32(Qty_Txtbx.Text);

            result = price * qty;

            Result_Txtbx.Text = result.ToString("C");

            Result_Txt.Visible = true;
            Result_Txtbx.Visible = true;
        }

        private void CalcTotal_Btn_Click(object sender, EventArgs e)
        {
            double result = 0;
            double num1 = Convert.ToDouble(val1_txtbx.Text);
            double num2 = Convert.ToDouble(val2_txtbx.Text);

            if (Operator_CB.SelectedIndex == -1)
            {
                //use the radio buttons 
                if (Add_RB.Checked == true)
                {
                    result = num1 + num2;
                }
                else if (Sub_RB.Checked == true)
                {
                    result = num1 - num2;
                }
            }
            else if (Operator_CB.SelectedIndex == 0)
            {

                result = num1 / num2;
            }
            else if (Operator_CB.SelectedIndex == 1)
            {

                result = num1 * num2;
            }


            CalcResult_lbl.Visible = true;
            CalcResult_lbl.Text = result.ToString();
        }

        private void Exit_Btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Reset_Btn_Click(object sender, EventArgs e)
        {
            Price_Txt.Clear(); 
            Qty_Txtbx.Clear();
            Operator_CB.SelectedIndex = -1;
            Add_RB.Checked = false;
            Sub_RB.Checked = false; 
        }
    }
}


