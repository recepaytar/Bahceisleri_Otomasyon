using System.Drawing;
using System.Windows.Forms;

namespace BahceIsleriOtomasyon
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
            this.tabMain = new TabControl();
            this.tabDashboard = new TabPage();
            this.tabYeni = new TabPage();
            this.tabMusteri = new TabPage();
            this.tabCalisan = new TabPage();
            this.tabNakliyeci = new TabPage();
            this.tabUrun = new TabPage();
            this.tabKategori = new TabPage();
            this.tabSatici = new TabPage();
            this.tabSiparis = new TabPage();
            this.tabDetay = new TabPage();

            // Dashboard
            this.pnlUst = new Panel();
            this.lblAra = new Label();
            this.txtAra = new TextBox();
            this.btnAraTemizle = new Button();
            this.dgvDashboard = new DataGridView();

            // Yeni Sipariş
            this.grpSiparis = new GroupBox();
            this.lblMusteri = new Label();
            this.cmbMusteri = new ComboBox();
            this.lblCalisan = new Label();
            this.cmbCalisan = new ComboBox();
            this.lblNakliyeci = new Label();
            this.cmbNakliyeci = new ComboBox();
            this.lblTarih = new Label();
            this.dtpTarih = new DateTimePicker();
            this.grpUrun = new GroupBox();
            this.lblUrun = new Label();
            this.cmbUrun = new ComboBox();
            this.lblStok = new Label();
            this.lblAdet = new Label();
            this.nudAdet = new NumericUpDown();
            this.lblIndirim = new Label();
            this.nudIndirim = new NumericUpDown();
            this.btnUrunEkle = new Button();
            this.btnMiktarGuncelle = new Button();
            this.btnUrunCikar = new Button();
            this.dgvSepet = new DataGridView();
            this.lblToplam = new Label();
            this.btnSepetTemizle = new Button();
            this.btnSiparisVer = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDashboard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIndirim)).BeginInit();
            this.SuspendLayout();

            // ---------------- tabMain ----------------
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Name = "tabMain";
            this.tabMain.Font = new Font("Segoe UI", 10F);
            this.tabMain.Controls.Add(this.tabDashboard);
            this.tabMain.Controls.Add(this.tabYeni);
            this.tabMain.Controls.Add(this.tabMusteri);
            this.tabMain.Controls.Add(this.tabCalisan);
            this.tabMain.Controls.Add(this.tabNakliyeci);
            this.tabMain.Controls.Add(this.tabUrun);
            this.tabMain.Controls.Add(this.tabKategori);
            this.tabMain.Controls.Add(this.tabSatici);
            this.tabMain.Controls.Add(this.tabSiparis);
            this.tabMain.Controls.Add(this.tabDetay);

            // ---------------- TabPage'ler ----------------
            this.tabDashboard.Text = "Dashboard (Satış Özeti)";
            this.tabDashboard.Name = "tabDashboard";
            this.tabYeni.Text = "Yeni Sipariş";
            this.tabYeni.Name = "tabYeni";
            this.tabMusteri.Text = "Müşteriler";
            this.tabMusteri.Name = "tabMusteri";
            this.tabCalisan.Text = "Çalışanlar";
            this.tabCalisan.Name = "tabCalisan";
            this.tabNakliyeci.Text = "Nakliyeciler";
            this.tabNakliyeci.Name = "tabNakliyeci";
            this.tabUrun.Text = "Ürünler";
            this.tabUrun.Name = "tabUrun";
            this.tabKategori.Text = "Kategoriler";
            this.tabKategori.Name = "tabKategori";
            this.tabSatici.Text = "Satıcılar";
            this.tabSatici.Name = "tabSatici";
            this.tabSiparis.Text = "Siparişler";
            this.tabSiparis.Name = "tabSiparis";
            this.tabDetay.Text = "Sipariş Detayları";
            this.tabDetay.Name = "tabDetay";

            // ---------------- Dashboard ----------------
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 48;
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Controls.Add(this.lblAra);
            this.pnlUst.Controls.Add(this.txtAra);
            this.pnlUst.Controls.Add(this.btnAraTemizle);

            this.lblAra.AutoSize = true;
            this.lblAra.Location = new Point(10, 15);
            this.lblAra.Text = "Müşteri Adına Göre Ara:";

            this.txtAra.Location = new Point(190, 11);
            this.txtAra.Size = new Size(260, 25);
            this.txtAra.Name = "txtAra";
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);

            this.btnAraTemizle.Location = new Point(460, 9);
            this.btnAraTemizle.Size = new Size(100, 30);
            this.btnAraTemizle.Text = "Temizle";
            this.btnAraTemizle.Name = "btnAraTemizle";
            this.btnAraTemizle.Click += new System.EventHandler(this.btnAraTemizle_Click);

            this.dgvDashboard.Dock = DockStyle.Fill;
            this.dgvDashboard.Name = "dgvDashboard";

            // Fill olan önce eklenir, Top olan sonra
            this.tabDashboard.Controls.Add(this.dgvDashboard);
            this.tabDashboard.Controls.Add(this.pnlUst);

            // ---------------- Yeni Sipariş : sipariş bilgileri ----------------
            this.grpSiparis.Text = "Sipariş Bilgileri";
            this.grpSiparis.Location = new Point(10, 10);
            this.grpSiparis.Size = new Size(880, 85);
            this.grpSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpSiparis.Controls.Add(this.lblMusteri);
            this.grpSiparis.Controls.Add(this.cmbMusteri);
            this.grpSiparis.Controls.Add(this.lblCalisan);
            this.grpSiparis.Controls.Add(this.cmbCalisan);
            this.grpSiparis.Controls.Add(this.lblNakliyeci);
            this.grpSiparis.Controls.Add(this.cmbNakliyeci);
            this.grpSiparis.Controls.Add(this.lblTarih);
            this.grpSiparis.Controls.Add(this.dtpTarih);

            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Location = new Point(15, 25);
            this.lblMusteri.Text = "Müşteri:";
            this.cmbMusteri.Location = new Point(15, 47);
            this.cmbMusteri.Size = new Size(200, 25);
            this.cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMusteri.Name = "cmbMusteri";

            this.lblCalisan.AutoSize = true;
            this.lblCalisan.Location = new Point(230, 25);
            this.lblCalisan.Text = "Sorumlu Çalışan:";
            this.cmbCalisan.Location = new Point(230, 47);
            this.cmbCalisan.Size = new Size(200, 25);
            this.cmbCalisan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCalisan.Name = "cmbCalisan";

            this.lblNakliyeci.AutoSize = true;
            this.lblNakliyeci.Location = new Point(445, 25);
            this.lblNakliyeci.Text = "Nakliyeci:";
            this.cmbNakliyeci.Location = new Point(445, 47);
            this.cmbNakliyeci.Size = new Size(200, 25);
            this.cmbNakliyeci.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbNakliyeci.Name = "cmbNakliyeci";

            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new Point(660, 25);
            this.lblTarih.Text = "Sipariş Tarihi:";
            this.dtpTarih.Location = new Point(660, 47);
            this.dtpTarih.Size = new Size(150, 25);
            this.dtpTarih.Format = DateTimePickerFormat.Short;
            this.dtpTarih.Name = "dtpTarih";

            // ---------------- Yeni Sipariş : ürün ekleme ----------------
            this.grpUrun.Text = "Ürün Ekle";
            this.grpUrun.Location = new Point(10, 102);
            this.grpUrun.Size = new Size(880, 85);
            this.grpUrun.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpUrun.Controls.Add(this.lblUrun);
            this.grpUrun.Controls.Add(this.cmbUrun);
            this.grpUrun.Controls.Add(this.lblStok);
            this.grpUrun.Controls.Add(this.lblAdet);
            this.grpUrun.Controls.Add(this.nudAdet);
            this.grpUrun.Controls.Add(this.lblIndirim);
            this.grpUrun.Controls.Add(this.nudIndirim);
            this.grpUrun.Controls.Add(this.btnUrunEkle);
            this.grpUrun.Controls.Add(this.btnMiktarGuncelle);
            this.grpUrun.Controls.Add(this.btnUrunCikar);

            this.lblUrun.AutoSize = true;
            this.lblUrun.Location = new Point(15, 25);
            this.lblUrun.Text = "Ürün:";
            this.cmbUrun.Location = new Point(15, 47);
            this.cmbUrun.Size = new Size(220, 25);
            this.cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.cmbUrun_SelectedIndexChanged);

            this.lblStok.AutoSize = true;
            this.lblStok.Location = new Point(245, 51);
            this.lblStok.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblStok.ForeColor = Color.DarkGreen;
            this.lblStok.Text = "Stok: -";

            this.lblAdet.AutoSize = true;
            this.lblAdet.Location = new Point(330, 25);
            this.lblAdet.Text = "Adet:";
            this.nudAdet.Location = new Point(330, 47);
            this.nudAdet.Size = new Size(65, 25);
            this.nudAdet.Minimum = 1;
            this.nudAdet.Maximum = 100000;
            this.nudAdet.Value = 1;
            this.nudAdet.Name = "nudAdet";

            this.lblIndirim.AutoSize = true;
            this.lblIndirim.Location = new Point(410, 25);
            this.lblIndirim.Text = "İndirim (%):";
            this.nudIndirim.Location = new Point(410, 47);
            this.nudIndirim.Size = new Size(65, 25);
            this.nudIndirim.Minimum = 0;
            this.nudIndirim.Maximum = 100;
            this.nudIndirim.Name = "nudIndirim";

            this.btnUrunEkle.Location = new Point(490, 42);
            this.btnUrunEkle.Size = new Size(115, 32);
            this.btnUrunEkle.Text = "Sepete Ekle";
            this.btnUrunEkle.BackColor = Color.FromArgb(46, 125, 50);
            this.btnUrunEkle.ForeColor = Color.White;
            this.btnUrunEkle.FlatStyle = FlatStyle.Flat;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);

            this.btnMiktarGuncelle.Location = new Point(615, 42);
            this.btnMiktarGuncelle.Size = new Size(130, 32);
            this.btnMiktarGuncelle.Text = "Miktarı Güncelle";
            this.btnMiktarGuncelle.BackColor = Color.FromArgb(25, 118, 210);
            this.btnMiktarGuncelle.ForeColor = Color.White;
            this.btnMiktarGuncelle.FlatStyle = FlatStyle.Flat;
            this.btnMiktarGuncelle.Click += new System.EventHandler(this.btnMiktarGuncelle_Click);

            this.btnUrunCikar.Location = new Point(755, 42);
            this.btnUrunCikar.Size = new Size(110, 32);
            this.btnUrunCikar.Text = "Ürünü Çıkar";
            this.btnUrunCikar.BackColor = Color.FromArgb(198, 40, 40);
            this.btnUrunCikar.ForeColor = Color.White;
            this.btnUrunCikar.FlatStyle = FlatStyle.Flat;
            this.btnUrunCikar.Click += new System.EventHandler(this.btnUrunCikar_Click);

            // ---------------- Yeni Sipariş : sepet ve sabit alt panel ----------------
            this.dgvSepet.Location = new Point(10, 195);
            this.dgvSepet.Size = new Size(880, 310);
            this.dgvSepet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvSepet.Name = "dgvSepet";

            Panel pnlSepetAlt = new Panel();
            pnlSepetAlt.Dock = DockStyle.Bottom;
            pnlSepetAlt.Height = 65;
            pnlSepetAlt.Padding = new Padding(15, 12, 15, 12);
            pnlSepetAlt.BackColor = Color.FromArgb(245, 247, 250);

            this.lblToplam.AutoSize = true;
            this.lblToplam.Location = new Point(15, 18);
            this.lblToplam.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblToplam.ForeColor = Color.FromArgb(27, 94, 32);
            this.lblToplam.Text = "Toplam Tutar: 0,00 ₺";

            this.btnSiparisVer.Dock = DockStyle.Right;
            this.btnSiparisVer.Width = 190;
            this.btnSiparisVer.Text = "SİPARİŞ VER";
            this.btnSiparisVer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSiparisVer.BackColor = Color.FromArgb(46, 125, 50);
            this.btnSiparisVer.ForeColor = Color.White;
            this.btnSiparisVer.FlatStyle = FlatStyle.Flat;
            this.btnSiparisVer.Click += new System.EventHandler(this.btnSiparisVer_Click);

            Panel pnlBosluk = new Panel();
            pnlBosluk.Dock = DockStyle.Right;
            pnlBosluk.Width = 12;

            this.btnSepetTemizle.Dock = DockStyle.Right;
            this.btnSepetTemizle.Width = 140;
            this.btnSepetTemizle.Text = "Sepeti Temizle";
            this.btnSepetTemizle.Click += new System.EventHandler(this.btnSepetTemizle_Click);

            pnlSepetAlt.Controls.Add(this.lblToplam);
            pnlSepetAlt.Controls.Add(this.btnSiparisVer);
            pnlSepetAlt.Controls.Add(pnlBosluk);
            pnlSepetAlt.Controls.Add(this.btnSepetTemizle);

            this.tabYeni.Controls.Add(this.grpSiparis);
            this.tabYeni.Controls.Add(this.grpUrun);
            this.tabYeni.Controls.Add(this.dgvSepet);
            this.tabYeni.Controls.Add(pnlSepetAlt);

            // ---------------- Form1 ----------------
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 640);
            this.MinimumSize = new Size(1100, 640);
            this.Controls.Add(this.tabMain);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Bahçe İşleri Yönetim Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);

            ((System.ComponentModel.ISupportInitialize)(this.dgvDashboard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIndirim)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabDashboard, tabYeni, tabMusteri, tabCalisan, tabNakliyeci, tabUrun, tabKategori, tabSatici, tabSiparis, tabDetay;

        // Dashboard
        private Panel pnlUst;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAraTemizle;
        private DataGridView dgvDashboard;

        // Yeni Sipariş
        private GroupBox grpSiparis, grpUrun;
        private Label lblMusteri, lblCalisan, lblNakliyeci, lblTarih, lblUrun, lblStok, lblAdet, lblIndirim, lblToplam;
        private ComboBox cmbMusteri, cmbCalisan, cmbNakliyeci, cmbUrun;
        private DateTimePicker dtpTarih;
        private NumericUpDown nudAdet, nudIndirim;
        private Button btnUrunEkle, btnMiktarGuncelle, btnUrunCikar, btnSepetTemizle, btnSiparisVer;
        private DataGridView dgvSepet;
    }
}
