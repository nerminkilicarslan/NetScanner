using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NetScanner
{
    public partial class LoginForm : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public LoginForm()
        {
            InitializeComponent();
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            var mor = Color.FromArgb(103, 58, 183);
            var koyuMor = Color.FromArgb(81, 45, 168);
            var lila = Color.FromArgb(232, 221, 255);

            this.BackColor = lila;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Font = new Font("Segoe UI", 12F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            int panelWidth = 370;
            int panelHeight = 250;

            Panel panel = new Panel();
            panel.Width = panelWidth;
            panel.Height = panelHeight;
            panel.BackColor = Color.FromArgb(246, 240, 255);
            panel.Left = (this.ClientSize.Width - panel.Width) / 2;
            panel.Top = (this.ClientSize.Height - panel.Height) / 2;
            panel.Anchor = AnchorStyles.None;
            this.Controls.Add(panel);

            Label lblBaslik = new Label();
            lblBaslik.Text = "NetScanner Giriş";
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = mor;
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblBaslik.Width = panel.Width;
            lblBaslik.Left = 0;
            lblBaslik.Top = 18;
            panel.Controls.Add(lblBaslik);

            Label lblKullanici = new Label();
            lblKullanici.Text = "Kullanıcı Adı:";
            lblKullanici.ForeColor = koyuMor;
            lblKullanici.Font = new Font("Segoe UI", 11F);
            lblKullanici.Top = 70;
            lblKullanici.Left = 35;
            lblKullanici.Width = 110;
            panel.Controls.Add(lblKullanici);

            TextBox txtKullanici = new TextBox();
            txtKullanici.Width = 160;
            txtKullanici.Left = 150;
            txtKullanici.Top = 66;
            txtKullanici.Font = new Font("Segoe UI", 12F);
            txtKullanici.BackColor = Color.White;
            txtKullanici.ForeColor = mor;
            panel.Controls.Add(txtKullanici);

            Label lblSifre = new Label();
            lblSifre.Text = "Şifre:";
            lblSifre.ForeColor = koyuMor;
            lblSifre.Font = new Font("Segoe UI", 11F);
            lblSifre.Top = 112;
            lblSifre.Left = 35;
            lblSifre.Width = 110;
            panel.Controls.Add(lblSifre);

            TextBox txtSifre = new TextBox();
            txtSifre.Width = 160;
            txtSifre.Left = 150;
            txtSifre.Top = 108;
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.UseSystemPasswordChar = true;
            txtSifre.BackColor = Color.White;
            txtSifre.ForeColor = mor;
            panel.Controls.Add(txtSifre);

            Button btnGiris = new Button();
            btnGiris.Text = "Giriş";
            btnGiris.Width = 140;
            btnGiris.Height = 38;
            btnGiris.Left = (panel.Width - btnGiris.Width) / 2;
            btnGiris.Top = 165;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.BackColor = mor;
            btnGiris.ForeColor = Color.White;
            btnGiris.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, btnGiris.Width, btnGiris.Height, 22, 22));
            btnGiris.Click += (s, ev) =>
            {
                string kullaniciAdi = txtKullanici.Text.Trim();
                string sifre = txtSifre.Text;
                if (kullaniciAdi == "admin" && sifre == "1234")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            btnGiris.MouseEnter += (s, ev) => btnGiris.BackColor = koyuMor;
            btnGiris.MouseLeave += (s, ev) => btnGiris.BackColor = mor;
            panel.Controls.Add(btnGiris);
        }
    }
}
