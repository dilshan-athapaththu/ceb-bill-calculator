using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CEB_APP_CALCULATER
{
    public partial class Dashboard : Form
    {
        private Form activeForm = null;
        private Button _activeNavButton = null;

        private readonly Color _navDefaultColor = Color.FromArgb(42, 46, 55);
        private readonly Color _navHoverColor = Color.FromArgb(58, 63, 76);
        private readonly Color _navActiveColor = Color.FromArgb(76, 56, 156);
        private readonly Color _accentCyan = Color.FromArgb(24, 212, 228);
        private readonly Color _accentAmber = Color.FromArgb(251, 191, 36);

        public Dashboard()
        {
            InitializeComponent();
            ConfigureNavButtonEffects();
            AttachSidebarTariffBadge();
            this.Resize += Dashboard_Resize;
        }

        private IEnumerable<Button> GetCategoryButtons()
        {
            return new[]
            {
                btn_ind_cat_i_1,
                btn_gen_cat_GP_1,
                btn_hot_cat_H_1,
                btn_gov_GV_1,
                btn_cal,
                btn_billrate,
                btn_rel_cat_R_1
            };
        }

        private void ConfigureNavButtonEffects()
        {
            foreach (Button btn in GetCategoryButtons())
            {
                if (btn == null) continue;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = _navDefaultColor;
                btn.ForeColor = Color.FromArgb(232, 236, 242);
                btn.Cursor = Cursors.Hand;

                btn.MouseEnter -= NavButton_MouseEnter;
                btn.MouseLeave -= NavButton_MouseLeave;
                btn.MouseEnter += NavButton_MouseEnter;
                btn.MouseLeave += NavButton_MouseLeave;
            }
        }

        private void AttachSidebarTariffBadge()
        {
            Control leftPanel = Controls.Find("pnl_left", true).Length > 0
                ? Controls.Find("pnl_left", true)[0]
                : (Controls.Find("panel1", true).Length > 0
                    ? Controls.Find("panel1", true)[0]
                    : null);

            if (leftPanel == null || leftPanel.Controls["pnlTariffFooter"] != null) return;

            Panel footerPanel = new Panel
            {
                Name = "pnlTariffFooter",
                Dock = DockStyle.Bottom,
                Height = 74,
                BackColor = Color.FromArgb(26, 30, 40),
                Padding = new Padding(12, 6, 12, 6)
            };

            Panel topLine = new Panel
            {
                Dock = DockStyle.Top,
                Height = 2,
                BackColor = _accentCyan
            };

            Label lblCreator = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 20,
                ForeColor = _accentCyan,
                BackColor = Color.FromArgb(20, 45, 58),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = "➤ Created by Dilshan Athapaththu",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0)
            };

            Label lblFooter = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = _accentAmber,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = "May 2026 PUCSL Tariff\nIncludes 2.5% SSCL",
                TextAlign = ContentAlignment.MiddleLeft
            };

            footerPanel.Controls.Add(lblFooter);
            footerPanel.Controls.Add(lblCreator);
            footerPanel.Controls.Add(topLine);
            leftPanel.Controls.Add(footerPanel);
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn != _activeNavButton)
            {
                btn.BackColor = _navHoverColor;
            }
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn != _activeNavButton)
            {
                btn.BackColor = _navDefaultColor;
            }
        }

        private void SetActiveNavButton(Button clickedButton)
        {
            foreach (Button btn in GetCategoryButtons())
            {
                if (btn != null)
                {
                    btn.BackColor = _navDefaultColor;
                    btn.Font = new Font(btn.Font, FontStyle.Regular);
                }
            }

            _activeNavButton = clickedButton;

            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = _navActiveColor;
                _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Bold);
            }
        }

        private void PositionWelcomeCard(Panel card)
        {
            if (pnl_right == null || card == null) return;

            card.Left = Math.Max(20, (pnl_right.ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(20, (pnl_right.ClientSize.Height - card.Height) / 2);
        }

        private void ShowWelcomeCard()
        {
            if (pnl_right == null) return;

            HideWelcomeCard();

            int cardWidth = Math.Min(600, Math.Max(340, pnl_right.ClientSize.Width - 64));
            int cardHeight = 350;

            Panel card = new Panel
            {
                Name = "pnlWelcomeCard",
                Width = cardWidth,
                Height = cardHeight,
                BackColor = Color.FromArgb(40, 44, 54),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel accentBar = new Panel
            {
                Width = 6,
                Dock = DockStyle.Left,
                BackColor = _accentCyan
            };

            Label lblTitle = new Label
            {
                Text = "CEB Bill Calculator",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 20)
            };

            Label lblBadge = new Label
            {
                Text = "2026 TARIFF RATES  •  2.5% SSCL",
                ForeColor = _accentCyan,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 58)
            };

            Panel divider = new Panel
            {
                Width = cardWidth - 62,
                Height = 1,
                BackColor = Color.FromArgb(68, 74, 88),
                Location = new Point(28, 82)
            };

            Label lblDesc = new Label
            {
                Text = "Select a category from the left sidebar to open its calculator or rate chart.\n\n" +
                       "Categories: Industrial (I-1), General (GP-1), Hotel (H-1),\n" +
                       "Government (GV-1), Domestic & Religious (R-1).",
                ForeColor = Color.FromArgb(218, 223, 232),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(28, 96)
            };

            Label lblTariffInfo = new Label
            {
                Name = "lblTariffInfo",
                Text = "Aligned with May 2026 PUCSL Tariff Revision (incl. 2.5% SSCL)",
                ForeColor = Color.FromArgb(145, 228, 242),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                AutoSize = true,
                Location = new Point(28, 205)
            };

            Label lblAuthorHighlight = new Label
            {
                Name = "lblAuthorHighlight",
                Text = "➤ Created by Dilshan Athapaththu",
                ForeColor = _accentAmber,
                BackColor = Color.FromArgb(52, 44, 24),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(28, 234)
            };

            Button btnQuickOpenCalculator = new Button
            {
                Name = "btnQuickOpenCalculator",
                Text = "Open Bill Calculator",
                Width = 205,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = _accentCyan,
                ForeColor = Color.FromArgb(20, 24, 32),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(28, 286)
            };
            btnQuickOpenCalculator.FlatAppearance.BorderSize = 0;
            btnQuickOpenCalculator.Click += (s, e) =>
            {
                if (pnl_btn_submenu != null) pnl_btn_submenu.Visible = true;
                if (pnl_dom_submenu != null) pnl_dom_submenu.Visible = true;
                btn_cal_Click(btn_cal, EventArgs.Empty);
            };

            card.Controls.Add(btnQuickOpenCalculator);
            card.Controls.Add(lblAuthorHighlight);
            card.Controls.Add(lblTariffInfo);
            card.Controls.Add(lblDesc);
            card.Controls.Add(divider);
            card.Controls.Add(lblBadge);
            card.Controls.Add(lblTitle);
            card.Controls.Add(accentBar);

            pnl_right.Controls.Add(card);
            PositionWelcomeCard(card);
            card.BringToFront();
        }

        private void HideWelcomeCard()
        {
            if (pnl_right == null) return;

            var existingCard = pnl_right.Controls["pnlWelcomeCard"];
            if (existingCard != null)
            {
                pnl_right.Controls.Remove(existingCard);
                existingCard.Dispose();
            }
        }

        private void Dashboard_Resize(object sender, EventArgs e)
        {
            if (pnl_right == null) return;

            Panel welcomeCard = pnl_right.Controls["pnlWelcomeCard"] as Panel;
            if (welcomeCard != null)
            {
                welcomeCard.Width = Math.Min(600, Math.Max(340, pnl_right.ClientSize.Width - 64));
                Panel divider = welcomeCard.Controls.OfType<Panel>()
                    .FirstOrDefault(p => p.Height == 1);
                if (divider != null)
                {
                    divider.Width = welcomeCard.Width - 62;
                }
                PositionWelcomeCard(welcomeCard);
            }
        }

        private void customdesign()
        {
            pnl_btn_submenu.Visible = false;
            pnl_dom_submenu.Visible = false;
        }

        private void showsubmenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hidesubmenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        private void hidesubmenu()
        {
            if (pnl_btn_submenu.Visible == true)
            {
                pnl_btn_submenu.Visible = false;
            }
        }

        private void showsubmenu1(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hidesubmenu1();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        private void hidesubmenu1()
        {
            if (pnl_dom_submenu.Visible == true)
            {
                pnl_dom_submenu.Visible = false;
            }
        }

        private void openChildForm(Form childForm)
        {
            HideWelcomeCard();

            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            ApplyDarkThemeToChildForm(childForm);

            pnl_right.Controls.Add(childForm);
            pnl_right.Tag = childForm;
            childForm.BringToFront();

            childForm.Show();
        }

        private void ApplyDarkThemeToChildForm(Control container)
        {
            if (container == null) return;

            Color formDarkBg = Color.FromArgb(30, 34, 44);
            Color panelDarkBg = Color.FromArgb(38, 42, 54);
            Color lightText = Color.FromArgb(232, 236, 242);

            if (container is Form)
            {
                container.BackColor = formDarkBg;
                container.ForeColor = lightText;
            }
            else if (container is Panel)
            {
                if (container.BackColor == Color.White ||
                    container.BackColor == SystemColors.Control ||
                    container.BackColor == SystemColors.Window)
                {
                    container.BackColor = panelDarkBg;
                }
            }
            else if (container is Label)
            {
                if (container.ForeColor == Color.Black ||
                    container.ForeColor == SystemColors.ControlText)
                {
                    container.ForeColor = lightText;
                }

                if (container.BackColor == Color.White ||
                    container.BackColor == SystemColors.Control)
                {
                    container.BackColor = Color.Transparent;
                }
            }
            else if (container is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = _accentCyan;
                btn.ForeColor = Color.FromArgb(20, 24, 32);
                btn.Cursor = Cursors.Hand;
            }

            foreach (Control child in container.Controls)
            {
                ApplyDarkThemeToChildForm(child);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoadLogoImage()
        {
            string logoPath = Path.Combine(Application.StartupPath, "ceb_logo.jpeg");
            if (File.Exists(logoPath))
            {
                pictureBox1.Image = Image.FromFile(logoPath);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            customdesign();
            LoadLogoImage();
            ShowWelcomeCard();
        }

        private void btn_billcalaculater_Click(object sender, EventArgs e)
        {
            showsubmenu(pnl_btn_submenu);
        }

        private void btn_dom_cat_1_Click(object sender, EventArgs e)
        {
            showsubmenu1(pnl_dom_submenu);
        }

        private void btn_ind_cat_i_1_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_ind_cat_I_1());
        }

        private void btn_gen_cat_GP_1_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_gen_cat_GP_1());
        }

        private void btn_hot_cat_H_1_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_hot_cat_H_1());
        }

        private void btn_gov_GV_1_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_gov_cat_GV_1());
        }

        private void btn_cal_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_dom_cal());
        }

        private void btn_billrate_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_dom_billrate());
        }

        private void btn_rel_cat_R_1_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(sender as Button);
            openChildForm(new frm_rel_cat_R_1());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}