
using System;
using System.Globalization;
using System.Windows.Forms;

using System.Collections.Generic; 

namespace UcusRezervasyonSistemi
{
    public partial class Form1 : Form
    {
       

        public Form1()
        {
            InitializeComponent();

            // === 1. TÜM OLAYLARI (EVENTS) MANUEL BAĞLAMA ===
            this.Load += new System.EventHandler(this.Form1_Load);
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.rdoTekYon.CheckedChanged += new System.EventHandler(this.RadioButon_CheckDegisti);
            this.rdoGidisDonus.CheckedChanged += new System.EventHandler(this.RadioButon_CheckDegisti);
            this.dtpTarih.ValueChanged += new System.EventHandler(this.dtpTarih_ValueChanged);

        }

        // === 2. FORM YÜKLENİNCE ===
        private void Form1_Load(object sender, EventArgs e)
        {
            // 81 il listesi
            string[] sehirler = {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara",
                "Antalya", "Ardahan", "Artvin", "Aydın", "Balıkesir", "Bartın", "Batman",
                "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa",
                "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce",
                "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep",
                "Giresun", "Gümüşhane", "Hakkâri", "Hatay", "Iğdır", "Isparta", "İstanbul",
                "İzmir", "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu",
                "Kayseri", "Kilis", "Kırıkkale", "Kırklareli", "Kırşehir", "Kocaeli",
                "Konya", "Kütahya", "Malatya", "Manisa", "Mardin", "Mersin", "Muğla",
                "Muş", "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize", "Sakarya",
                "Samsun", "Şanlıurfa", "Siirt", "Sinop", "Şırnak", "Sivas", "Tekirdağ",
                "Tokat", "Trabzon", "Tunceli", "Uşak", "Van", "Yalova", "Yozgat", "Zonguldak"
            };

            cmbNereden.Items.AddRange(sehirler);
            cmbNereye.Items.AddRange(sehirler);
            cmbNereden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereye.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpTarih.MinDate = DateTime.Today;
            dtpTarihDonus.MinDate = DateTime.Today;
            rdoTekYon.Checked = true;
            RadioButon_CheckDegisti(null, null);
        }

        // === RADIO BUTON OLAYI ===
        private void RadioButon_CheckDegisti(object sender, EventArgs e)
        {
            bool gidisDonusAktif = rdoGidisDonus.Checked;
            lblDonusTarih.Enabled = gidisDonusAktif;
            dtpTarihDonus.Enabled = gidisDonusAktif;
            lblDonusSaat.Enabled = gidisDonusAktif;
            mtxtSaatDonus.Enabled = gidisDonusAktif;
        }

        // === GİDİŞ TARİHİ DEĞİŞİNCE ===
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            dtpTarihDonus.MinDate = dtpTarih.Value;
        }

        // === 3. KAYDET BUTONU (Toplu Hata Kontrollü) ===
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            List<string> hataMesajlari = new List<string>();

            if (cmbNereden.SelectedIndex == -1)
                hataMesajlari.Add("- 'Nereden' alanı seçilmedi.");
            if (cmbNereye.SelectedIndex == -1)
                hataMesajlari.Add("- 'Nereye' alanı seçilmedi.");
            if (cmbNereden.SelectedIndex != -1 && cmbNereye.SelectedIndex != -1 && cmbNereden.Text == cmbNereye.Text)
                hataMesajlari.Add("- Başlangıç ve varış noktası aynı olamaz.");

            TimeSpan gidisSaatiGecici = new TimeSpan();
            if (!mtxtSaat.MaskCompleted)
                hataMesajlari.Add("- 'Gidiş Saati' eksik girildi.");
            else if (TimeSpan.TryParseExact(mtxtSaat.Text, "hh\\:mm", CultureInfo.InvariantCulture, out gidisSaatiGecici))
            {
                if (dtpTarih.Value.Date == DateTime.Today && gidisSaatiGecici < DateTime.Now.TimeOfDay)
                    hataMesajlari.Add("- Geçmiş bir gidiş saatine rezervasyon yapılamaz.");
            }
            else
                hataMesajlari.Add("- 'Gidiş Saati' geçersiz formatta (HH:mm).");

            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                hataMesajlari.Add("- 'Yolcu Ad Soyad' alanı boş bırakılamaz.");
            if (!mtxtTC.MaskCompleted)
                hataMesajlari.Add("- 'TC Kimlik No' 11 haneden az girildi.");
            if (!mtxtTelefon.MaskCompleted)
                hataMesajlari.Add("- 'Telefon Numarası' eksik girildi.");

            if (rdoGidisDonus.Checked)
            {
                if (!mtxtSaatDonus.MaskCompleted)
                    hataMesajlari.Add("- 'Dönüş Saati' eksik girildi.");
                else if (TimeSpan.TryParseExact(mtxtSaatDonus.Text, "hh\\:mm", CultureInfo.InvariantCulture, out TimeSpan donusSaat))
                {
                    if (dtpTarih.Value.Date == dtpTarihDonus.Value.Date && donusSaat <= gidisSaatiGecici)
                        hataMesajlari.Add("- Dönüş saati, gidiş saatinden sonra olmalıdır.");
                }
                else
                    hataMesajlari.Add("- 'Dönüş Saati' geçersiz formatta (HH:mm).");
            }

            if (hataMesajlari.Count > 0)
            {
                string birlesikHataMesaji = "Lütfen aşağıdaki hataları düzeltin:\n\n" + string.Join("\n", hataMesajlari);
                MessageBox.Show(birlesikHataMesaji, "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rezervasyonBilgisi =
                "Rota:" + cmbNereden.Text + "-" + cmbNereye.Text +
                " Gidiş:" + dtpTarih.Text + " Saat:" + mtxtSaat.Text;

            if (rdoGidisDonus.Checked)
                rezervasyonBilgisi += " | Dönüş:" + dtpTarihDonus.Text + " Saat:" + mtxtSaatDonus.Text;

            rezervasyonBilgisi += " | Yolcu:" + txtAdSoyad.Text + " TC:" + mtxtTC.Text;

            lstRezervasyonlar.Items.Add(rezervasyonBilgisi);

            MessageBox.Show("Yolcu Bilgileri Kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // === 4. TEMİZLE BUTONU ===
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbNereden.SelectedIndex = -1;
            cmbNereye.SelectedIndex = -1;
            dtpTarih.Value = DateTime.Now;
            mtxtSaat.Text = "";
            dtpTarihDonus.Value = DateTime.Now;
            dtpTarihDonus.MinDate = DateTime.Today;
            mtxtSaatDonus.Text = "";
            rdoTekYon.Checked = true;
            txtAdSoyad.Text = "";
            mtxtTC.Text = "";
            mtxtTelefon.Text = "";
            lstRezervasyonlar.SelectedIndex = -1;
            cmbNereden.Focus();
        }

        // === 5. SEÇİLENİ SİL BUTONU ===
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstRezervasyonlar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show("Seçili rezervasyonu silmek istediğinize emin misiniz?",
                                                 "Silme Onayı",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                lstRezervasyonlar.Items.RemoveAt(lstRezervasyonlar.SelectedIndex);
                MessageBox.Show("Kayıt başarıyla silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
