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
    public partial class frm_dom_billrate : Form
    {
        // PUCSL Domestic Tariff (Effective 11 May 2026) - Consumption 0-60 kWh/month
        double charge_0_30_if_below_60kWh = 5.00;
        double charge_31_60_if_below_60kWh = 9.00;

        double fixed_charge_0_30_if_below_60kWh = 80.00;
        double fixed_charge_31_60_if_below_60kWh = 210.00;

        // PUCSL Domestic Tariff (Effective 11 May 2026) - Consumption above 60 kWh/month
        double charge_0_60_if_above_60kWh = 14.00;
        double charge_61_90_if_above_60kWh = 20.00;
        double charge_91_120_if_above_60kWh = 28.00;
        double charge_121_180_if_above_60kWh = 44.00;
        double charge_above_180_kWh = 100.00;

        double fixed_charge_0_60_if_above_60kWh = 0.00;
        double fixed_charge_61_90_if_above_60kWh = 400.00;
        double fixed_charge_91_120_if_above_60kWh = 1000.00;
        double fixed_charge_121_180_if_above_60kWh = 1500.00;
        double fixed_charge_above_180_kWh = 2500.00;

        public frm_dom_billrate()
        {
            InitializeComponent();
        }

        private void frm_dom_billrate_Load(object sender, EventArgs e)
        {
            lbl_t1_1.Text = charge_0_30_if_below_60kWh.ToString("0.00");
            lbl_t1_2.Text = charge_31_60_if_below_60kWh.ToString("0.00");
            lbl_t1_3.Text = fixed_charge_0_30_if_below_60kWh.ToString("0.00");
            lbl_t1_4.Text = fixed_charge_31_60_if_below_60kWh.ToString("0.00");

            lbl_t2_1.Text = charge_0_60_if_above_60kWh.ToString("0.00");
            lbl_t2_2.Text = charge_61_90_if_above_60kWh.ToString("0.00");
            lbl_t2_3.Text = charge_91_120_if_above_60kWh.ToString("0.00");
            lbl_t2_4.Text = charge_121_180_if_above_60kWh.ToString("0.00");
            lbl_t2_5.Text = charge_above_180_kWh.ToString("0.00");

            lbl_t2_6.Text = fixed_charge_0_60_if_above_60kWh.ToString("0.00");
            lbl_t2_7.Text = fixed_charge_61_90_if_above_60kWh.ToString("0.00");
            lbl_t2_8.Text = fixed_charge_91_120_if_above_60kWh.ToString("0.00");
            lbl_t2_9.Text = fixed_charge_121_180_if_above_60kWh.ToString("0.00");
            lbl_t2_10.Text = fixed_charge_above_180_kWh.ToString("0.00");
        }
    }
}