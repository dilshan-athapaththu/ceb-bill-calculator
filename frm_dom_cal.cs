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
    public partial class frm_dom_cal : Form
    {
        // PUCSL Domestic Tariff (Effective 11 May 2026) - 0 to 60 kWh
        double charge_0_30_if_below_60kWh = 5.00;
        double charge_31_60_if_below_60kWh = 9.00;

        double fixed_charge_0_30_if_below_60kWh = 80.00;
        double fixed_charge_31_60_if_below_60kWh = 210.00;

        // PUCSL Domestic Tariff (Effective 11 May 2026) - Above 60 kWh
        double charge_0_60_if_above_60kWh = 14.00;
        double charge_61_90_if_above_60kWh = 20.00;
        double charge_91_120_if_above_60kWh = 28.00;
        double charge_121_180_if_above_60kWh = 44.00;
        double charge_0_180_if_above_180kWh = 32.50;
        double charge_180_infinity_if_above_60kWh = 100.00;

        double fixed_charge_61_90_if_above_60kWh = 400.00;
        double fixed_charge_91_120_if_above_60kWh = 1000.00;
        double fixed_charge_121_180_if_above_60kWh = 1500.00;
        double fixed_charge_180_infinity_if_above_60kWh = 2500.00;

        double charge_0_30;
        double charge_31_60;
        double charge_61_90;
        double charge_91_120;
        double charge_121_180;
        double charge_above_180;
        double total_charge;

        public frm_dom_cal()
        {
            InitializeComponent();
            tb_units.Enter += tb_units_Enter;
        }

        private void tb_units_Enter(object sender, EventArgs e)
        {
            if (tb_units.Text.Trim() == "0")
            {
                tb_units.Clear();
            }
        }

        private double CalculateTotalWithSscl(double energyTotal, double fixedCharge)
        {
            double subtotal = energyTotal + fixedCharge;
            double sscl = Math.Round((subtotal * 2.5) / 97.5, 2, MidpointRounding.AwayFromZero);
            return Math.Round(subtotal + sscl, 2, MidpointRounding.AwayFromZero);
        }

        private void myMethod(double fixedCharge)
        {
            lbl_1.Text = charge_0_30.ToString("0.00");
            lbl_2.Text = charge_31_60.ToString("0.00");
            lbl_3.Text = charge_61_90.ToString("0.00");
            lbl_4.Text = charge_91_120.ToString("0.00");
            lbl_5.Text = charge_121_180.ToString("0.00");
            lbl_6.Text = charge_above_180.ToString("0.00");
            lbl_7.Text = fixedCharge.ToString("0.00");
            lbl_8.Text = total_charge.ToString("0.00");
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void btn_calculate_Click(object sender, EventArgs e)
        {
            string temp = tb_units.Text.Trim();
            int units_consumed;

            if (int.TryParse(temp, out units_consumed))
            {
                if (units_consumed >= 0)
                {
                    // Reset slab amounts before each calculation
                    charge_0_30 = 0;
                    charge_31_60 = 0;
                    charge_61_90 = 0;
                    charge_91_120 = 0;
                    charge_121_180 = 0;
                    charge_above_180 = 0;

                    if (units_consumed <= 60)
                    {
                        if (units_consumed <= 30)
                        {
                            charge_0_30 = units_consumed * charge_0_30_if_below_60kWh;
                            total_charge = CalculateTotalWithSscl(charge_0_30, fixed_charge_0_30_if_below_60kWh);

                            myMethod(fixed_charge_0_30_if_below_60kWh);
                        }
                        else
                        {
                            charge_0_30 = 30 * charge_0_30_if_below_60kWh;
                            charge_31_60 = (units_consumed - 30) * charge_31_60_if_below_60kWh;
                            double energyTotal = charge_0_30 + charge_31_60;
                            total_charge = CalculateTotalWithSscl(energyTotal, fixed_charge_31_60_if_below_60kWh);

                            myMethod(fixed_charge_31_60_if_below_60kWh);
                        }

                        tableLayoutPanel1.Visible = true;
                        tb_units.Text = "";
                    }
                    else
                    {
                        if (units_consumed <= 90)
                        {
                            charge_0_30 = 30 * charge_0_60_if_above_60kWh;
                            charge_31_60 = 30 * charge_0_60_if_above_60kWh;
                            charge_61_90 = (units_consumed - 60) * charge_61_90_if_above_60kWh;

                            double energyTotal = charge_0_30 + charge_31_60 + charge_61_90;
                            total_charge = CalculateTotalWithSscl(energyTotal, fixed_charge_61_90_if_above_60kWh);

                            myMethod(fixed_charge_61_90_if_above_60kWh);
                        }
                        else if (units_consumed <= 120)
                        {
                            charge_0_30 = 30 * charge_0_60_if_above_60kWh;
                            charge_31_60 = 30 * charge_0_60_if_above_60kWh;
                            charge_61_90 = 30 * charge_61_90_if_above_60kWh;
                            charge_91_120 = (units_consumed - 90) * charge_91_120_if_above_60kWh;

                            double energyTotal = charge_0_30 + charge_31_60 + charge_61_90 + charge_91_120;
                            total_charge = CalculateTotalWithSscl(energyTotal, fixed_charge_91_120_if_above_60kWh);

                            myMethod(fixed_charge_91_120_if_above_60kWh);
                        }
                        else if (units_consumed <= 180)
                        {
                            charge_0_30 = 30 * charge_0_60_if_above_60kWh;
                            charge_31_60 = 30 * charge_0_60_if_above_60kWh;
                            charge_61_90 = 30 * charge_61_90_if_above_60kWh;
                            charge_91_120 = 30 * charge_91_120_if_above_60kWh;
                            charge_121_180 = (units_consumed - 120) * charge_121_180_if_above_60kWh;

                            double energyTotal = charge_0_30 + charge_31_60 + charge_61_90 + charge_91_120 + charge_121_180;
                            total_charge = CalculateTotalWithSscl(energyTotal, fixed_charge_121_180_if_above_60kWh);

                            myMethod(fixed_charge_121_180_if_above_60kWh);
                        }
                        else
                        {
                            charge_0_30 = 30 * charge_0_180_if_above_180kWh;
                            charge_31_60 = 30 * charge_0_180_if_above_180kWh;
                            charge_61_90 = 30 * charge_0_180_if_above_180kWh;
                            charge_91_120 = 30 * charge_0_180_if_above_180kWh;
                            charge_121_180 = 60 * charge_0_180_if_above_180kWh;
                            charge_above_180 = (units_consumed - 180) * charge_180_infinity_if_above_60kWh;

                            double energyTotal = charge_0_30 + charge_31_60 + charge_61_90 + charge_91_120 + charge_121_180 + charge_above_180;
                            total_charge = CalculateTotalWithSscl(energyTotal, fixed_charge_180_infinity_if_above_60kWh);

                            myMethod(fixed_charge_180_infinity_if_above_60kWh);
                        }

                        tableLayoutPanel1.Visible = true;
                        tb_units.Text = "";
                    }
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
    }
}