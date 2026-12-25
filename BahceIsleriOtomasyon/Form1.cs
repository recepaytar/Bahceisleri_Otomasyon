using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BahceIsleriOtomasyon
{
    // =====================================================================
    //  0) TABLO VE KOLON ADLARI  (HATA ALIRSAN SADECE BURAYI DÜZELT)
    //     Adlar veritabanındaki ile BİREBİR aynı olmalı (İ, ı, Ş, ş, Ü, ü ...)
    // =====================================================================
    public static class S
    {
        // ---- Tablolar ----
        public const string Musteriler = "Müşteriler";
        public const string Calisanlar = "Çalışanlar";
        public const string Nakliyeciler = "Nakliyeciler";
        public const string Urunler = "Ürünler";
        public const string Kategoriler = "Kategoriler";
        public const string Saticilar = "Satıcılar";
        public const string Siparisler = "Siparişler";
        public const string Detaylar = "Sipariş Detayları";

        // ---- Müşteriler ----
        public const string MusteriNo = "MüşteriNo";          // nvarchar(5) PK
        public const string MusteriAdi = "Adı";
        public const string MusteriSoyadi = "Soyadı";
        public const string MusteriAdres = "Adres";
        public const string MusteriIlce = "İlçe";
        public const string MusteriIl = "İl";
        public const string MusteriTel = "Telefon";

        // ---- Çalışanlar ----
        public const string CalisanNo = "ÇalışanNo";
        public const string CalisanAdi = "Adı";
        public const string CalisanSoyadi = "Soyadı";
        public const string CalisanUnvan = "Ünvan";
        public const string CalisanIl = "İl";

        // ---- Nakliyeciler ----
        public const string NakliyeciNo = "NAKLİYECİNO";
        public const string NakliyeciSirket = "ŞİRKET";
        public const string NakliyeciKisi = "KİŞİ";
        public const string NakliyeciTel = "TELEFON";

        // ---- Kategoriler ----
        public const string KategoriNo = "KategoriNo";
        public const string KategoriAdi = "KategoriAdı";
        public const string KategoriAciklama = "Açıklama";

        // ---- Satıcılar ----
        public const string SaticiNo = "SatıcıFirmaNo";
        public const string SaticiFirma = "FirmaAdı";
        public const string SaticiKisi = "Kişi";
        public const string SaticiIl = "İl";
        public const string SaticiTel = "Telefon";

        // ---- Ürünler ----
        public const string UrunNo = "ÜrünNo";
        public const string UrunAdi = "ÜrünAd";
        public const string UrunFiyat = "BirimFiyat";
        public const string UrunStok = "StokMiktarı";          // smallint

        // ---- Siparişler ----
        public const string SiparisNo = "SiparişNo";
        public const string SiparisMusteri = "MüşteriNo";
        public const string SiparisCalisan = "ÇalışanNo";
        public const string SiparisNakliyeci = "Nakliyeci";  // (Nakliyeciler tablosuna FK)
        public const string SiparisTarih = "SiparişTarihi";

        // ---- Sipariş Detayları ----
        public const string DetayFiyat = "BirimFiyat";
        public const string DetayMiktar = "Miktar";             // smallint
        public const string DetayIndirim = "İndirim";           // real (0 - 1 arası)
    }

    // =====================================================================
    //  1) VERİTABANI YARDIMCI SINIFI  (bağlantıyı DbHelper.cs'ten alır)
    // =====================================================================
    public static class Db
    {
        public static string ConnStr
        {
            get { return DbHelper.ConnectionString; }
        }

        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, cn))
            {
                if (ps != null && ps.Length > 0) da.SelectCommand.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int Exec(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Hata mesajlarını kullanıcı dostu hale getirir (Foreign Key vb.)
        public static string FriendlyError(Exception ex, string islem)
        {
            var sql = ex as SqlException;
            if (sql != null)
            {
                if (sql.Number == 547)
                {
                    if (islem == "sil")
                        return "Bu kayıt silinemez!\n\nBu kayda bağlı başka kayıtlar var " +
                               "(örneğin bu müşteriye, çalışana veya ürüne ait siparişler).\n" +
                               "Önce bağlı kayıtları siliniz veya değiştiriniz, sonra tekrar deneyiniz.";
                    return "Seçtiğiniz değer ilişkili tablolarda bulunamadı veya başka bir kayıtla çakışıyor.\n" +
                           "Lütfen seçimlerinizi kontrol ediniz.";
                }
                if (sql.Number == 2627 || sql.Number == 2601)
                    return "Bu kayıt zaten mevcut. Aynı bilgilerle ikinci bir kayıt eklenemez.";
                if (sql.Number == 515)
                    return "Zorunlu bir alan boş bırakılmış. Lütfen tüm alanları doldurunuz.\n\n(Teknik ayrıntı: " + sql.Message + ")";
                if (sql.Number == 208 || sql.Number == 207)
                    return "Tablo veya kolon adı bulunamadı. Form1.cs'in en üstündeki 'S' sınıfındaki adları veritabanıyla karşılaştırınız.\n\n(" + sql.Message + ")";
                if (sql.Number == 53 || sql.Number == -1 || sql.Number == 4060 || sql.Number == 18456)
                    return "Veritabanına bağlanılamadı.\nDbHelper.cs'teki bağlantı cümlesini ve SQL Server'ın çalıştığını kontrol ediniz.";
            }
            return "Beklenmeyen bir hata oluştu:\n" + ex.Message;
        }
    }

    // =====================================================================
    //  TEMA  (renkleri değiştirmek için aşağıdaki "Aktif" satırını düzenle)
    //  Seçenekler: Mavi, Yesil, Toprak, Mor, Antrasit
    // =====================================================================
    public class Tema
    {
        public Color Baslik, BaslikYazi, Secili, AltSatir, Zemin, Panel, Birincil, Vurgu, Tehlike, Uyari, Notr, Yan;

        private static Tema Yap(Color baslik, Color secili, Color altSatir, Color zemin, Color vurgu)
        {
            return new Tema
            {
                Baslik = baslik,
                BaslikYazi = Color.White,
                Secili = secili,
                AltSatir = altSatir,
                Zemin = zemin,
                Panel = Color.White,
                Birincil = baslik,
                Vurgu = vurgu,
                Tehlike = Color.FromArgb(198, 40, 40),
                Uyari = Color.FromArgb(239, 108, 0),
                Notr = Color.FromArgb(117, 117, 117),
                // Sol menü rengi: ana rengin çok koyu tonu
                Yan = Color.FromArgb((int)(baslik.R * 0.28) + 10, (int)(baslik.G * 0.28) + 14, (int)(baslik.B * 0.28) + 22)
            };
        }

        public static readonly Tema Mavi = Yap(Color.FromArgb(21, 101, 192), Color.FromArgb(144, 202, 249),
            Color.FromArgb(232, 241, 252), Color.FromArgb(245, 248, 252), Color.FromArgb(0, 137, 123));
        public static readonly Tema Yesil = Yap(Color.FromArgb(46, 125, 50), Color.FromArgb(165, 214, 167),
            Color.FromArgb(241, 248, 233), Color.FromArgb(246, 250, 246), Color.FromArgb(21, 101, 192));
        public static readonly Tema Toprak = Yap(Color.FromArgb(109, 76, 65), Color.FromArgb(215, 194, 176),
            Color.FromArgb(247, 241, 236), Color.FromArgb(250, 247, 244), Color.FromArgb(0, 121, 107));
        public static readonly Tema Mor = Yap(Color.FromArgb(94, 53, 177), Color.FromArgb(197, 179, 230),
            Color.FromArgb(243, 238, 250), Color.FromArgb(248, 246, 252), Color.FromArgb(0, 137, 123));
        public static readonly Tema Antrasit = Yap(Color.FromArgb(55, 71, 79), Color.FromArgb(176, 190, 197),
            Color.FromArgb(236, 239, 241), Color.FromArgb(245, 246, 247), Color.FromArgb(2, 136, 209));

        // >>>>> TEMAYI BURADAN SEÇ <<<<<
        public static Tema Aktif = Mavi;
    }

    // =====================================================================
    //  2) ARAYÜZ YARDIMCILARI
    // =====================================================================
    public static class Ui
    {
        public static void GridStil(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;   // sadece yatay ince çizgiler
            g.GridColor = Color.FromArgb(226, 232, 240);

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;   // uzun başlıklar kesilmesin
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;

            g.RowTemplate.Height = 34;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            g.AlternatingRowsDefaultCellStyle.BackColor = Tema.Aktif.AltSatir;
            g.DefaultCellStyle.SelectionBackColor = Tema.Aktif.Secili;
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        // Rengi açar (d > 0) veya koyulaştırır (d < 0)
        public static Color Aydin(Color c, int d)
        {
            Func<int, int> k = v => Math.Max(0, Math.Min(255, v));
            return Color.FromArgb(k(c.R + d), k(c.G + d), k(c.B + d));
        }

        // Düz, yuvarlak köşeli, üzerine gelince renk değiştiren modern buton
        public static void ButonStil(Button b, Color renk)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Aydin(renk, 25);
            b.FlatAppearance.MouseDownBackColor = Aydin(renk, -20);
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            Yuvarla(b, 6);
        }

        public static void Yuvarla(Control c, int r)
        {
            Action uygula = () =>
            {
                if (c.Width <= 2 * r || c.Height <= 2 * r) return;
                int d = r * 2;
                var gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddArc(0, 0, d, d, 180, 90);
                gp.AddArc(c.Width - d, 0, d, d, 270, 90);
                gp.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                gp.AddArc(0, c.Height - d, d, d, 90, 90);
                gp.CloseFigure();
                c.Region = new Region(gp);
            };
            uygula();
            c.SizeChanged += (s, e) => uygula();
        }

        // ComboBox'ı "Id / Txt" kolonlu bir sorguyla doldurur, önceki seçimi korur.
        public static void Doldur(ComboBox cb, string sql)
        {
            object eski = cb.SelectedValue;
            cb.DisplayMember = "Txt";
            cb.ValueMember = "Id";
            cb.DataSource = Db.Query(sql);
            if (eski != null && !(eski is DataRowView)) cb.SelectedValue = eski;
        }

        public static void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Hata(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =====================================================================
    //  3) GENEL CRUD PANELİ (her tablo için tekrar kullanılır)
    // =====================================================================
    public enum FieldType { Text, Integer, Decimal, Date, Combo }

    public class Field
    {
        public string Col;            // Tablodaki kolon adı
        public string Caption;        // Kullanıcıya görünen ad
        public FieldType Type;
        public bool Required;
        public string DisplayCol;     // Combo ise listede gösterilecek anlamlı kolon
        public string LookupSql;      // Combo ise "Id" ve "Txt" döndüren sorgu
        public decimal Min = 0, Max = 1000000;
        public int Decimals = 2;
        public Control Input;

        public static Field Text(string col, string cap, bool req)
        { return new Field { Col = col, Caption = cap, Type = FieldType.Text, Required = req }; }

        public static Field Int(string col, string cap, decimal min, decimal max)
        { return new Field { Col = col, Caption = cap, Type = FieldType.Integer, Min = min, Max = max }; }

        public static Field Dec(string col, string cap, decimal min, decimal max, int dec)
        { return new Field { Col = col, Caption = cap, Type = FieldType.Decimal, Min = min, Max = max, Decimals = dec }; }

        public static Field Date(string col, string cap)
        { return new Field { Col = col, Caption = cap, Type = FieldType.Date }; }

        public static Field Combo(string col, string cap, string displayCol, string lookupSql)
        { return new Field { Col = col, Caption = cap, Type = FieldType.Combo, DisplayCol = displayCol, LookupSql = lookupSql, Required = true }; }
    }

    public class CrudPanel : UserControl
    {
        public string Table;                       // Köşeli parantezsiz tablo adı
        public string ListSql;
        public string[] PkCols;
        public List<Field> Fields = new List<Field>();
        public HashSet<string> KeepVisible = new HashSet<string>();           // PK olsa da gizlenmeyecek kolonlar (SiparişNo)
        public Dictionary<string, string> Headers = new Dictionary<string, string>();
        public Func<CrudPanel, object> NewKey;   // PK metin (ör. MüşteriNo) ise yeni anahtarı üretir
        public Dictionary<string, object> Sabitler = new Dictionary<string, object>(); // formda olmayan zorunlu kolonlar (Tükendi gibi)

        public DataGridView Grid = new DataGridView();
        public FlowLayoutPanel ButtonPanel = new FlowLayoutPanel();
        public event EventHandler DataChanged;

        private FlowLayoutPanel pnlInputs = new FlowLayoutPanel();
        private DataTable dt;

        private static string Q(string ad) { return "[" + ad + "]"; }

        public DataRow SelectedRow
        {
            get
            {
                if (Grid.CurrentRow == null) return null;
                var v = Grid.CurrentRow.DataBoundItem as DataRowView;
                return v == null ? null : v.Row;
            }
        }

        // Formdaki bir metin kutusunun değerini verir (müşteri kodu üretirken kullanılır)
        public string GetText(string col)
        {
            var f = Fields.FirstOrDefault(x => x.Col == col);
            if (f == null || f.Type != FieldType.Text) return "";
            return ((TextBox)f.Input).Text.Trim();
        }

        public void Build()
        {
            Dock = DockStyle.Fill;

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            Grid.Dock = DockStyle.Fill;
            Ui.GridStil(Grid);
            Grid.SelectionChanged += Grid_SelectionChanged;

            pnlInputs.Dock = DockStyle.Fill;
            pnlInputs.FlowDirection = FlowDirection.LeftToRight;
            pnlInputs.WrapContents = true;
            pnlInputs.AutoScroll = true;
            pnlInputs.Padding = new Padding(6, 6, 6, 0);
            pnlInputs.BackColor = Tema.Aktif.Panel;

            ButtonPanel.Dock = DockStyle.Fill;
            ButtonPanel.FlowDirection = FlowDirection.LeftToRight;
            ButtonPanel.Padding = new Padding(6, 8, 6, 0);

            foreach (var f in Fields)
            {
                var box = new Panel { Width = 205, Height = 54, Margin = new Padding(4) };
                var lbl = new Label
                {
                    Text = f.Caption + (f.Required ? " *" : ""),
                    Location = new Point(0, 0),
                    AutoSize = true
                };
                Control c;
                switch (f.Type)
                {
                    case FieldType.Integer:
                        c = new NumericUpDown { Minimum = f.Min, Maximum = f.Max, DecimalPlaces = 0 };
                        break;
                    case FieldType.Decimal:
                        c = new NumericUpDown
                        {
                            Minimum = f.Min,
                            Maximum = f.Max,
                            DecimalPlaces = f.Decimals,
                            Increment = f.Decimals > 0 ? 0.01m : 1m
                        };
                        break;
                    case FieldType.Date:
                        c = new DateTimePicker { Format = DateTimePickerFormat.Short };
                        break;
                    case FieldType.Combo:
                        var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                        Ui.Doldur(cb, f.LookupSql);
                        c = cb;
                        break;
                    default:
                        c = new TextBox();
                        break;
                }
                c.Location = new Point(0, 20);
                c.Width = 195;
                f.Input = c;
                box.Controls.Add(lbl);
                box.Controls.Add(c);
                pnlInputs.Controls.Add(box);

                Headers[f.Col] = f.Caption;
                if (!string.IsNullOrEmpty(f.DisplayCol)) Headers[f.DisplayCol] = f.Caption;
            }

            ButtonPanel.Controls.Add(Btn("Ekle", Tema.Aktif.Birincil, Ekle_Click));
            ButtonPanel.Controls.Add(Btn("Güncelle", Tema.Aktif.Vurgu, Guncelle_Click));
            ButtonPanel.Controls.Add(Btn("Sil", Tema.Aktif.Tehlike, Sil_Click));
            ButtonPanel.Controls.Add(Btn("Temizle", Tema.Aktif.Notr, (s, e) => Temizle()));

            layout.Controls.Add(Grid, 0, 0);
            layout.Controls.Add(pnlInputs, 0, 1);
            layout.Controls.Add(ButtonPanel, 0, 2);
            Controls.Add(layout);

            Reload();
        }

        private Button Btn(string text, Color renk, EventHandler h)
        {
            var b = new Button
            {
                Text = text,
                Width = 100,
                Height = 32,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            Ui.ButonStil(b, renk);
            b.Click += h;
            return b;
        }

        // ---------- Veri yükleme ----------
        public void Reload()
        {
            dt = Db.Query(ListSql);
            Grid.DataSource = dt;
            ColumnAyarla();
            Temizle();      // ilk satır otomatik seçilmesin, kutular boş gelsin
        }

        public void RefreshLookups()
        {
            foreach (var f in Fields)
                if (f.Type == FieldType.Combo) Ui.Doldur((ComboBox)f.Input, f.LookupSql);
        }

        private void ColumnAyarla()
        {
            // PK ve FK kolonları gizlenir (KeepVisible hariç: SiparişNo)
            var gizle = new HashSet<string>(PkCols);
            foreach (var f in Fields) if (f.Type == FieldType.Combo) gizle.Add(f.Col);

            foreach (DataGridViewColumn col in Grid.Columns)
            {
                col.Visible = !(gizle.Contains(col.Name) && !KeepVisible.Contains(col.Name));
                if (Headers.ContainsKey(col.Name)) col.HeaderText = Headers[col.Name];
                var f = Fields.FirstOrDefault(x => x.Col == col.Name);
                if (f != null && f.Type == FieldType.Decimal) col.DefaultCellStyle.Format = "N" + f.Decimals;
                if (f != null && f.Type == FieldType.Date) col.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var r = SelectedRow;
            if (r != null) FillInputs(r);
        }

        private void FillInputs(DataRow r)
        {
            foreach (var f in Fields)
            {
                if (!r.Table.Columns.Contains(f.Col)) continue;
                object v = r[f.Col];
                bool bos = (v == DBNull.Value);
                switch (f.Type)
                {
                    case FieldType.Text:
                        ((TextBox)f.Input).Text = bos ? "" : v.ToString();
                        break;
                    case FieldType.Integer:
                    case FieldType.Decimal:
                        var n = (NumericUpDown)f.Input;
                        decimal d = bos ? 0 : Math.Round(Convert.ToDecimal(v), f.Decimals);
                        n.Value = Math.Min(Math.Max(d, n.Minimum), n.Maximum);
                        break;
                    case FieldType.Date:
                        var dtp = (DateTimePicker)f.Input;
                        DateTime tarih = bos ? DateTime.Today : Convert.ToDateTime(v);
                        dtp.Value = (tarih < dtp.MinDate || tarih > dtp.MaxDate) ? DateTime.Today : tarih;
                        break;
                    case FieldType.Combo:
                        var cb = (ComboBox)f.Input;
                        if (bos) cb.SelectedIndex = -1; else cb.SelectedValue = v;
                        break;
                }
            }
        }

        public void Temizle()
        {
            foreach (var f in Fields)
            {
                switch (f.Type)
                {
                    case FieldType.Text: ((TextBox)f.Input).Text = ""; break;
                    case FieldType.Integer:
                    case FieldType.Decimal:
                        var n = (NumericUpDown)f.Input;
                        n.Value = Math.Min(Math.Max(0, n.Minimum), n.Maximum);
                        break;
                    case FieldType.Date: ((DateTimePicker)f.Input).Value = DateTime.Today; break;
                    case FieldType.Combo:
                        var cb = (ComboBox)f.Input;
                        cb.SelectedIndex = -1;
                        break;
                }
            }
            Grid.ClearSelection();
            Grid.CurrentCell = null;   // "seçili kayıt yok" durumu
        }

        private object GetValue(Field f)
        {
            switch (f.Type)
            {
                case FieldType.Text:
                    string t = ((TextBox)f.Input).Text.Trim();
                    return t.Length == 0 ? (object)DBNull.Value : t;
                case FieldType.Integer:
                    return (int)((NumericUpDown)f.Input).Value;
                case FieldType.Decimal:
                    return ((NumericUpDown)f.Input).Value;
                case FieldType.Date:
                    return ((DateTimePicker)f.Input).Value.Date;
                default:
                    var cb = (ComboBox)f.Input;
                    return cb.SelectedValue ?? DBNull.Value;
            }
        }

        private bool Dogrula()
        {
            foreach (var f in Fields)
            {
                if (!f.Required) continue;
                bool bos = GetValue(f) == DBNull.Value;
                if (bos)
                {
                    Ui.Uyar("'" + f.Caption + "' alanı boş bırakılamaz.");
                    f.Input.Focus();
                    return false;
                }
            }
            return true;
        }

        private void Degisti()
        {
            if (DataChanged != null) DataChanged(this, EventArgs.Empty);
        }

        // ---------- CRUD ----------
        private void Ekle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                var cols = new List<string>();
                var ps = new List<SqlParameter>();

                if (NewKey != null)     // PK'yi (ör. MüşteriNo, ÇalışanNo) kod üretir
                {
                    cols.Add(Q(PkCols[0]));
                    ps.Add(new SqlParameter("@p" + ps.Count, NewKey(this)));
                }
                foreach (var f in Fields)
                {
                    cols.Add(Q(f.Col));
                    ps.Add(new SqlParameter("@p" + ps.Count, GetValue(f)));
                }

                // Formda olmayan ama zorunlu kolonlar (ör. Ürünler.Tükendi)
                foreach (var kv in Sabitler)
                {
                    cols.Add(Q(kv.Key));
                    ps.Add(new SqlParameter("@p" + ps.Count, kv.Value));
                }

                string pars = string.Join(", ", ps.Select(p => p.ParameterName));
                string sql = "INSERT INTO " + Q(Table) + " (" + string.Join(", ", cols) + ") VALUES (" + pars + ")";
                Db.Exec(sql, ps.ToArray());

                Degisti();      // tüm ekranlar yenilenir
                Temizle();
                Ui.Bilgi("Kayıt başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "ekle"));
            }
        }

        private void Guncelle_Click(object sender, EventArgs e)
        {
            var row = SelectedRow;
            if (row == null) { Ui.Uyar("Önce listeden güncellenecek kaydı seçiniz."); return; }
            if (!Dogrula()) return;
            try
            {
                var sets = new List<string>();
                var ps = new List<SqlParameter>();
                foreach (var f in Fields)
                {
                    sets.Add(Q(f.Col) + " = @p" + ps.Count);
                    ps.Add(new SqlParameter("@p" + ps.Count, GetValue(f)));
                }
                var wh = new List<string>();
                for (int i = 0; i < PkCols.Length; i++)
                {
                    wh.Add(Q(PkCols[i]) + " = @k" + i);
                    ps.Add(new SqlParameter("@k" + i, row[PkCols[i]]));
                }

                Db.Exec("UPDATE " + Q(Table) + " SET " + string.Join(", ", sets) +
                        " WHERE " + string.Join(" AND ", wh), ps.ToArray());
                Degisti();
                Temizle();
                Ui.Bilgi("Kayıt başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "guncelle"));
            }
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            var row = SelectedRow;
            if (row == null) { Ui.Uyar("Önce listeden silinecek kaydı seçiniz."); return; }

            if (MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?", "Silme Onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                var wh = new List<string>();
                var ps = new List<SqlParameter>();
                for (int i = 0; i < PkCols.Length; i++)
                {
                    wh.Add(Q(PkCols[i]) + " = @k" + i);
                    ps.Add(new SqlParameter("@k" + i, row[PkCols[i]]));
                }
                Db.Exec("DELETE FROM " + Q(Table) + " WHERE " + string.Join(" AND ", wh), ps.ToArray());
                Degisti();
                Temizle();
                Ui.Bilgi("Kayıt silindi.");
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "sil"));    // Foreign Key hatası burada güzel mesaja dönüşür
            }
        }
    }

    // =====================================================================
    //  4) ANA FORM
    // =====================================================================
    public partial class Form1 : Form
    {
        private CrudPanel crudMusteri, crudCalisan, crudNakliyeci, crudUrun, crudKategori, crudSatici, crudSiparis, crudDetay;
        private List<CrudPanel> paneller = new List<CrudPanel>();
        private NumericUpDown nudStok;
        private DataTable sepet;
        private bool yuklendi = false;
        private static readonly Random rnd = new Random();

        // IDENTITY olmayan tablolarda yeni PK = MAX + 1
        private static Func<CrudPanel, object> MaxKey(string tablo, string pk)
        {
            return p => Convert.ToInt32(Db.Scalar($"SELECT ISNULL(MAX([{pk}]), 0) + 1 FROM [{tablo}]"));
        }

        // ---------- Combo sorguları (Id + Txt) ----------
        static readonly string SqlMusteriCombo =
            $@"SELECT [{S.MusteriNo}] AS Id, [{S.MusteriAdi}] + ' ' + [{S.MusteriSoyadi}] AS Txt
               FROM [{S.Musteriler}] ORDER BY [{S.MusteriAdi}], [{S.MusteriSoyadi}]";

        static readonly string SqlCalisanCombo =
            $@"SELECT [{S.CalisanNo}] AS Id, [{S.CalisanAdi}] + ' ' + [{S.CalisanSoyadi}] AS Txt
               FROM [{S.Calisanlar}] ORDER BY [{S.CalisanAdi}]";

        static readonly string SqlNakliyeciCombo =
            $@"SELECT [{S.NakliyeciNo}] AS Id, [{S.NakliyeciSirket}] AS Txt
               FROM [{S.Nakliyeciler}] ORDER BY [{S.NakliyeciSirket}]";

        static readonly string SqlKategoriCombo =
            $@"SELECT [{S.KategoriNo}] AS Id, [{S.KategoriAdi}] AS Txt
               FROM [{S.Kategoriler}] ORDER BY [{S.KategoriAdi}]";

        static readonly string SqlSaticiCombo =
            $@"SELECT [{S.SaticiNo}] AS Id, [{S.SaticiFirma}] AS Txt
               FROM [{S.Saticilar}] ORDER BY [{S.SaticiFirma}]";

        static readonly string SqlUrunCombo =
            $@"SELECT [{S.UrunNo}] AS Id, [{S.UrunAdi}] AS Txt
               FROM [{S.Urunler}] ORDER BY [{S.UrunAdi}]";

        static readonly string SqlSiparisCombo =
            $@"SELECT o.[{S.SiparisNo}] AS Id,
                      'Sipariş ' + CAST(o.[{S.SiparisNo}] AS varchar(10)) + ' - ' + m.[{S.MusteriAdi}] + ' ' + m.[{S.MusteriSoyadi}] AS Txt
               FROM [{S.Siparisler}] o
               JOIN [{S.Musteriler}] m ON m.[{S.MusteriNo}] = o.[{S.SiparisMusteri}]
               ORDER BY o.[{S.SiparisNo}] DESC";

        // ---------- Dashboard (Flat Table) sorgusu ----------
        static readonly string DashSql =
            $@"SELECT o.[{S.SiparisNo}] AS [Sipariş No],
                      m.[{S.MusteriAdi}] + ' ' + m.[{S.MusteriSoyadi}] AS [Müşteri Adı],
                      e.[{S.CalisanAdi}] + ' ' + e.[{S.CalisanSoyadi}] AS [Sorumlu Çalışan],
                      n.[{S.NakliyeciSirket}] AS [Nakliyeci],
                      o.[{S.SiparisTarih}] AS [Sipariş Tarihi],
                      p.[{S.UrunAdi}] AS [Ürün Adı],
                      k.[{S.KategoriAdi}] AS [Kategori],
                      s.[{S.SaticiFirma}] AS [Satıcı Firma],
                      d.[{S.DetayFiyat}] AS [Birim Fiyat],
                      d.[{S.DetayMiktar}] AS [Adet],
                      CASE WHEN d.[{S.DetayIndirim}] > 0
                           THEN 'İndirimli (%' + CAST(CAST(ROUND(d.[{S.DetayIndirim}] * 100, 0) AS int) AS varchar(10)) + ')'
                           ELSE 'İndirimsiz' END AS [İndirim Durumu],
                      CAST(d.[{S.DetayFiyat}] * d.[{S.DetayMiktar}] * (1 - d.[{S.DetayIndirim}]) AS decimal(18,2)) AS [Tutar]
               FROM [{S.Siparisler}] o
               JOIN [{S.Musteriler}] m ON m.[{S.MusteriNo}] = o.[{S.SiparisMusteri}]
               LEFT JOIN [{S.Calisanlar}] e ON e.[{S.CalisanNo}] = o.[{S.SiparisCalisan}]
               LEFT JOIN [{S.Nakliyeciler}] n ON n.[{S.NakliyeciNo}] = o.[{S.SiparisNakliyeci}]
               JOIN [{S.Detaylar}] d ON d.[{S.SiparisNo}] = o.[{S.SiparisNo}]
               JOIN [{S.Urunler}] p ON p.[{S.UrunNo}] = d.[{S.UrunNo}]
               LEFT JOIN [{S.Kategoriler}] k ON k.[{S.KategoriNo}] = p.[{S.KategoriNo}]
               LEFT JOIN [{S.Saticilar}] s ON s.[{S.SaticiNo}] = p.[{S.SaticiNo}]";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                TemaUygula();
                ModernArayuzKur();
                Ui.GridStil(dgvDashboard);
                Ui.GridStil(dgvSepet);
                dgvSepet.MultiSelect = false;

                PanelleriKur();
                SepetKur();
                YukleSiparisCombolari();
                DashboardYukle();
                StokLabelGuncelle();
                yuklendi = true;
                SidebarGuncelle();
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "yukle"));
            }
        }

        // Seçili temanın renklerini formdaki sabit kontrollere uygular
        private void TemaUygula()
        {
            var t = Tema.Aktif;
            BackColor = t.Zemin;
            foreach (TabPage tp in tabMain.TabPages) tp.BackColor = t.Zemin;
            pnlUst.BackColor = t.Panel;
            grpSiparis.BackColor = Color.White;
            grpUrun.BackColor = Color.White;

            Ui.ButonStil(btnAraTemizle, t.Notr);
            Ui.ButonStil(btnUrunEkle, t.Birincil);
            Ui.ButonStil(btnMiktarGuncelle, t.Vurgu);
            Ui.ButonStil(btnUrunCikar, t.Tehlike);
            Ui.ButonStil(btnSepetTemizle, t.Notr);
            Ui.ButonStil(btnSiparisVer, t.Birincil);
            lblToplam.ForeColor = t.Birincil;
            lblStok.ForeColor = t.Birincil;
        }

        // -----------------------------------------------------------------
        //  MODERN ARAYÜZ: sol menü + üst başlık + özet kartları
        // -----------------------------------------------------------------
        private Panel pnlYan, pnlBaslik, pnlKartlar;
        private FlowLayoutPanel pnlNav;
        private Label lblSayfa, lblBugun, lblKartSiparis, lblKartCiro, lblKartMusteri, lblKartUrun;
        private List<Button> navButonlar;

        private void ModernArayuzKur()
        {
            var t = Tema.Aktif;

            // Pencere boyutu
            var wa = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(1200, wa.Width), Math.Min(680, wa.Height));
            Size = new Size(Math.Min(1340, wa.Width), Math.Min(780, wa.Height));
            CenterToScreen();

            // Sekme başlıklarını gizle (sayfalar yine TabControl içinde, geçişi sol menü yapar)
            tabMain.Appearance = TabAppearance.FlatButtons;
            tabMain.ItemSize = new Size(0, 1);
            tabMain.SizeMode = TabSizeMode.Fixed;

            // Yeni Sipariş sayfası: üstte iki grup, altta sabit "Sipariş Ver" paneli, ortada sepet (Fill)
            tabYeni.AutoScroll = false;
            tabYeni.Padding = new Padding(10);
            var pnlSepetAlt = tabYeni.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Bottom);
            grpSiparis.Dock = DockStyle.Top;
            grpUrun.Dock = DockStyle.Top;
            dgvSepet.Dock = DockStyle.Fill;
            // Dock sırası (arkadan öne): alt panel -> Sipariş grubu -> Ürün grubu -> sepet (kalan alanı doldurur)
            tabYeni.Controls.SetChildIndex(dgvSepet, 0);
            tabYeni.Controls.SetChildIndex(grpUrun, 1);
            tabYeni.Controls.SetChildIndex(grpSiparis, 2);
            if (pnlSepetAlt != null) tabYeni.Controls.SetChildIndex(pnlSepetAlt, 3);

            // ---- Üst başlık ----
            pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            lblSayfa = new Label
            {
                AutoSize = true,
                Location = new Point(20, 13),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
            lblBugun = new Label
            {
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 300,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"))
            };
            var cizgi = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(226, 232, 240) };
            pnlBaslik.Controls.Add(lblSayfa);
            pnlBaslik.Controls.Add(lblBugun);
            pnlBaslik.Controls.Add(cizgi);

            // ---- Sol menü ----
            pnlYan = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = t.Yan };

            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = t.Yan };
            pnlLogo.Controls.Add(new Label
            {
                Text = "Bahçe İşleri",
                AutoSize = true,
                Location = new Point(18, 16),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            });
            pnlLogo.Controls.Add(new Label
            {
                Text = "Yönetim Sistemi",
                AutoSize = true,
                Location = new Point(20, 50),
                ForeColor = Color.FromArgb(160, 174, 192),
                Font = new Font("Segoe UI", 9F)
            });

            pnlNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = t.Yan,
                Padding = new Padding(0, 4, 0, 0)
            };

            navButonlar = new List<Button>();
            foreach (TabPage tp in tabMain.TabPages)
            {
                var b = new Button
                {
                    Text = "   " + (tp == tabDashboard ? "Dashboard" : tp.Text),
                    Tag = tp,
                    Width = 190,
                    Height = 44,
                    Margin = new Padding(0),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10F),
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) => tabMain.SelectedTab = (TabPage)((Button)s).Tag;
                pnlNav.Controls.Add(b);
                navButonlar.Add(b);
            }

            var btnCikis = new Button
            {
                Text = "   Çıkış",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = t.Yan,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatAppearance.MouseOverBackColor = Ui.Aydin(t.Yan, 18);
            btnCikis.Click += (s, e) => Close();

            pnlYan.Controls.Add(pnlNav);     // Fill önce
            pnlYan.Controls.Add(btnCikis);   // Bottom
            pnlYan.Controls.Add(pnlLogo);    // Top

            // Fill olan tabMain zaten ekli; kenarlara yaslananlar sonradan eklenir
            Controls.Add(pnlBaslik);
            Controls.Add(pnlYan);

            // ---- Dashboard özet kartları ----
            pnlKartlar = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = t.Zemin, Padding = new Padding(12, 12, 0, 0) };
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = t.Zemin, WrapContents = false };
            akis.Controls.Add(Kart("Toplam Sipariş", Color.FromArgb(59, 130, 246), out lblKartSiparis));
            akis.Controls.Add(Kart("Toplam Ciro", Color.FromArgb(34, 197, 94), out lblKartCiro));
            akis.Controls.Add(Kart("Müşteri Sayısı", Color.FromArgb(249, 115, 22), out lblKartMusteri));
            akis.Controls.Add(Kart("Ürün Çeşidi", Color.FromArgb(168, 85, 247), out lblKartUrun));
            pnlKartlar.Controls.Add(akis);
            tabDashboard.Controls.Add(pnlKartlar);   // en son eklenen en üstte durur
        }

        private Panel Kart(string baslik, Color renk, out Label deger)
        {
            var kart = new Panel { Width = 235, Height = 78, BackColor = Color.White, Margin = new Padding(0, 0, 14, 0) };
            var kenar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = renk };
            var lbl = new Label
            {
                Text = baslik,
                AutoSize = true,
                Location = new Point(16, 10),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 9F)
            };
            deger = new Label
            {
                Text = "-",
                AutoSize = true,
                Location = new Point(14, 32),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold)
            };
            kart.Controls.Add(deger);
            kart.Controls.Add(lbl);
            kart.Controls.Add(kenar);
            return kart;
        }

        private void KartYukle()
        {
            if (lblKartSiparis == null) return;

            object siparis = Db.Scalar($"SELECT COUNT(*) FROM [{S.Siparisler}]");
            object ciro = Db.Scalar($"SELECT ISNULL(SUM([{S.DetayFiyat}] * [{S.DetayMiktar}] * (1 - [{S.DetayIndirim}])), 0) FROM [{S.Detaylar}]");
            object musteri = Db.Scalar($"SELECT COUNT(*) FROM [{S.Musteriler}]");
            object urun = Db.Scalar($"SELECT COUNT(*) FROM [{S.Urunler}]");

            lblKartSiparis.Text = Convert.ToInt32(siparis).ToString("N0");
            lblKartCiro.Text = Convert.ToDecimal(ciro).ToString("N2") + " ₺";
            lblKartMusteri.Text = Convert.ToInt32(musteri).ToString("N0");
            lblKartUrun.Text = Convert.ToInt32(urun).ToString("N0");
        }

        // Sol menüde aktif sayfayı vurgular, üst başlığı günceller
        private void SidebarGuncelle()
        {
            if (navButonlar == null) return;
            var t = Tema.Aktif;
            foreach (var b in navButonlar)
            {
                bool aktif = ReferenceEquals(b.Tag, tabMain.SelectedTab);
                b.BackColor = aktif ? t.Birincil : t.Yan;
                b.ForeColor = aktif ? Color.White : Color.FromArgb(203, 213, 225);
                b.Font = new Font("Segoe UI", 10F, aktif ? FontStyle.Bold : FontStyle.Regular);
                b.FlatAppearance.MouseOverBackColor = aktif ? t.Birincil : Ui.Aydin(t.Yan, 18);
            }
            lblSayfa.Text = tabMain.SelectedTab == null ? "" : tabMain.SelectedTab.Text;
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            SidebarGuncelle();
            if (!yuklendi) return;
            try
            {
                if (tabMain.SelectedTab == tabDashboard) DashboardYukle();
            }
            catch (Exception ex) { Ui.Hata(Db.FriendlyError(ex, "yukle")); }
        }

        // Müşteri kodu: Soyadın ilk 3 harfi + Adın ilk 2 harfi (Arda Özer -> ÖZEAR)
        private object YeniMusteriKodu(string ad, string soyad)
        {
            var tr = new System.Globalization.CultureInfo("tr-TR");
            string a = new string(ad.Where(char.IsLetterOrDigit).ToArray());
            string s = new string(soyad.Where(char.IsLetterOrDigit).ToArray());

            string kod = ((s.Length >= 3 ? s.Substring(0, 3) : s) + (a.Length >= 2 ? a.Substring(0, 2) : a)).ToUpper(tr);
            if (kod.Length == 0) kod = "MUSTR";

            if (!KodVarMi(kod)) return kod;

            // Aynı kod başkasında varsa son harfin yerine 1, 2, 3 ... koyarak benzersiz yap
            string govde = kod.Length >= 5 ? kod.Substring(0, 4) : kod;
            for (int i = 1; i <= 9; i++)
            {
                string k = govde + i;
                if (!KodVarMi(k)) return k;
            }

            // Son çare: rastgele kod
            const string harfler = "ABCDEFGHJKLMNPRSTUVYZ";
            while (true)
            {
                var r = new char[5];
                for (int i = 0; i < 5; i++) r[i] = harfler[rnd.Next(harfler.Length)];
                string k = new string(r);
                if (!KodVarMi(k)) return k;
            }
        }

        private bool KodVarMi(string kod)
        {
            object sonuc = Db.Scalar($"SELECT COUNT(*) FROM [{S.Musteriler}] WHERE [{S.MusteriNo}] = @k",
                                     new SqlParameter("@k", kod));
            return Convert.ToInt32(sonuc) > 0;
        }

        // -----------------------------------------------------------------
        //  CRUD PANELLERİNİN KURULUMU
        // -----------------------------------------------------------------
        private void PanelleriKur()
        {
            crudMusteri = new CrudPanel
            {
                Table = S.Musteriler,
                PkCols = new[] { S.MusteriNo },
                NewKey = p => YeniMusteriKodu(p.GetText(S.MusteriAdi), p.GetText(S.MusteriSoyadi)),
                ListSql = $@"SELECT [{S.MusteriNo}], [{S.MusteriAdi}], [{S.MusteriSoyadi}], [{S.MusteriAdres}],
                                    [{S.MusteriIlce}], [{S.MusteriIl}], [{S.MusteriTel}]
                             FROM [{S.Musteriler}] ORDER BY [{S.MusteriAdi}], [{S.MusteriSoyadi}]",
                Fields =
                {
                    Field.Text(S.MusteriAdi, "Adı", true),
                    Field.Text(S.MusteriSoyadi, "Soyadı", true),
                    Field.Text(S.MusteriAdres, "Adres", false),
                    Field.Text(S.MusteriIlce, "İlçe", false),
                    Field.Text(S.MusteriIl, "İl", false),
                    Field.Text(S.MusteriTel, "Telefon", false)
                }
            };

            crudCalisan = new CrudPanel
            {
                Table = S.Calisanlar,
                PkCols = new[] { S.CalisanNo },
                NewKey = MaxKey(S.Calisanlar, S.CalisanNo),
                ListSql = $@"SELECT [{S.CalisanNo}], [{S.CalisanAdi}], [{S.CalisanSoyadi}], [{S.CalisanUnvan}], [{S.CalisanIl}]
                             FROM [{S.Calisanlar}] ORDER BY [{S.CalisanAdi}]",
                Fields =
                {
                    Field.Text(S.CalisanAdi, "Adı", true),
                    Field.Text(S.CalisanSoyadi, "Soyadı", true),
                    Field.Text(S.CalisanUnvan, "Ünvan", false),
                    Field.Text(S.CalisanIl, "İl", false)
                }
            };

            crudNakliyeci = new CrudPanel
            {
                Table = S.Nakliyeciler,
                PkCols = new[] { S.NakliyeciNo },
                NewKey = MaxKey(S.Nakliyeciler, S.NakliyeciNo),
                ListSql = $@"SELECT [{S.NakliyeciNo}], [{S.NakliyeciSirket}], [{S.NakliyeciKisi}], [{S.NakliyeciTel}]
                             FROM [{S.Nakliyeciler}] ORDER BY [{S.NakliyeciSirket}]",
                Fields =
                {
                    Field.Text(S.NakliyeciSirket, "Nakliyeci Firma Adı", true),
                    Field.Text(S.NakliyeciKisi, "Yetkili Kişi", false),
                    Field.Text(S.NakliyeciTel, "Telefon", false)
                }
            };

            crudKategori = new CrudPanel
            {
                Table = S.Kategoriler,
                PkCols = new[] { S.KategoriNo },
                NewKey = MaxKey(S.Kategoriler, S.KategoriNo),
                ListSql = $@"SELECT [{S.KategoriNo}], [{S.KategoriAdi}], [{S.KategoriAciklama}]
                             FROM [{S.Kategoriler}] ORDER BY [{S.KategoriAdi}]",
                Fields =
                {
                    Field.Text(S.KategoriAdi, "Kategori Adı", true),
                    Field.Text(S.KategoriAciklama, "Açıklama", false)
                }
            };

            crudSatici = new CrudPanel
            {
                Table = S.Saticilar,
                PkCols = new[] { S.SaticiNo },
                NewKey = MaxKey(S.Saticilar, S.SaticiNo),
                ListSql = $@"SELECT [{S.SaticiNo}], [{S.SaticiFirma}], [{S.SaticiKisi}], [{S.SaticiIl}], [{S.SaticiTel}]
                             FROM [{S.Saticilar}] ORDER BY [{S.SaticiFirma}]",
                Fields =
                {
                    Field.Text(S.SaticiFirma, "Satıcı Firma Adı", true),
                    Field.Text(S.SaticiKisi, "Yetkili Kişi", false),
                    Field.Text(S.SaticiIl, "İl", false),
                    Field.Text(S.SaticiTel, "Telefon", false)
                }
            };

            crudUrun = new CrudPanel
            {
                Table = S.Urunler,
                PkCols = new[] { S.UrunNo },
                NewKey = MaxKey(S.Urunler, S.UrunNo),
                Sabitler = { { "Tükendi", false } },     // formda olmayan zorunlu (bit, NOT NULL) kolon
                ListSql = $@"SELECT p.[{S.UrunNo}], p.[{S.UrunAdi}],
                                    p.[{S.KategoriNo}], k.[{S.KategoriAdi}],
                                    p.[{S.SaticiNo}], s.[{S.SaticiFirma}] AS SaticiAdi,
                                    p.[{S.UrunFiyat}], p.[{S.UrunStok}]
                             FROM [{S.Urunler}] p
                             LEFT JOIN [{S.Kategoriler}] k ON k.[{S.KategoriNo}] = p.[{S.KategoriNo}]
                             LEFT JOIN [{S.Saticilar}] s ON s.[{S.SaticiNo}] = p.[{S.SaticiNo}]
                             ORDER BY p.[{S.UrunAdi}]",
                Fields =
                {
                    Field.Text(S.UrunAdi, "Ürün Adı", true),
                    Field.Combo(S.KategoriNo, "Kategori", S.KategoriAdi, SqlKategoriCombo),
                    Field.Combo(S.SaticiNo, "Satıcı Firma", "SaticiAdi", SqlSaticiCombo),
                    Field.Dec(S.UrunFiyat, "Birim Fiyat", 0, 10000000, 2),
                    Field.Int(S.UrunStok, "Stok Adedi", 0, 32767)
                }
            };

            crudSiparis = new CrudPanel
            {
                Table = S.Siparisler,
                PkCols = new[] { S.SiparisNo },
                NewKey = MaxKey(S.Siparisler, S.SiparisNo),
                KeepVisible = { S.SiparisNo },     // SiparişNo hariç tüm ID'ler gizlenir
                Headers = { { S.SiparisNo, "Sipariş No" } },
                ListSql = $@"SELECT o.[{S.SiparisNo}],
                                    o.[{S.SiparisMusteri}], m.[{S.MusteriAdi}] + ' ' + m.[{S.MusteriSoyadi}] AS MusteriAdi,
                                    o.[{S.SiparisCalisan}], e.[{S.CalisanAdi}] + ' ' + e.[{S.CalisanSoyadi}] AS CalisanAdi,
                                    o.[{S.SiparisNakliyeci}], n.[{S.NakliyeciSirket}] AS NakliyeciAdi,
                                    o.[{S.SiparisTarih}]
                             FROM [{S.Siparisler}] o
                             LEFT JOIN [{S.Musteriler}] m ON m.[{S.MusteriNo}] = o.[{S.SiparisMusteri}]
                             LEFT JOIN [{S.Calisanlar}] e ON e.[{S.CalisanNo}] = o.[{S.SiparisCalisan}]
                             LEFT JOIN [{S.Nakliyeciler}] n ON n.[{S.NakliyeciNo}] = o.[{S.SiparisNakliyeci}]
                             ORDER BY o.[{S.SiparisNo}] DESC",
                Fields =
                {
                    Field.Combo(S.SiparisMusteri, "Müşteri", "MusteriAdi", SqlMusteriCombo),
                    Field.Combo(S.SiparisCalisan, "Sorumlu Çalışan", "CalisanAdi", SqlCalisanCombo),
                    Field.Combo(S.SiparisNakliyeci, "Nakliyeci", "NakliyeciAdi", SqlNakliyeciCombo),
                    Field.Date(S.SiparisTarih, "Sipariş Tarihi")
                }
            };

            crudDetay = new CrudPanel
            {
                Table = S.Detaylar,
                PkCols = new[] { S.SiparisNo, S.UrunNo },
                KeepVisible = { S.SiparisNo },
                Headers = { { S.SiparisNo, "Sipariş No" } },
                ListSql = $@"SELECT d.[{S.SiparisNo}], d.[{S.UrunNo}], p.[{S.UrunAdi}],
                                    d.[{S.DetayFiyat}], d.[{S.DetayMiktar}], d.[{S.DetayIndirim}]
                             FROM [{S.Detaylar}] d
                             JOIN [{S.Urunler}] p ON p.[{S.UrunNo}] = d.[{S.UrunNo}]
                             ORDER BY d.[{S.SiparisNo}] DESC, p.[{S.UrunAdi}]",
                Fields =
                {
                    Field.Combo(S.SiparisNo, "Sipariş No", null, SqlSiparisCombo),
                    Field.Combo(S.UrunNo, "Ürün", S.UrunAdi, SqlUrunCombo),
                    Field.Dec(S.DetayFiyat, "Birim Fiyat", 0, 10000000, 2),
                    Field.Int(S.DetayMiktar, "Adet", 1, 32767),
                    Field.Dec(S.DetayIndirim, "İndirim (0 - 1 arası)", 0, 1, 2)
                }
            };

            Yerlestir(crudMusteri, tabMusteri);
            Yerlestir(crudCalisan, tabCalisan);
            Yerlestir(crudNakliyeci, tabNakliyeci);
            Yerlestir(crudUrun, tabUrun);
            Yerlestir(crudKategori, tabKategori);
            Yerlestir(crudSatici, tabSatici);
            Yerlestir(crudSiparis, tabSiparis);
            Yerlestir(crudDetay, tabDetay);

            StokGirisEkle();
        }

        private void Yerlestir(CrudPanel p, TabPage tab)
        {
            p.Build();
            p.DataChanged += (s, e) => TumunuYenile();
            tab.Controls.Add(p);
            paneller.Add(p);
        }

        // Herhangi bir CRUD işleminden sonra tüm ekranları senkron tutar
        private void TumunuYenile()
        {
            foreach (var p in paneller) { p.RefreshLookups(); p.Reload(); }
            YukleSiparisCombolari();
            DashboardYukle();
            StokLabelGuncelle();
        }

        // -----------------------------------------------------------------
        //  STOK GİRİŞİ (Ürünler sekmesi)
        // -----------------------------------------------------------------
        private void StokGirisEkle()
        {
            var lbl = new Label { Text = "Stok Girişi (adet):", AutoSize = true, Margin = new Padding(25, 8, 3, 0) };
            nudStok = new NumericUpDown { Minimum = 1, Maximum = 32767, Value = 10, Width = 80, Margin = new Padding(3, 5, 3, 0) };
            var btn = new Button
            {
                Text = "Stok Ekle",
                Width = 100,
                Height = 32,
                BackColor = Tema.Aktif.Uyari,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            Ui.ButonStil(btn, Tema.Aktif.Uyari);
            btn.Click += StokEkle_Click;
            crudUrun.ButtonPanel.Controls.Add(lbl);
            crudUrun.ButtonPanel.Controls.Add(nudStok);
            crudUrun.ButtonPanel.Controls.Add(btn);
        }

        private void StokEkle_Click(object sender, EventArgs e)
        {
            var row = crudUrun.SelectedRow;
            if (row == null) { Ui.Uyar("Önce listeden stok girişi yapılacak ürünü seçiniz."); return; }
            try
            {
                int id = Convert.ToInt32(row[S.UrunNo]);
                string ad = Convert.ToString(row[S.UrunAdi]);
                int miktar = (int)nudStok.Value;
                int mevcut = StokGetir(id);

                if (mevcut + miktar > 32767)
                {
                    Ui.Uyar("Stok en fazla 32.767 olabilir. Şu an stok: " + mevcut);
                    return;
                }

                Db.Exec($"UPDATE [{S.Urunler}] SET [{S.UrunStok}] = ISNULL([{S.UrunStok}], 0) + @m WHERE [{S.UrunNo}] = @id",
                        new SqlParameter("@m", miktar), new SqlParameter("@id", id));

                int yeni = StokGetir(id);
                TumunuYenile();
                crudUrun.Temizle();
                Ui.Bilgi("'" + ad + "' ürününe " + miktar + " adet stok eklendi.\nYeni stok: " + yeni);
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "stok"));
            }
        }

        // -----------------------------------------------------------------
        //  DASHBOARD
        // -----------------------------------------------------------------
        private void DashboardYukle()
        {
            string ara = txtAra.Text.Trim();
            if (ara.Length == 0) KartYukle();
            string sql = DashSql;
            SqlParameter[] ps = null;
            if (ara.Length > 0)
            {
                sql += $" WHERE (m.[{S.MusteriAdi}] + ' ' + m.[{S.MusteriSoyadi}]) LIKE @ara";
                ps = new[] { new SqlParameter("@ara", "%" + ara + "%") };
            }
            sql += $" ORDER BY o.[{S.SiparisNo}] DESC, p.[{S.UrunAdi}]";

            dgvDashboard.DataSource = Db.Query(sql, ps);

            // Kolon genişlik oranları (dar kolonlar küçülsün, isimler sığsın)
            Agirlik("Sipariş No", 60); Agirlik("Müşteri Adı", 120); Agirlik("Sorumlu Çalışan", 120);
            Agirlik("Nakliyeci", 95); Agirlik("Sipariş Tarihi", 85); Agirlik("Ürün Adı", 140);
            Agirlik("Kategori", 95); Agirlik("Satıcı Firma", 120); Agirlik("Birim Fiyat", 70);
            Agirlik("Adet", 45); Agirlik("İndirim Durumu", 95); Agirlik("Tutar", 70);

            if (dgvDashboard.Columns.Contains("Birim Fiyat")) dgvDashboard.Columns["Birim Fiyat"].DefaultCellStyle.Format = "N2";
            if (dgvDashboard.Columns.Contains("Tutar")) dgvDashboard.Columns["Tutar"].DefaultCellStyle.Format = "N2";
            if (dgvDashboard.Columns.Contains("Sipariş Tarihi")) dgvDashboard.Columns["Sipariş Tarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
        }

        private void Agirlik(string kolon, float agirlik)
        {
            if (dgvDashboard.Columns.Contains(kolon)) dgvDashboard.Columns[kolon].FillWeight = agirlik;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (!yuklendi) return;
            try { DashboardYukle(); }
            catch (Exception ex) { Ui.Hata(Db.FriendlyError(ex, "ara")); }
        }

        private void btnAraTemizle_Click(object sender, EventArgs e)
        {
            txtAra.Clear();   // TextChanged tetiklenir ve liste yenilenir
        }

        // -----------------------------------------------------------------
        //  YENİ SİPARİŞ : SEPET
        // -----------------------------------------------------------------
        private void SepetKur()
        {
            sepet = new DataTable();
            sepet.Columns.Add("ProductID", typeof(int));
            sepet.Columns.Add("Urun", typeof(string));
            sepet.Columns.Add("Fiyat", typeof(decimal));
            sepet.Columns.Add("Adet", typeof(int));
            sepet.Columns.Add("Indirim", typeof(decimal));
            sepet.Columns.Add("Tutar", typeof(decimal), "Fiyat * Adet * (1 - Indirim / 100)");

            dgvSepet.DataSource = sepet;
            dgvSepet.Columns["ProductID"].Visible = false;      // ID gizli
            dgvSepet.Columns["Urun"].HeaderText = "Ürün Adı";
            dgvSepet.Columns["Fiyat"].HeaderText = "Birim Fiyat";
            dgvSepet.Columns["Adet"].HeaderText = "Adet";
            dgvSepet.Columns["Indirim"].HeaderText = "İndirim (%)";
            dgvSepet.Columns["Tutar"].HeaderText = "Tutar";
            dgvSepet.Columns["Fiyat"].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns["Tutar"].DefaultCellStyle.Format = "N2";
            ToplamGuncelle();
        }

        private void YukleSiparisCombolari()
        {
            Ui.Doldur(cmbMusteri, SqlMusteriCombo);
            Ui.Doldur(cmbCalisan, SqlCalisanCombo);
            Ui.Doldur(cmbNakliyeci, SqlNakliyeciCombo);
            Ui.Doldur(cmbUrun, SqlUrunCombo);
        }

        private int StokGetir(int productId)
        {
            object o = Db.Scalar($"SELECT [{S.UrunStok}] FROM [{S.Urunler}] WHERE [{S.UrunNo}] = @id",
                                 new SqlParameter("@id", productId));
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
        }

        private bool SecilenUrunId(out int pid)
        {
            return int.TryParse(Convert.ToString(cmbUrun.SelectedValue), out pid);
        }

        private void StokLabelGuncelle()
        {
            int pid;
            if (!SecilenUrunId(out pid)) { lblStok.Text = "Stok: -"; return; }
            try { lblStok.Text = "Stok: " + StokGetir(pid); }
            catch { lblStok.Text = "Stok: ?"; }
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yuklendi) return;
            StokLabelGuncelle();
        }

        private void ToplamGuncelle()
        {
            object t = sepet.Compute("SUM(Tutar)", "");
            decimal toplam = (t == null || t == DBNull.Value) ? 0m : Convert.ToDecimal(t);
            lblToplam.Text = "Toplam Tutar: " + toplam.ToString("N2") + " ₺";
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                int pid;
                if (!SecilenUrunId(out pid)) { Ui.Uyar("Lütfen bir ürün seçiniz."); return; }
                int adet = (int)nudAdet.Value;
                if (adet <= 0) { Ui.Uyar("Adet en az 1 olmalıdır."); return; }

                DataTable urun = Db.Query(
                    $"SELECT [{S.UrunAdi}] AS Ad, [{S.UrunFiyat}] AS Fiyat, [{S.UrunStok}] AS Stok FROM [{S.Urunler}] WHERE [{S.UrunNo}] = @id",
                    new SqlParameter("@id", pid));
                if (urun.Rows.Count == 0) { Ui.Uyar("Ürün bulunamadı."); return; }

                string ad = Convert.ToString(urun.Rows[0]["Ad"]);
                decimal fiyat = urun.Rows[0]["Fiyat"] == DBNull.Value ? 0m : Convert.ToDecimal(urun.Rows[0]["Fiyat"]);
                int stok = urun.Rows[0]["Stok"] == DBNull.Value ? 0 : Convert.ToInt32(urun.Rows[0]["Stok"]);

                DataRow mevcut = sepet.Select("ProductID = " + pid).FirstOrDefault();
                int sepettekiAdet = mevcut == null ? 0 : (int)mevcut["Adet"];

                // STOK KONTROLÜ
                if (sepettekiAdet + adet > stok)
                {
                    Ui.Uyar("Yetersiz stok!\n\n'" + ad + "' için stokta " + stok + " adet var." +
                            (sepettekiAdet > 0 ? "\nSepetinizde zaten " + sepettekiAdet + " adet var." : "") +
                            "\nİstenen toplam: " + (sepettekiAdet + adet));
                    return;
                }

                if (mevcut != null)
                {
                    mevcut["Adet"] = sepettekiAdet + adet;
                    mevcut["Indirim"] = nudIndirim.Value;
                }
                else
                {
                    DataRow r = sepet.NewRow();
                    r["ProductID"] = pid;
                    r["Urun"] = ad;
                    r["Fiyat"] = fiyat;
                    r["Adet"] = adet;
                    r["Indirim"] = nudIndirim.Value;
                    sepet.Rows.Add(r);
                }
                ToplamGuncelle();
                nudAdet.Value = 1;
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "sepet"));
            }
        }

        private void btnMiktarGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                var drv = dgvSepet.CurrentRow == null ? null : dgvSepet.CurrentRow.DataBoundItem as DataRowView;
                if (drv == null) { Ui.Uyar("Önce sepetten bir ürün seçiniz."); return; }

                int pid = (int)drv.Row["ProductID"];
                int yeniAdet = (int)nudAdet.Value;
                int stok = StokGetir(pid);

                if (yeniAdet > stok)
                {
                    Ui.Uyar("Yetersiz stok!\n\n'" + drv.Row["Urun"] + "' için stokta " + stok + " adet var.");
                    return;
                }
                drv.Row["Adet"] = yeniAdet;
                drv.Row["Indirim"] = nudIndirim.Value;
                ToplamGuncelle();
            }
            catch (Exception ex)
            {
                Ui.Hata(Db.FriendlyError(ex, "sepet"));
            }
        }

        private void btnUrunCikar_Click(object sender, EventArgs e)
        {
            var drv = dgvSepet.CurrentRow == null ? null : dgvSepet.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) { Ui.Uyar("Önce sepetten çıkarılacak ürünü seçiniz."); return; }
            drv.Row.Delete();
            sepet.AcceptChanges();
            ToplamGuncelle();
        }

        private void btnSepetTemizle_Click(object sender, EventArgs e)
        {
            if (sepet.Rows.Count == 0) return;
            if (MessageBox.Show("Sepetteki tüm ürünler silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            sepet.Clear();
            ToplamGuncelle();
        }

        // -----------------------------------------------------------------
        //  SİPARİŞ VER  (TRANSACTION)
        // -----------------------------------------------------------------
        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            // --- Doğrulamalar ---
            if (cmbMusteri.SelectedValue == null) { Ui.Uyar("Lütfen müşteri seçiniz."); return; }
            if (cmbCalisan.SelectedValue == null) { Ui.Uyar("Lütfen sorumlu çalışanı seçiniz."); return; }
            if (cmbNakliyeci.SelectedValue == null) { Ui.Uyar("Lütfen nakliyeciyi seçiniz."); return; }
            if (sepet.Rows.Count == 0) { Ui.Uyar("Sepet boş! Önce siparişe ürün ekleyiniz."); return; }

            int orderId = 0;
            bool basarili = false;

            using (var cn = new SqlConnection(Db.ConnStr))
            {
                SqlTransaction tr = null;
                try
                {
                    cn.Open();
                    tr = cn.BeginTransaction();

                    // 1) Sipariş başlığı (SiparişNo IDENTITY değil: MAX+1, kilitli okuma ile)
                    using (var cmd = new SqlCommand(
                        $"DECLARE @n int = (SELECT ISNULL(MAX([{S.SiparisNo}]), 0) + 1 FROM [{S.Siparisler}] WITH (UPDLOCK, HOLDLOCK)); " +
                        $"INSERT INTO [{S.Siparisler}] ([{S.SiparisNo}], [{S.SiparisMusteri}], [{S.SiparisCalisan}], [{S.SiparisNakliyeci}], [{S.SiparisTarih}]) " +
                        "VALUES (@n, @c, @e, @s, @d); SELECT @n;", cn, tr))
                    {
                        cmd.Parameters.AddWithValue("@c", cmbMusteri.SelectedValue);
                        cmd.Parameters.AddWithValue("@e", cmbCalisan.SelectedValue);
                        cmd.Parameters.AddWithValue("@s", cmbNakliyeci.SelectedValue);
                        cmd.Parameters.AddWithValue("@d", dtpTarih.Value.Date);
                        object sonuc = cmd.ExecuteScalar();
                        orderId = Convert.ToInt32(sonuc);
                    }

                    // 2) Her ürün için: stoktan düş (yetersizse hata) + detay kaydı
                    foreach (DataRow r in sepet.Rows)
                    {
                        int pid = (int)r["ProductID"];
                        int adet = (int)r["Adet"];
                        decimal fiyat = (decimal)r["Fiyat"];
                        double indirim = (double)((decimal)r["Indirim"] / 100m);

                        using (var cmd = new SqlCommand(
                            $"UPDATE [{S.Urunler}] SET [{S.UrunStok}] = [{S.UrunStok}] - @q " +
                            $"WHERE [{S.UrunNo}] = @p AND [{S.UrunStok}] >= @q", cn, tr))
                        {
                            cmd.Parameters.AddWithValue("@q", adet);
                            cmd.Parameters.AddWithValue("@p", pid);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(
                                    "'" + r["Urun"] + "' için yeterli stok kalmadı. Sipariş iptal edildi, hiçbir kayıt yapılmadı.");
                        }

                        using (var cmd = new SqlCommand(
                            $"INSERT INTO [{S.Detaylar}] ([{S.SiparisNo}], [{S.UrunNo}], [{S.DetayFiyat}], [{S.DetayMiktar}], [{S.DetayIndirim}]) " +
                            "VALUES (@o, @p, @f, @q, @i)", cn, tr))
                        {
                            cmd.Parameters.AddWithValue("@o", orderId);
                            cmd.Parameters.AddWithValue("@p", pid);
                            cmd.Parameters.AddWithValue("@f", fiyat);
                            cmd.Parameters.AddWithValue("@q", (short)adet);
                            cmd.Parameters.AddWithValue("@i", (float)indirim);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tr.Commit();
                    basarili = true;
                }
                catch (Exception ex)
                {
                    try { if (tr != null) tr.Rollback(); } catch { }     // HATA ANINDA ROLLBACK
                    if (ex is InvalidOperationException) Ui.Uyar(ex.Message);
                    else Ui.Hata("Sipariş kaydedilemedi, işlem geri alındı.\n\n" + Db.FriendlyError(ex, "siparis"));
                }
            }

            if (basarili)
            {
                string toplam = lblToplam.Text;
                sepet.Clear();
                ToplamGuncelle();
                TumunuYenile();
                Ui.Bilgi("Siparişiniz kaydedildi.\n\nSipariş No: " + orderId + "\n" + toplam);
            }
        }
    }
}