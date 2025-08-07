using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics; 
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace NetScanner
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = @"Data Source=..\..\..\netscanner.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
            this.dgvLokasyonlar.SelectionChanged += dgvLokasyonlar_SelectionChanged;
            this.btnSubnetEkle.Click += btnSubnetEkle_Click;
            this.btnSubnetSil.Click += btnSubnetSil_Click;
            this.dgvSubnetler.SelectionChanged += dgvSubnetler_SelectionChanged;
            this.btnBilgisayarEkle.Click += btnBilgisayarEkle_Click;
            this.btnBilgisayarSil.Click += btnBilgisayarSil_Click;
            this.btnPingAt.Click += btnPingAt_Click;
            this.btnWOL.Click += btnWOL_Click;
            this.btnTaramayiBaslat.Click += btnTaramayiBaslat_Click;
        }

        private void LogYaz(string mesaj)
        {
            string logFile = "logs.txt";
            string zaman = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string satir = $"{zaman} - {mesaj}";
            try { File.AppendAllText(logFile, satir + Environment.NewLine); } catch { }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureTablesExist();
                LokasyonlariYukle();
                LogYaz("Uygulama başlatıldı.");
                _ = AgDurumuGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message);
                LogYaz("Veritabanı bağlantı hatası: " + ex.Message);
            }


            this.BackColor = Color.FromArgb(252, 250, 255); 
            this.Font = new Font("Segoe UI", 11F);

            ModernizeDataGridView(dgvLokasyonlar);
            ModernizeDataGridView(dgvSubnetler);
            ModernizeDataGridView(dgvBilgisayarlar);
            ModernizeDataGridView(dgvAgDurumu);
            ModernizeDataGridView(dgvUzunSureOffline);

            ModernizeButton(btnEkle);
            ModernizeButton(btnSil);
            ModernizeButton(btnSubnetEkle);
            ModernizeButton(btnSubnetSil);
            ModernizeButton(btnBilgisayarEkle);
            ModernizeButton(btnBilgisayarSil);
            ModernizeButton(btnPingAt);
            ModernizeButton(btnWOL);
            ModernizeButton(btnTaramayiBaslat);


      
            ModernizeLabels(label1, label2, label3, label4, label5, label6, label7, label8); 

            timer1.Start();
        }


        private void EnsureTablesExist()
        {
            using (var con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string createLokasyonlar = @"
                    CREATE TABLE IF NOT EXISTS Lokasyonlar (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        lokasyon_adi TEXT NOT NULL,
                        aciklama TEXT
                    );";
                string createSubnetler = @"
                    CREATE TABLE IF NOT EXISTS Subnetler (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        lokasyon_id INTEGER NOT NULL,
                        subnet_adi TEXT NOT NULL,
                        ip_araligi TEXT NOT NULL,
                        FOREIGN KEY (lokasyon_id) REFERENCES Lokasyonlar(id) ON DELETE CASCADE
                    );";
                string createBilgisayarlar = @"
                    CREATE TABLE IF NOT EXISTS Bilgisayarlar (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        subnet_id INTEGER NOT NULL,
                        ip_adresi TEXT,
                        mac_adresi TEXT,
                        hostname TEXT,
                        son_gorulme TEXT,
                        manuel_mi INTEGER,
                        notlar TEXT,
                        FOREIGN KEY (subnet_id) REFERENCES Subnetler(id) ON DELETE CASCADE
                    );";
                string createDurumLoglari = @"
            CREATE TABLE IF NOT EXISTS DurumLoglari (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                ip_adresi TEXT NOT NULL,
                subnet_id INTEGER NOT NULL,
                kontrol_zamani TEXT NOT NULL,
                durum TEXT NOT NULL
            );";

                using (var cmd = new SQLiteCommand(createLokasyonlar, con)) { cmd.ExecuteNonQuery(); }
                using (var cmd = new SQLiteCommand(createSubnetler, con)) { cmd.ExecuteNonQuery(); }
                using (var cmd = new SQLiteCommand(createBilgisayarlar, con)) { cmd.ExecuteNonQuery(); }
                using (var cmd = new SQLiteCommand(createDurumLoglari, con)) { cmd.ExecuteNonQuery(); }
            }
        }
     

        private void LokasyonlariYukle()
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM Lokasyonlar";
                    var adapter = new SQLiteDataAdapter(query, con);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvLokasyonlar.DataSource = dt;
                }
                LogYaz("Lokasyonlar yüklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata oluştu: " + ex.Message);
                LogYaz("Lokasyon yüklenirken hata: " + ex.Message);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLokasyonAdi.Text))
            {
                MessageBox.Show("Lokasyon adı boş olamaz!");
                return;
            }

            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Lokasyonlar (lokasyon_adi, aciklama) VALUES (@adi, @aciklama)", con);
                    cmd.Parameters.AddWithValue("@adi", txtLokasyonAdi.Text);
                    cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lokasyon eklendi.");
                LogYaz($"Lokasyon eklendi: {txtLokasyonAdi.Text}");
                txtLokasyonAdi.Clear();
                txtAciklama.Clear();
                LokasyonlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
                LogYaz("Lokasyon ekleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvLokasyonlar.CurrentRow == null || dgvLokasyonlar.CurrentRow.Cells["id"] == null)
            {
                MessageBox.Show("Lütfen silinecek satırı seçin.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvLokasyonlar.CurrentRow.Cells["id"].Value);

                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    var cmd = new SQLiteCommand("DELETE FROM Lokasyonlar WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt silindi.");
                LogYaz($"Lokasyon silindi. ID: {id}");
                LokasyonlariYukle();
                dgvSubnetler.DataSource = null;
                dgvBilgisayarlar.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
                LogYaz("Lokasyon silme hatası: " + ex.Message);
            }
        }

        private void SubnetleriYukle(int lokasyonId)
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT id, subnet_adi, ip_araligi FROM Subnetler WHERE lokasyon_id = @lokasyon_id";
                    var adapter = new SQLiteDataAdapter(query, con);
                    adapter.SelectCommand.Parameters.AddWithValue("@lokasyon_id", lokasyonId);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSubnetler.DataSource = dt;
                }
                LogYaz("Subnetler yüklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Subnetler yüklenirken hata oluştu: " + ex.Message);
                LogYaz("Subnet yüklenirken hata: " + ex.Message);
            }
        }

        private void dgvLokasyonlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLokasyonlar.CurrentRow != null && dgvLokasyonlar.CurrentRow.Cells["id"].Value != null)
            {
                int lokasyonId = Convert.ToInt32(dgvLokasyonlar.CurrentRow.Cells["id"].Value);
                SubnetleriYukle(lokasyonId);
                dgvBilgisayarlar.DataSource = null;
            }
            else
            {
                dgvSubnetler.DataSource = null;
                dgvBilgisayarlar.DataSource = null;
            }
        }

        private void btnSubnetEkle_Click(object sender, EventArgs e)
        {
            if (dgvLokasyonlar.CurrentRow == null || dgvLokasyonlar.CurrentRow.Cells["id"].Value == null)
            {
                MessageBox.Show("Önce bir lokasyon seçmelisiniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSubnetAdi.Text) || string.IsNullOrWhiteSpace(txtSubnetAdresi.Text))
            {
                MessageBox.Show("Subnet adı ve IP aralığı boş olamaz.");
                return;
            }

            int lokasyonId = Convert.ToInt32(dgvLokasyonlar.CurrentRow.Cells["id"].Value);

            try
            {
                string subnetAdi = txtSubnetAdi.Text;
                string subnetAdresi = txtSubnetAdresi.Text.Trim();
                string netmask = txtNetMask.Text;

                if (subnetAdresi.Contains("-"))
                {
                    // Aralıklı giriş: 192.168.57.0-192.168.60.0
                    var parts = subnetAdresi.Split('-');
                    if (parts.Length == 2)
                    {
                        string startIp = parts[0].Trim();
                        string endIp = parts[1].Trim();

                        int start = int.Parse(startIp.Split('.')[2]);
                        int end = int.Parse(endIp.Split('.')[2]);

                        for (int i = start; i <= end; i++)
                        {
                            string subnetIp = $"{startIp.Split('.')[0]}.{startIp.Split('.')[1]}.{i}.0";
                            using (var con = new SQLiteConnection(connectionString))
                            {
                                con.Open();
                                var cmd = new SQLiteCommand("INSERT INTO Subnetler (lokasyon_id, subnet_adi, ip_araligi) VALUES (@lokasyon_id, @subnet_adi, @ip_araligi)", con);
                                cmd.Parameters.AddWithValue("@lokasyon_id", lokasyonId);
                                cmd.Parameters.AddWithValue("@subnet_adi", $"{subnetAdi}-{i}");
                                cmd.Parameters.AddWithValue("@ip_araligi", subnetIp + "," + netmask);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Tüm subnetler eklendi!");
                        LogYaz($"Subnet aralığı eklendi: {subnetAdresi}");
                        txtSubnetAdi.Clear();
                        txtSubnetAdresi.Clear();
                        SubnetleriYukle(lokasyonId);
                        return;
                    }
                }
                else
                {
                    // Tek subnet ekleme
                    using (var con = new SQLiteConnection(connectionString))
                    {
                        con.Open();
                        var cmd = new SQLiteCommand("INSERT INTO Subnetler (lokasyon_id, subnet_adi, ip_araligi) VALUES (@lokasyon_id, @subnet_adi, @ip_araligi)", con);
                        cmd.Parameters.AddWithValue("@lokasyon_id", lokasyonId);
                        cmd.Parameters.AddWithValue("@subnet_adi", subnetAdi);
                        cmd.Parameters.AddWithValue("@ip_araligi", subnetAdresi + "," + netmask);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Subnet eklendi!");
                    LogYaz($"Subnet eklendi: {subnetAdi}");
                    txtSubnetAdi.Clear();
                    txtSubnetAdresi.Clear();
                    SubnetleriYukle(lokasyonId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Subnet eklerken hata oluştu: " + ex.Message);
                LogYaz("Subnet ekleme hatası: " + ex.Message);
            }
        }


        private void btnSubnetSil_Click(object sender, EventArgs e)
        {
            if (dgvSubnetler.CurrentRow == null)
            {
                MessageBox.Show("Silinecek subnet'i seçiniz.");
                return;
            }
            int subnetId = Convert.ToInt32(dgvSubnetler.CurrentRow.Cells["id"].Value);

            int lokasyonId = -1;
            if (dgvLokasyonlar.CurrentRow != null && dgvLokasyonlar.CurrentRow.Cells["id"].Value != null)
                lokasyonId = Convert.ToInt32(dgvLokasyonlar.CurrentRow.Cells["id"].Value);

            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    var cmd = new SQLiteCommand("DELETE FROM Subnetler WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", subnetId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Subnet silindi!");
                LogYaz($"Subnet silindi. ID: {subnetId}");
                if (lokasyonId != -1)
                    SubnetleriYukle(lokasyonId);
                dgvBilgisayarlar.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Subnet silerken hata oluştu: " + ex.Message);
                LogYaz("Subnet silme hatası: " + ex.Message);
            }
        }

        private void BilgisayarlariYukle(int subnetId)
        {
            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT id, ip_adresi, mac_adresi, hostname, notlar, son_gorulme FROM Bilgisayarlar WHERE subnet_id = @subnet_id";
                    var adapter = new SQLiteDataAdapter(query, con);
                    adapter.SelectCommand.Parameters.AddWithValue("@subnet_id", subnetId);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBilgisayarlar.DataSource = dt;
                }
                LogYaz("Bilgisayarlar yüklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgisayarlar yüklenirken hata oluştu: " + ex.Message);
                LogYaz("Bilgisayar yüklenirken hata: " + ex.Message);
            }
        }

        private void dgvSubnetler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubnetler.CurrentRow != null && dgvSubnetler.CurrentRow.Cells["id"].Value != null)
            {
                int subnetId = Convert.ToInt32(dgvSubnetler.CurrentRow.Cells["id"].Value);
                BilgisayarlariYukle(subnetId);
            }
            else
            {
                dgvBilgisayarlar.DataSource = null;
            }
        }

        private void btnBilgisayarEkle_Click(object sender, EventArgs e)
        {
            if (dgvSubnetler.CurrentRow == null || dgvSubnetler.CurrentRow.Cells["id"].Value == null)
            {
                MessageBox.Show("Önce bir subnet seçmelisiniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtIpAdresi.Text) || string.IsNullOrWhiteSpace(txtMacAdresi.Text) || string.IsNullOrWhiteSpace(txtHostName.Text))
            {
                MessageBox.Show("IP Adresi, MAC Adresi ve Host Name alanları boş olamaz.");
                return;
            }

            int subnetId = Convert.ToInt32(dgvSubnetler.CurrentRow.Cells["id"].Value);

            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    var cmd = new SQLiteCommand(
                        "INSERT INTO Bilgisayarlar (subnet_id, ip_adresi, mac_adresi, hostname, manuel_mi, notlar, son_gorulme) " +
                        "VALUES (@subnet_id, @ip, @mac, @host, @manuel, @notlar, @son_gorulme)", con);
                    cmd.Parameters.AddWithValue("@subnet_id", subnetId);
                    cmd.Parameters.AddWithValue("@ip", txtIpAdresi.Text);
                    cmd.Parameters.AddWithValue("@mac", txtMacAdresi.Text);
                    cmd.Parameters.AddWithValue("@host", txtHostName.Text);
                    cmd.Parameters.AddWithValue("@manuel", 1);
                    cmd.Parameters.AddWithValue("@notlar", txtNotlar.Text);
                    cmd.Parameters.AddWithValue("@son_gorulme", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Bilgisayar eklendi!");
                LogYaz($"Bilgisayar eklendi: {txtIpAdresi.Text}");
                txtIpAdresi.Clear();
                txtMacAdresi.Clear();
                txtHostName.Clear();
                txtNotlar.Clear();
                BilgisayarlariYukle(subnetId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgisayar eklerken hata oluştu: " + ex.Message);
                LogYaz("Bilgisayar ekleme hatası: " + ex.Message);
            }
        }
        private void btnBilgisayarSil_Click(object sender, EventArgs e)
        {
            if (dgvBilgisayarlar.CurrentRow == null)
            {
                MessageBox.Show("Silinecek bilgisayarı seçiniz.");
                return;
            }
            int bilgisayarId = Convert.ToInt32(dgvBilgisayarlar.CurrentRow.Cells["id"].Value);

            int subnetId = -1;
            if (dgvSubnetler.CurrentRow != null && dgvSubnetler.CurrentRow.Cells["id"].Value != null)
                subnetId = Convert.ToInt32(dgvSubnetler.CurrentRow.Cells["id"].Value);

            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    var cmd = new SQLiteCommand("DELETE FROM Bilgisayarlar WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", bilgisayarId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Bilgisayar silindi!");
                LogYaz($"Bilgisayar silindi. ID: {bilgisayarId}");
                if (subnetId != -1)
                    BilgisayarlariYukle(subnetId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgisayar silerken hata oluştu: " + ex.Message);
                LogYaz("Bilgisayar silme hatası: " + ex.Message);
            }
        }

        private void btnPingAt_Click(object sender, EventArgs e)
        {
            if (dgvBilgisayarlar.CurrentRow == null || dgvBilgisayarlar.CurrentRow.Cells["ip_adresi"].Value == null)
            {
                MessageBox.Show("Lütfen ping atmak için bir bilgisayar seçin.");
                return;
            }

            string ip = dgvBilgisayarlar.CurrentRow.Cells["ip_adresi"].Value.ToString();
            LogYaz($"Ping atılıyor: {ip}");

            try
            {
                Ping ping = new Ping();
                PingReply reply = ping.Send(ip, 1500);
                if (reply.Status == IPStatus.Success)
                {
                    MessageBox.Show($"{ip} erişilebilir! ({reply.RoundtripTime} ms)", "Ping Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogYaz($"{ip} erişilebilir! ({reply.RoundtripTime} ms)");
                }
                else
                {
                    MessageBox.Show($"{ip} erişilemiyor.\nHata: {reply.Status}", "Ping Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LogYaz($"{ip} erişilemiyor. Hata: {reply.Status}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ping atarken hata oluştu:\n{ex.Message}", "Ping Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogYaz("Ping atarken hata: " + ex.Message);
            }
        }

        private void btnWOL_Click(object sender, EventArgs e)
        {
            if (dgvBilgisayarlar.CurrentRow == null || dgvBilgisayarlar.CurrentRow.Cells["mac_adresi"].Value == null)
            {
                MessageBox.Show("Lütfen Wake-on-LAN göndermek için bir bilgisayar seçin.");
                return;
            }

            string macAddress = dgvBilgisayarlar.CurrentRow.Cells["mac_adresi"].Value.ToString();
            LogYaz($"Wake-on-LAN gönderiliyor: {macAddress}");

            try
            {
                SendWakeOnLan(macAddress);
                MessageBox.Show($"{macAddress} adresine Wake-on-LAN paketi gönderildi!", "Wake-on-LAN", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogYaz($"{macAddress} adresine WOL paketi gönderildi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wake-on-LAN gönderirken hata oluştu:\n" + ex.Message, "Wake-on-LAN Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogYaz("WOL gönderme hatası: " + ex.Message);
            }
        }

        private void SendWakeOnLan(string macAddress)
        {
            string[] macBytes = macAddress.Split(':', '-', '.');
            if (macBytes.Length != 6)
                throw new ArgumentException("MAC adresi hatalı formatta!");

            byte[] mac = new byte[6];
            for (int i = 0; i < 6; i++)
                mac[i] = Convert.ToByte(macBytes[i], 16);

            byte[] packet = new byte[102];
            for (int i = 0; i < 6; i++)
                packet[i] = 0xFF;
            for (int i = 1; i <= 16; i++)
                Buffer.BlockCopy(mac, 0, packet, i * 6, 6);

            using (UdpClient client = new UdpClient())
            {
                client.EnableBroadcast = true;
                client.Send(packet, packet.Length, new IPEndPoint(IPAddress.Broadcast, 9));
            }
        }

        private List<string> IpleriUret(string ipAraligi)
        {
            // Örn: 192.168.1.0/24
            string[] parts = ipAraligi.Split('/');
            if (parts.Length != 2) throw new NotSupportedException("IP aralığı CIDR formatında olmalı! (örn: 192.168.1.0/24)");

            string ip = parts[0];
            int cidr = int.Parse(parts[1]);
            uint mask = cidr == 0 ? 0 : 0xffffffff << (32 - cidr);
            uint network = IpToUInt(ip) & mask;
            uint broadcast = network | ~mask;

            var list = new List<string>();
            for (uint i = network + 1; i < broadcast; i++)
                list.Add(UIntToIp(i));
            return list;
        }

        private uint IpToUInt(string ipAddress)
        {
            var bytes = IPAddress.Parse(ipAddress).GetAddressBytes();
            Array.Reverse(bytes);
            return BitConverter.ToUInt32(bytes, 0);
        }

        private string UIntToIp(uint ip)
        {
            var bytes = BitConverter.GetBytes(ip);
            Array.Reverse(bytes);
            return new IPAddress(bytes).ToString();
        }

        private async Task<bool> PingIleKontrolEt(string ip)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    var reply = await ping.SendPingAsync(ip, 300);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        private void BilgisayarKaydetYoksa_VeGuncelle(SQLiteConnection con, int subnetId, string ip, string mac, string hostname)
        {
            string check = "SELECT COUNT(*) FROM Bilgisayarlar WHERE subnet_id=@subnet AND ip_adresi=@ip";
            using (var cmd = new SQLiteCommand(check, con))
            {
                cmd.Parameters.AddWithValue("@subnet", subnetId);
                cmd.Parameters.AddWithValue("@ip", ip);
                long sayi = (long)cmd.ExecuteScalar();
                if (sayi > 0)
                {
                    var guncelle = new SQLiteCommand(
                        "UPDATE Bilgisayarlar SET son_gorulme=@son_gorulme, mac_adresi=@mac, hostname=@hostname WHERE subnet_id=@subnet AND ip_adresi=@ip", con);
                    guncelle.Parameters.AddWithValue("@son_gorulme", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    guncelle.Parameters.AddWithValue("@mac", mac);
                    guncelle.Parameters.AddWithValue("@hostname", hostname);
                    guncelle.Parameters.AddWithValue("@subnet", subnetId);
                    guncelle.Parameters.AddWithValue("@ip", ip);
                    guncelle.ExecuteNonQuery();
                    LogYaz($"Otomatik bilgisayar bulundu ve güncellendi: {ip}");
                    return;
                }
            }
            string ekle = "INSERT INTO Bilgisayarlar (subnet_id, ip_adresi, mac_adresi, hostname, manuel_mi, son_gorulme) VALUES (@subnet, @ip, @mac, @hostname, 0, @son_gorulme)";
            using (var cmd = new SQLiteCommand(ekle, con))
            {
                cmd.Parameters.AddWithValue("@subnet", subnetId);
                cmd.Parameters.AddWithValue("@ip", ip);
                cmd.Parameters.AddWithValue("@mac", mac);
                cmd.Parameters.AddWithValue("@hostname", hostname);
                cmd.Parameters.AddWithValue("@son_gorulme", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
            LogYaz($"Otomatik bilgisayar eklendi: {ip}");
        }


        private async void btnTaramayiBaslat_Click(object sender, EventArgs e)
        {
            timer1.Stop(); 
            if (dgvSubnetler.CurrentRow == null || dgvSubnetler.CurrentRow.Cells["ip_araligi"].Value == null)
            {
                MessageBox.Show("Önce taranacak bir subnet seçin!");
                return;
            }
            int subnetId = Convert.ToInt32(dgvSubnetler.CurrentRow.Cells["id"].Value);
            string ipAraligi = dgvSubnetler.CurrentRow.Cells["ip_araligi"].Value.ToString();

    
            var parts = ipAraligi.Split(',');
            if (parts.Length != 2)
            {
                MessageBox.Show("IP aralığı hatalı formatta! (örn: 192.168.1.0,255.255.255.0)");
                return;
            }
            string ip = parts[0];
            string mask = parts[1];

            var ipler = SubnetCalculator.GetUsableIPAddresses(ip, mask);
            int bulunan = 0;
            btnTaramayiBaslat.Enabled = false;
            LogYaz($"Subnet taraması başlatıldı: {ipAraligi}");

            using (var con = new SQLiteConnection(connectionString))
            {
                con.Open();
                using (var tran = con.BeginTransaction())
                {
                    foreach (var _ip in ipler)
                    {
                        bool acik = await PingIleKontrolEt(_ip);
                        string durum = acik ? "Online" : "Offline";
                        DurumLoguEkle(con, _ip, subnetId, durum);
                        if (acik)
                        {
                            string hostname = GetHostName(_ip);
                            string mac = GetMacAddress(_ip);
                            BilgisayarKaydetYoksa_VeGuncelle(con, subnetId, _ip, mac, hostname);
                            bulunan++;
                        }
                    }
                    tran.Commit();
                }
            }
            btnTaramayiBaslat.Enabled = true;
            MessageBox.Show($"{bulunan} açık bilgisayar bulundu ve eklendi/güncellendi!");
            LogYaz($"{bulunan} bilgisayar tarandı ve veritabanına işlendi.");
            BilgisayarlariYukle(subnetId);

            await AgDurumuGuncelle();
            timer1.Start(); 
        }




        private async Task AgDurumuGuncelle()
        {
            var agListesi = new List<(string lokasyon, string subnet, string ip, string mac, string hostname, string sonGorulme, bool online)>();
            var onlineIpList = new List<string>(); 

            using (var con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string query = @"
            SELECT 
                l.lokasyon_adi, 
                s.subnet_adi, 
                b.ip_adresi, 
                b.mac_adresi, 
                b.hostname,
                b.son_gorulme
            FROM Bilgisayarlar b
            JOIN Subnetler s ON b.subnet_id = s.id
            JOIN Lokasyonlar l ON s.lokasyon_id = l.id";
                using (var cmd = new SQLiteCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string lokasyon = reader["lokasyon_adi"].ToString();
                        string subnet = reader["subnet_adi"].ToString();
                        string ip = reader["ip_adresi"].ToString();
                        string mac = reader["mac_adresi"].ToString();
                        string hostname = reader["hostname"].ToString();
                        string sonGorulme = reader["son_gorulme"].ToString();
                        bool online = await PingIleKontrolEt(ip);

                        if (online)
                            onlineIpList.Add(ip);

                        agListesi.Add((lokasyon, subnet, ip, mac, hostname, sonGorulme, online));
                    }
                }

       
                foreach (var ip in onlineIpList)
                {
                    string updateSql = "UPDATE Bilgisayarlar SET son_gorulme=@zaman WHERE ip_adresi=@ip";
                    using (var updateCmd = new SQLiteCommand(updateSql, con))
                    {
                        updateCmd.Parameters.AddWithValue("@zaman", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        updateCmd.Parameters.AddWithValue("@ip", ip);
                        updateCmd.ExecuteNonQuery();
                    }
          
                    for (int i = 0; i < agListesi.Count; i++)
                    {
                        if (agListesi[i].ip == ip)
                        {
                            agListesi[i] = (agListesi[i].lokasyon, agListesi[i].subnet, agListesi[i].ip, agListesi[i].mac,
                                            agListesi[i].hostname, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), true);
                        }
                    }
                }
            }

            var dt = new DataTable();
            dt.Columns.Add("Lokasyon");
            dt.Columns.Add("Subnet");
            dt.Columns.Add("IP Adresi");
            dt.Columns.Add("MAC Adresi");
            dt.Columns.Add("Host Name");
            dt.Columns.Add("Son Görülme");
            dt.Columns.Add("Durum");

            foreach (var row in agListesi)
                dt.Rows.Add(row.lokasyon, row.subnet, row.ip, row.mac, row.hostname, row.sonGorulme, row.online ? "Online" : "Offline");

            dgvAgDurumu.DataSource = dt;
            dgvAgDurumu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            RenkliAgDurumuSatirlari();
        }




        private void RenkliAgDurumuSatirlari()
        {
            foreach (DataGridViewRow dr in dgvAgDurumu.Rows)
            {
                if (dr.Cells["Durum"].Value?.ToString() == "Online")
                    dr.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                else if (dr.Cells["Durum"].Value?.ToString() == "Offline")
                    dr.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
            }
        }

        private string GetHostName(string ip)
        {
            try
            {
                IPHostEntry entry = Dns.GetHostEntry(ip);
                return entry.HostName;
            }
            catch
            {
                return "";
            }
        }


        private string GetMacAddress(string ip)
        {
            try
            {
 
                using (Process p = Process.Start("ping", $"-n 1 {ip}"))
                {
                    p.WaitForExit(500);
                }
 
                ProcessStartInfo psi = new ProcessStartInfo("arp", "-a " + ip)
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    Match match = Regex.Match(output, @"([0-9a-fA-F]{2}[-:]){5}[0-9a-fA-F]{2}");
                    return match.Success ? match.Value : "";
                }
            }
            catch
            {
                return "";
            }
        }
        private void DurumLoguEkle(SQLiteConnection con, string ipAdresi, int subnetId, string durum)
        {
            string sql = "INSERT INTO DurumLoglari (ip_adresi, subnet_id, kontrol_zamani, durum) VALUES (@ip, @subnet, @zaman, @durum)";
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@ip", ipAdresi);
                cmd.Parameters.AddWithValue("@subnet", subnetId);
                cmd.Parameters.AddWithValue("@zaman", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@durum", durum);
                cmd.ExecuteNonQuery();
            }
        }



            [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
            private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void ModernizeDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(103, 80, 164); // Soft mor başlık
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(44, 44, 44);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 222, 248); // Soft lila
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(103, 80, 164);  // Mor yazı
            dgv.GridColor = Color.Gainsboro;
            dgv.RowHeadersVisible = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Tüm satırı seç
            dgv.MultiSelect = false;
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 27;
            dgv.RowsDefaultCellStyle.Padding = new Padding(3);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void ModernizeButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(103, 80, 164); // Soft mor
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 38;
            btn.Width = 135;
            btn.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 16, 16)
            );
            btn.Margin = new Padding(8, 8, 8, 8);
        }

        private void ModernizeLabels(params Label[] labels)
        {
            foreach (var label in labels)
            {
                label.ForeColor = Color.FromArgb(64, 59, 75);
                label.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            }
        }

        private void btnWOL_Click_1(object sender, EventArgs e) { }
        private void dgvLokasyonlar_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            MessageBox.Show("TIMER ÇALIŞIYOR!");
            await AgDurumuGuncelle();
            LogYaz("Ağ durumu otomatik güncellendi.");
        }

        private void btnSubnetEkle_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBilgisayarSil_Click_1(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvUzunSureOffline_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnSorgula_Click(object sender, EventArgs e)
        {
            string secim = cmbOfflineSure.SelectedItem.ToString();
            DateTime tarihSiniri = DateTime.Now;

            if (secim == "Son 3 Saat")
                tarihSiniri = DateTime.Now.AddHours(-3);
            else if (secim == "Son 6 Saat")
                tarihSiniri = DateTime.Now.AddHours(-6);
            else if (secim == "Son 1 Hafta")
                tarihSiniri = DateTime.Now.AddDays(-7);
            else if (secim == "Son 1 Ay")
                tarihSiniri = DateTime.Now.AddMonths(-1);
            else if (secim == "Son 3 Ay")
                tarihSiniri = DateTime.Now.AddMonths(-3);
            else // Tümü
                tarihSiniri = DateTime.MinValue;


            // --- Burada veritabanından offline cihazları çekiyoruz ---
            using (var con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string sql = @"
            SELECT ip_adresi, mac_adresi, hostname, son_gorulme 
            FROM Bilgisayarlar 
            WHERE son_gorulme < @tarihSiniri
              AND (SELECT COUNT(*) FROM DurumLoglari 
                   WHERE ip_adresi = Bilgisayarlar.ip_adresi AND durum = 'Online' 
                   AND kontrol_zamani > @tarihSiniri) = 0
        ";
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@tarihSiniri", tarihSiniri.ToString("yyyy-MM-dd HH:mm:ss"));
                    var dt = new DataTable();
                    var da = new SQLiteDataAdapter(cmd);
                    da.Fill(dt);
                    dgvUzunSureOffline.DataSource = dt;
                }
            }
        }
    }
}
