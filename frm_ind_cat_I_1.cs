using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CEB_APP_CALCULATER
{
    public partial class frm_ind_cat_I_1 : Form
    {
        double charge_before_300 = 10.80;
        double charge_after_300 = 12.20;
        double fixed_charge = 600;
        double max_demand_charge = 0;
        double before_300;
        double after_300;
        double total_charge;

        public frm_ind_cat_I_1()
        {
            InitializeComponent();
        }

        private double CalculateTotalWithSscl(double subtotal)
        {
            double sscl = Math.Round((subtotal * 2.5) / 97.5, 2, MidpointRounding.AwayFromZero);
            return Math.Round(subtotal + sscl, 2, MidpointRounding.AwayFromZero);
        }

        private void btn_calculate_Click(object sender, EventArgs e)
        {
            string temp = tb_units.Text.Trim();
            int units_consumed;

            if (int.TryParse(temp, out units_consumed))
            {
                if (units_consumed < 301 && units_consumed >= 0)
                {
                    before_300 = units_consumed * charge_before_300;
                    after_300 = 0;

                    double subtotal = before_300 + after_300 + fixed_charge + max_demand_charge;
                    total_charge = CalculateTotalWithSscl(subtotal);

                    lbl_1.Text = before_300.ToString("0.00");
                    lbl_2.Text = "0.00";
                    lbl_3.Text = fixed_charge.ToString("0.00");
                    lbl_4.Text = total_charge.ToString("0.00");

                    pnl_result.Visible = true;
                    tb_units.Text = "";
                }
                else if (units_consumed > 300)
                {
                    before_300 = 300 * charge_before_300;
                    after_300 = (units_consumed - 300) * charge_after_300;

                    double subtotal = before_300 + after_300 + fixed_charge + max_demand_charge;
                    total_charge = CalculateTotalWithSscl(subtotal);

                    lbl_1.Text = "300 * " + charge_before_300.ToString("0.00") + " = " + before_300.ToString("0.00");
                    lbl_2.Text = after_300.ToString("0.00");
                    lbl_3.Text = fixed_charge.ToString("0.00");
                    lbl_4.Text = total_charge.ToString("0.00");

                    pnl_result.Visible = true;
                    tb_units.Text = "";
                }
                else
                {
                    MessageBox.Show("Please enter a Positive number!", "Negative Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number!", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frm_ind_cat_I_1_Load(object sender, EventArgs e)
        {
            lbl_t_1.Text = charge_before_300.ToString("0.00");
            lbl_t_2.Text = charge_after_300.ToString("0.00");
            lbl_t_3.Text = fixed_charge.ToString("0.00");
            lbl_t_4.Text = max_demand_charge.ToString("0.00");
        }
    }
}