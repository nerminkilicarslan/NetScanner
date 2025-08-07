namespace NetScanner
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtLokasyonAdi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.dgvLokasyonlar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSubnetler = new System.Windows.Forms.DataGridView();
            this.txtSubnetAdi = new System.Windows.Forms.TextBox();
            this.txtSubnetAdresi = new System.Windows.Forms.TextBox();
            this.btnSubnetSil = new System.Windows.Forms.Button();
            this.btnSubnetEkle = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtIpAdresi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMacAdresi = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtHostName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.dgvBilgisayarlar = new System.Windows.Forms.DataGridView();
            this.btnBilgisayarEkle = new System.Windows.Forms.Button();
            this.btnBilgisayarSil = new System.Windows.Forms.Button();
            this.btnPingAt = new System.Windows.Forms.Button();
            this.btnWOL = new System.Windows.Forms.Button();
            this.btnTaramayiBaslat = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage = new System.Windows.Forms.TabPage();
            this.dgvAgDurumu = new System.Windows.Forms.DataGridView();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtNetMask = new System.Windows.Forms.TextBox();
            this.NetMask = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvUzunSureOffline = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSorgula = new System.Windows.Forms.Button();
            this.cmbOfflineSure = new System.Windows.Forms.ComboBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.dgvLokasyonlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubnetler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilgisayarlar)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgDurumu)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUzunSureOffline)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(101, 46);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(200, 22);
            this.txtAciklama.TabIndex = 0;
            // 
            // txtLokasyonAdi
            // 
            this.txtLokasyonAdi.Location = new System.Drawing.Point(101, 9);
            this.txtLokasyonAdi.Name = "txtLokasyonAdi";
            this.txtLokasyonAdi.Size = new System.Drawing.Size(200, 22);
            this.txtLokasyonAdi.TabIndex = 1;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(313, 8);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(313, 46);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // dgvLokasyonlar
            // 
            this.dgvLokasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLokasyonlar.Location = new System.Drawing.Point(0, 89);
            this.dgvLokasyonlar.Name = "dgvLokasyonlar";
            this.dgvLokasyonlar.RowHeadersWidth = 51;
            this.dgvLokasyonlar.RowTemplate.Height = 24;
            this.dgvLokasyonlar.Size = new System.Drawing.Size(454, 248);
            this.dgvLokasyonlar.TabIndex = 4;
            this.dgvLokasyonlar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLokasyonlar_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Lokasyon Adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Açıklama:";
            // 
            // dgvSubnetler
            // 
            this.dgvSubnetler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubnetler.Location = new System.Drawing.Point(0, 486);
            this.dgvSubnetler.Name = "dgvSubnetler";
            this.dgvSubnetler.RowHeadersWidth = 51;
            this.dgvSubnetler.RowTemplate.Height = 24;
            this.dgvSubnetler.Size = new System.Drawing.Size(454, 214);
            this.dgvSubnetler.TabIndex = 8;
            // 
            // txtSubnetAdi
            // 
            this.txtSubnetAdi.Location = new System.Drawing.Point(106, 351);
            this.txtSubnetAdi.Name = "txtSubnetAdi";
            this.txtSubnetAdi.Size = new System.Drawing.Size(149, 22);
            this.txtSubnetAdi.TabIndex = 9;
            // 
            // txtSubnetAdresi
            // 
            this.txtSubnetAdresi.Location = new System.Drawing.Point(106, 395);
            this.txtSubnetAdresi.Name = "txtSubnetAdresi";
            this.txtSubnetAdresi.Size = new System.Drawing.Size(149, 22);
            this.txtSubnetAdresi.TabIndex = 10;
            // 
            // btnSubnetSil
            // 
            this.btnSubnetSil.Location = new System.Drawing.Point(313, 388);
            this.btnSubnetSil.Name = "btnSubnetSil";
            this.btnSubnetSil.Size = new System.Drawing.Size(99, 32);
            this.btnSubnetSil.TabIndex = 12;
            this.btnSubnetSil.Text = "Subnet Sil";
            this.btnSubnetSil.UseVisualStyleBackColor = true;
            // 
            // btnSubnetEkle
            // 
            this.btnSubnetEkle.Location = new System.Drawing.Point(313, 346);
            this.btnSubnetEkle.Name = "btnSubnetEkle";
            this.btnSubnetEkle.Size = new System.Drawing.Size(99, 32);
            this.btnSubnetEkle.TabIndex = 13;
            this.btnSubnetEkle.Text = "Subnet Ekle";
            this.btnSubnetEkle.UseVisualStyleBackColor = true;
            this.btnSubnetEkle.Click += new System.EventHandler(this.btnSubnetEkle_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 357);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 14;
            this.label3.Text = "Subnet Adı:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 398);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Subnet Adresi:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtIpAdresi
            // 
            this.txtIpAdresi.Location = new System.Drawing.Point(627, 3);
            this.txtIpAdresi.Name = "txtIpAdresi";
            this.txtIpAdresi.Size = new System.Drawing.Size(182, 22);
            this.txtIpAdresi.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(512, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 16);
            this.label5.TabIndex = 17;
            this.label5.Text = "IP Adresi:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtMacAdresi
            // 
            this.txtMacAdresi.Location = new System.Drawing.Point(627, 86);
            this.txtMacAdresi.Name = "txtMacAdresi";
            this.txtMacAdresi.Size = new System.Drawing.Size(182, 22);
            this.txtMacAdresi.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(512, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "MAC Adresi:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtHostName
            // 
            this.txtHostName.Location = new System.Drawing.Point(627, 46);
            this.txtHostName.Name = "txtHostName";
            this.txtHostName.Size = new System.Drawing.Size(182, 22);
            this.txtHostName.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(512, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 16);
            this.label7.TabIndex = 21;
            this.label7.Text = "Host Name:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(512, 129);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 16);
            this.label8.TabIndex = 22;
            this.label8.Text = "Notlar:";
            // 
            // txtNotlar
            // 
            this.txtNotlar.Location = new System.Drawing.Point(627, 126);
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(182, 22);
            this.txtNotlar.TabIndex = 23;
            // 
            // dgvBilgisayarlar
            // 
            this.dgvBilgisayarlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBilgisayarlar.Location = new System.Drawing.Point(515, 163);
            this.dgvBilgisayarlar.Name = "dgvBilgisayarlar";
            this.dgvBilgisayarlar.RowHeadersWidth = 51;
            this.dgvBilgisayarlar.RowTemplate.Height = 24;
            this.dgvBilgisayarlar.Size = new System.Drawing.Size(868, 537);
            this.dgvBilgisayarlar.TabIndex = 25;
            // 
            // btnBilgisayarEkle
            // 
            this.btnBilgisayarEkle.Location = new System.Drawing.Point(1017, 21);
            this.btnBilgisayarEkle.Name = "btnBilgisayarEkle";
            this.btnBilgisayarEkle.Size = new System.Drawing.Size(109, 35);
            this.btnBilgisayarEkle.TabIndex = 26;
            this.btnBilgisayarEkle.Text = "Bilgisayar Ekle";
            this.btnBilgisayarEkle.UseVisualStyleBackColor = true;
            // 
            // btnBilgisayarSil
            // 
            this.btnBilgisayarSil.Location = new System.Drawing.Point(1192, 21);
            this.btnBilgisayarSil.Name = "btnBilgisayarSil";
            this.btnBilgisayarSil.Size = new System.Drawing.Size(109, 35);
            this.btnBilgisayarSil.TabIndex = 27;
            this.btnBilgisayarSil.Text = "Bilgisayar Sil";
            this.btnBilgisayarSil.UseVisualStyleBackColor = true;
            this.btnBilgisayarSil.Click += new System.EventHandler(this.btnBilgisayarSil_Click_1);
            // 
            // btnPingAt
            // 
            this.btnPingAt.Location = new System.Drawing.Point(1017, 86);
            this.btnPingAt.Name = "btnPingAt";
            this.btnPingAt.Size = new System.Drawing.Size(109, 45);
            this.btnPingAt.TabIndex = 28;
            this.btnPingAt.Text = "Ping At";
            this.btnPingAt.UseVisualStyleBackColor = true;
            // 
            // btnWOL
            // 
            this.btnWOL.Location = new System.Drawing.Point(1192, 86);
            this.btnWOL.Name = "btnWOL";
            this.btnWOL.Size = new System.Drawing.Size(109, 45);
            this.btnWOL.TabIndex = 30;
            this.btnWOL.Text = "Wake-on-LAN";
            this.btnWOL.UseVisualStyleBackColor = true;
            this.btnWOL.Click += new System.EventHandler(this.btnWOL_Click_1);
            // 
            // btnTaramayiBaslat
            // 
            this.btnTaramayiBaslat.Location = new System.Drawing.Point(313, 434);
            this.btnTaramayiBaslat.Name = "btnTaramayiBaslat";
            this.btnTaramayiBaslat.Size = new System.Drawing.Size(99, 46);
            this.btnTaramayiBaslat.TabIndex = 31;
            this.btnTaramayiBaslat.Text = "Taramayı Başlat";
            this.btnTaramayiBaslat.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1406, 730);
            this.tabControl1.TabIndex = 32;
            // 
            // tabPage
            // 
            this.tabPage.Controls.Add(this.dgvAgDurumu);
            this.tabPage.Location = new System.Drawing.Point(4, 25);
            this.tabPage.Name = "tabPage";
            this.tabPage.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage.Size = new System.Drawing.Size(1398, 701);
            this.tabPage.TabIndex = 1;
            this.tabPage.Text = "Ağ Durumu";
            this.tabPage.UseVisualStyleBackColor = true;
            // 
            // dgvAgDurumu
            // 
            this.dgvAgDurumu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAgDurumu.Location = new System.Drawing.Point(0, 0);
            this.dgvAgDurumu.Name = "dgvAgDurumu";
            this.dgvAgDurumu.RowHeadersWidth = 51;
            this.dgvAgDurumu.RowTemplate.Height = 24;
            this.dgvAgDurumu.Size = new System.Drawing.Size(1191, 618);
            this.dgvAgDurumu.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txtNetMask);
            this.tabPage1.Controls.Add(this.NetMask);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dgvBilgisayarlar);
            this.tabPage1.Controls.Add(this.btnWOL);
            this.tabPage1.Controls.Add(this.btnTaramayiBaslat);
            this.tabPage1.Controls.Add(this.btnPingAt);
            this.tabPage1.Controls.Add(this.txtNotlar);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.btnBilgisayarSil);
            this.tabPage1.Controls.Add(this.txtLokasyonAdi);
            this.tabPage1.Controls.Add(this.btnBilgisayarEkle);
            this.tabPage1.Controls.Add(this.txtMacAdresi);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtAciklama);
            this.tabPage1.Controls.Add(this.btnEkle);
            this.tabPage1.Controls.Add(this.txtHostName);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.btnSil);
            this.tabPage1.Controls.Add(this.dgvLokasyonlar);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtSubnetAdi);
            this.tabPage1.Controls.Add(this.txtSubnetAdresi);
            this.tabPage1.Controls.Add(this.txtIpAdresi);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.btnSubnetEkle);
            this.tabPage1.Controls.Add(this.btnSubnetSil);
            this.tabPage1.Controls.Add(this.dgvSubnetler);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1398, 701);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Yönetim";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtNetMask
            // 
            this.txtNetMask.Location = new System.Drawing.Point(106, 439);
            this.txtNetMask.Name = "txtNetMask";
            this.txtNetMask.Size = new System.Drawing.Size(149, 22);
            this.txtNetMask.TabIndex = 33;
            // 
            // NetMask
            // 
            this.NetMask.AutoSize = true;
            this.NetMask.Location = new System.Drawing.Point(6, 442);
            this.NetMask.Name = "NetMask";
            this.NetMask.Size = new System.Drawing.Size(64, 16);
            this.NetMask.TabIndex = 32;
            this.NetMask.Text = "NetMask:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvUzunSureOffline);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1398, 701);
            this.tabPage2.TabIndex = 2;
            this.tabPage2.Text = "Uzun Süre Offline";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // dgvUzunSureOffline
            // 
            this.dgvUzunSureOffline.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUzunSureOffline.Location = new System.Drawing.Point(0, 88);
            this.dgvUzunSureOffline.Name = "dgvUzunSureOffline";
            this.dgvUzunSureOffline.RowHeadersWidth = 51;
            this.dgvUzunSureOffline.RowTemplate.Height = 24;
            this.dgvUzunSureOffline.Size = new System.Drawing.Size(1398, 613);
            this.dgvUzunSureOffline.TabIndex = 1;
            this.dgvUzunSureOffline.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUzunSureOffline_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnSorgula);
            this.panel1.Controls.Add(this.cmbOfflineSure);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1402, 94);
            this.panel1.TabIndex = 0;
            // 
            // btnSorgula
            // 
            this.btnSorgula.Location = new System.Drawing.Point(391, 21);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(135, 34);
            this.btnSorgula.TabIndex = 3;
            this.btnSorgula.Text = "Sorgula";
            this.btnSorgula.UseVisualStyleBackColor = true;
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);
            // 
            // cmbOfflineSure
            // 
            this.cmbOfflineSure.FormattingEnabled = true;
            this.cmbOfflineSure.Items.AddRange(new object[] {
            "Son 3 Saat",
            "Son 6 Saat",
            "Son 1 Hafta",
            "Son 1 Ay",
            "Son 3 Ay",
            "Tümü"});
            this.cmbOfflineSure.Location = new System.Drawing.Point(227, 27);
            this.cmbOfflineSure.Name = "cmbOfflineSure";
            this.cmbOfflineSure.Size = new System.Drawing.Size(121, 24);
            this.cmbOfflineSure.TabIndex = 2;
            this.cmbOfflineSure.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // timer1
            // 
            this.timer1.Interval = 1200000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
          
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1403, 730);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Lokasyon Yönetimi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLokasyonlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubnetler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilgisayarlar)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgDurumu)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUzunSureOffline)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtLokasyonAdi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dgvLokasyonlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvSubnetler;
        private System.Windows.Forms.TextBox txtSubnetAdi;
        private System.Windows.Forms.TextBox txtSubnetAdresi;
        private System.Windows.Forms.Button btnSubnetSil;
        private System.Windows.Forms.Button btnSubnetEkle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtIpAdresi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMacAdresi;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtHostName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.DataGridView dgvBilgisayarlar;
        private System.Windows.Forms.Button btnBilgisayarEkle;
        private System.Windows.Forms.Button btnBilgisayarSil;
        private System.Windows.Forms.Button btnPingAt;
        private System.Windows.Forms.Button btnWOL;
        private System.Windows.Forms.Button btnTaramayiBaslat;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage;
        private System.Windows.Forms.DataGridView dgvAgDurumu;
        private System.Windows.Forms.TextBox txtNetMask;
        private System.Windows.Forms.Label NetMask;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvUzunSureOffline;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbOfflineSure;
        private System.Windows.Forms.Button btnSorgula;
    }
}
