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
    public partial class frm_rel_cat_R_1 : Form
    {
        // PUCSL Religious & Charitable (R-1) rates (May 2026)
        double rate_0_30 = 4.50;
        double rate_31_90 = 4.50;
        double rate_91_120 = 8.00;
        double rate_121_180 = 19.00;

        double rate_above180_first180 = 11.80;
        double rate_above180_extra = 35.00;

        double fixed_0_30 = 75.00;
        double fixed_31_90 = 200.00;
        double fixed_91_120 = 350.00;
        double fixed_121_180 = 1300.00;
        double fixed_above_180 = 2000.00;

        double charge_0_30;
        double charge_31_90;
        double charge_91_120;
        double charge_121_180;
        double charge_above_180;
        double total_charge;

        public frm_rel_cat_R_1()
        {
            InitializeComponent();
        }

        private double CalculateTotalWithSscl(double subtotal)
        {
            double sscl = Math.Round((subtotal * 2.5) / 97.5, 2, MidpointRounding.AwayFromZero);
            return Math.Round(subtotal + sscl, 2, MidpointRounding.AwayFromZero);
        }

        private void ResetSlabs()
        {
            charge_0_30 = 0;
            charge_31_90 = 0;
            charge_91_120 = 0;
            charge_121_180 = 0;
            charge_above_180 = 0;
        }

        private void DisplayResults(double fixedCharge)
        {
            lbl_1.Text = charge_0_30.ToString("0.00");
            lbl_2.Text = charge_31_90.ToString("0.00");
            lbl_3.Text = charge_91_120.ToString("0.00");
            lbl_4.Text = charge_121_180.ToString("0.00");
            lbl_5.Text = charge_above_180.ToString("0.00");
            lbl_6.Text = fixedCharge.ToString("0.00");
            lbl_7.Text = total_charge.ToString("0.00");
        }

        private void btn_calculate_Click(object sender, EventArgs e)
        {
            string temp = tb_units.Text.Trim();
            if (int.TryParse(temp, out int units_consumed))
            {
                if (units_consumed >= 0)
                {
                    ResetSlabs();
                    double fixedCharge = 0;

                    if (units_consumed <= 30)
                    {
                        charge_0_30 = units_consumed * rate_0_30;
                        fixedCharge = fixed_0_30;
                    }
                    else if (units_consumed <= 90)
                    {
                        charge_0_30 = 30 * rate_0_30;
                        charge_31_90 = (units_consumed - 30) * rate_31_90;
                        fixedCharge = fixed_31_90;
                    }
                    else if (units_consumed <= 120)
                    {
                        charge_0_30 = 30 * rate_0_30;
                        charge_31_90 = 60 * rate_31_90;
                        charge_91_120 = (units_consumed - 90) * rate_91_120;
                        fixedCharge = fixed_91_120;
                    }
                    else if (units_consumed <= 180)
                    {
                        charge_0_30 = 30 * rate_0_30;
                        charge_31_90 = 60 * rate_31_90;
                        charge_91_120 = 30 * rate_91_120;
                        charge_121_180 = (units_consumed - 120) * rate_121_180;
                        fixedCharge = fixed_121_180;
                    }
                    else
                    {
                        charge_0_30 = 180 * rate_above180_first180;
                        charge_above_180 = (units_consumed - 180) * rate_above180_extra;
                        fixedCharge = fixed_above_180;
                    }

                    double subtotal = charge_0_30 + charge_31_90 + charge_91_120 + charge_121_180 + charge_above_180 + fixedCharge;
                    total_charge = CalculateTotalWithSscl(subtotal);

                    DisplayResults(fixedCharge);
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

        private void frm_rel_cat_R_1_Load(object sender, EventArgs e)
        {
            lbl_t_1.Text = rate_0_30.ToString("0.00");
            lbl_t_2.Text = rate_31_90.ToString("0.00");
            lbl_t_3.Text = rate_91_120.ToString("0.00");
            lbl_t_4.Text = rate_121_180.ToString("0.00");
            lbl_t_5.Text = rate_above180_extra.ToString("0.00");

            lbl_t_6.Text = fixed_0_30.ToString("0.00");
            lbl_t_7.Text = fixed_31_90.ToString("0.00");
            lbl_t_8.Text = fixed_91_120.ToString("0.00");
            lbl_t_9.Text = fixed_121_180.ToString("0.00");
            lbl_t_10.Text = fixed_above_180.ToString("0.00");
        }
    }
}