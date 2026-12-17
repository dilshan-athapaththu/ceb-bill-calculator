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
    public partial class frm_hot_cat_H_1 : Form
    {
        double charge = 21.50;
        double fixed_charge = 600;
        double max_demand_charge = 0;
        double chg_forUnita;
        double total_charge;

        public frm_hot_cat_H_1()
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
                if (units_consumed >= 0)
                {
                    chg_forUnita = units_consumed * charge;
                    double subtotal = chg_forUnita + fixed_charge + max_demand_charge;
                    total_charge = CalculateTotalWithSscl(subtotal);

                    lbl_1.Text = chg_forUnita.ToString("0.00");
                    lbl_2.Text = fixed_charge.ToString("0.00");
                    lbl_3.Text = total_charge.ToString("0.00");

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

        private void frm_hot_cat_H_1_Load(object sender, EventArgs e)
        {
            lbl_t_1.Text = charge.ToString("0.00");
            lbl_t_2.Text = fixed_charge.ToString("0.00");
            lbl_t_3.Text = max_demand_charge.ToString("0.00");
        }
    }
}