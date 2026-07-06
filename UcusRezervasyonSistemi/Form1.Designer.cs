
namespace UcusRezervasyonSistemi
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.mtxtSaatDonus = new System.Windows.Forms.MaskedTextBox();
            this.lblDonusSaat = new System.Windows.Forms.Label();
            this.dtpTarihDonus = new System.Windows.Forms.DateTimePicker();
            this.lblDonusTarih = new System.Windows.Forms.Label();
            this.rdoGidisDonus = new System.Windows.Forms.RadioButton();
            this.rdoTekYon = new System.Windows.Forms.RadioButton();
            this.mtxtSaat = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbNereye = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbNereden = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.mtxtTelefon = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.mtxtTC = new System.Windows.Forms.MaskedTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lstRezervasyonlar = new System.Windows.Forms.ListBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.Green;
            this.lblBaslik.Location = new System.Drawing.Point(191, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(412, 26);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Bilgisayar Mühendisliği Hava Yolları";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.mtxtSaatDonus);
            this.groupBox1.Controls.Add(this.lblDonusSaat);
            this.groupBox1.Controls.Add(this.dtpTarihDonus);
            this.groupBox1.Controls.Add(this.lblDonusTarih);
            this.groupBox1.Controls.Add(this.rdoGidisDonus);
            this.groupBox1.Controls.Add(this.rdoTekYon);
            this.groupBox1.Controls.Add(this.mtxtSaat);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtpTarih);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmbNereye);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbNereden);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(28, 67);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(325, 305);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Uçuş Bilgileri";
            // 
            // mtxtSaatDonus
            // 
            this.mtxtSaatDonus.Location = new System.Drawing.Point(96, 269);
            this.mtxtSaatDonus.Mask = "00:00";
            this.mtxtSaatDonus.Name = "mtxtSaatDonus";
            this.mtxtSaatDonus.Size = new System.Drawing.Size(206, 21);
            this.mtxtSaatDonus.TabIndex = 13;
            this.mtxtSaatDonus.ValidatingType = typeof(System.DateTime);
            // 
            // lblDonusSaat
            // 
            this.lblDonusSaat.AutoSize = true;
            this.lblDonusSaat.Location = new System.Drawing.Point(6, 272);
            this.lblDonusSaat.Name = "lblDonusSaat";
            this.lblDonusSaat.Size = new System.Drawing.Size(86, 15);
            this.lblDonusSaat.TabIndex = 12;
            this.lblDonusSaat.Text = "Dönüş Saati:";
            // 
            // dtpTarihDonus
            // 
            this.dtpTarihDonus.CustomFormat = "dd MMMM yyyy dddd";
            this.dtpTarihDonus.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTarihDonus.Location = new System.Drawing.Point(96, 235);
            this.dtpTarihDonus.Name = "dtpTarihDonus";
            this.dtpTarihDonus.Size = new System.Drawing.Size(206, 21);
            this.dtpTarihDonus.TabIndex = 11;
            // 
            // lblDonusTarih
            // 
            this.lblDonusTarih.AutoSize = true;
            this.lblDonusTarih.Location = new System.Drawing.Point(6, 240);
            this.lblDonusTarih.Name = "lblDonusTarih";
            this.lblDonusTarih.Size = new System.Drawing.Size(90, 15);
            this.lblDonusTarih.TabIndex = 10;
            this.lblDonusTarih.Text = "Dönüş Tarihi:";
            // 
            // rdoGidisDonus
            // 
            this.rdoGidisDonus.AutoSize = true;
            this.rdoGidisDonus.Location = new System.Drawing.Point(180, 30);
            this.rdoGidisDonus.Name = "rdoGidisDonus";
            this.rdoGidisDonus.Size = new System.Drawing.Size(107, 19);
            this.rdoGidisDonus.TabIndex = 9;
            this.rdoGidisDonus.Text = "Gidiş - Dönüş";
            this.rdoGidisDonus.UseVisualStyleBackColor = true;
            // 
            // rdoTekYon
            // 
            this.rdoTekYon.AutoSize = true;
            this.rdoTekYon.Checked = true;
            this.rdoTekYon.Location = new System.Drawing.Point(96, 30);
            this.rdoTekYon.Name = "rdoTekYon";
            this.rdoTekYon.Size = new System.Drawing.Size(78, 19);
            this.rdoTekYon.TabIndex = 8;
            this.rdoTekYon.TabStop = true;
            this.rdoTekYon.Text = "Tek Yön";
            this.rdoTekYon.UseVisualStyleBackColor = true;
            // 
            // mtxtSaat
            // 
            this.mtxtSaat.Location = new System.Drawing.Point(96, 198);
            this.mtxtSaat.Mask = "00:00";
            this.mtxtSaat.Name = "mtxtSaat";
            this.mtxtSaat.Size = new System.Drawing.Size(206, 21);
            this.mtxtSaat.TabIndex = 7;
            this.mtxtSaat.ValidatingType = typeof(System.DateTime);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Gidiş Saati:";
            // 
            // dtpTarih
            // 
            this.dtpTarih.CustomFormat = "dd MMMM yyyy dddd";
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTarih.Location = new System.Drawing.Point(96, 163);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(206, 21);
            this.dtpTarih.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Gidiş Tarihi:";
            // 
            // cmbNereye
            // 
            this.cmbNereye.FormattingEnabled = true;
            this.cmbNereye.Location = new System.Drawing.Point(96, 115);
            this.cmbNereye.Name = "cmbNereye";
            this.cmbNereye.Size = new System.Drawing.Size(206, 23);
            this.cmbNereye.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nereye:";
            // 
            // cmbNereden
            // 
            this.cmbNereden.FormattingEnabled = true;
            this.cmbNereden.Location = new System.Drawing.Point(96, 70);
            this.cmbNereden.Name = "cmbNereden";
            this.cmbNereden.Size = new System.Drawing.Size(206, 23);
            this.cmbNereden.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nereden:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnKaydet);
            this.groupBox2.Controls.Add(this.mtxtTelefon);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.mtxtTC);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtAdSoyad);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(379, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(360, 230);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Yolcu Bilgileri";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(240, 172);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(94, 34);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            // 
            // mtxtTelefon
            // 
            this.mtxtTelefon.Location = new System.Drawing.Point(128, 129);
            this.mtxtTelefon.Mask = "(999) 000-0000";
            this.mtxtTelefon.Name = "mtxtTelefon";
            this.mtxtTelefon.Size = new System.Drawing.Size(206, 21);
            this.mtxtTelefon.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(22, 132);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 15);
            this.label7.TabIndex = 4;
            this.label7.Text = "Telefon:";
            // 
            // mtxtTC
            // 
            this.mtxtTC.Location = new System.Drawing.Point(128, 83);
            this.mtxtTC.Mask = "00000000000";
            this.mtxtTC.Name = "mtxtTC";
            this.mtxtTC.Size = new System.Drawing.Size(206, 21);
            this.mtxtTC.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 86);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(28, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "TC:";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(128, 39);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(206, 21);
            this.txtAdSoyad.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Yolcu Ad Soyad";
            // 
            // lstRezervasyonlar
            // 
            this.lstRezervasyonlar.FormattingEnabled = true;
            this.lstRezervasyonlar.Location = new System.Drawing.Point(28, 395);
            this.lstRezervasyonlar.Name = "lstRezervasyonlar";
            this.lstRezervasyonlar.Size = new System.Drawing.Size(512, 147);
            this.lstRezervasyonlar.TabIndex = 3;
            // 
            // btnTemizle
            // 
            this.btnTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTemizle.Location = new System.Drawing.Point(565, 395);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(174, 69); // Boyut değişti (genişledi)
            this.btnTemizle.TabIndex = 4;
            this.btnTemizle.Text = "Girişi Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.DarkRed;
            this.btnSil.Location = new System.Drawing.Point(565, 473); // Yer değişti (Temizle'nin altına)
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(174, 69); // Boyut değişti (genişledi)
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Seçileni Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(767, 561);
            // this.Controls.Add(this.btnKayitlariYukle); // SİLİNDİ
            // this.Controls.Add(this.btnKayitlariKaydet); // SİLİNDİ
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lstRezervasyonlar);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblBaslik);
            this.Name = "Form1";
            this.Text = "Uçuş Rezervasyon Sistemi";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.MaskedTextBox mtxtSaat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbNereye;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbNereden;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.MaskedTextBox mtxtTelefon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox mtxtTC;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox lstRezervasyonlar;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.MaskedTextBox mtxtSaatDonus;
        private System.Windows.Forms.Label lblDonusSaat;
        private System.Windows.Forms.DateTimePicker dtpTarihDonus;
        private System.Windows.Forms.Label lblDonusTarih;
        private System.Windows.Forms.RadioButton rdoGidisDonus;
        private System.Windows.Forms.RadioButton rdoTekYon;
      
    }
}
