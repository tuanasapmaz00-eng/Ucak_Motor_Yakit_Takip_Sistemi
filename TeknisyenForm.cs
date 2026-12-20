using System;
using System.Drawing;
using System.Windows.Forms;

namespace HavacilikMotorYakıtTakibi
{
    public class TeknisyenForm : Form
    {
        private TextBox txtRpm, txtYakit, txtEnerji, txtEgt, txtNot;
        private ProgressBar cubukRpm;
        private Label lblRpmDeger, lblBilgi;
        private Button btnKaydet;
        private ListBox lstKayitlar;

        public TeknisyenForm()
        {
            ArayuzuKur();

            TestOturumu.DurumDegisti += EkraniGuncelle;
            TestOturumu.TeknisyeneGecildi += OneGetir;

            FormClosed += (s, e) =>
            {
                TestOturumu.DurumDegisti -= EkraniGuncelle;
                TestOturumu.TeknisyeneGecildi -= OneGetir;
            };

            EkraniGuncelle();
        }

        // Mühendis parametreleri kaydedince bu pencere öne gelir
        private void OneGetir()
        {
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Maximized;

            Show();
            Activate();
            BringToFront();
            txtRpm.Focus();
        }

        private void ArayuzuKur()
        {
            Text = "Teknisyen";
            BackColor = Color.Navy;
            ClientSize = new Size(940, 640);
            StartPosition = FormStartPosition.CenterScreen;

            // ---- Sol: giriş ----
            var sol = Yardimci.Grup(this, "Canlı Gözlem Test Girişi", 15, 15, 440, 610);

            Yardimci.Etiket(sol, "Anlık Motor Devri (RPM)", 15, 35);
            txtRpm = Yardimci.Kutu(sol, 15, 60, 200);

            cubukRpm = new ProgressBar();
            cubukRpm.Location = new Point(15, 95);
            cubukRpm.Size = new Size(300, 28);
            cubukRpm.Minimum = 0;
            cubukRpm.Maximum = 4000;   // uçak ~2000 RPM, helikopter daha yüksek olabilir
            sol.Controls.Add(cubukRpm);

            lblRpmDeger = Yardimci.Etiket(sol, "0 RPM", 325, 98);

            Yardimci.Etiket(sol, "Anlık Ölçülen Yakıt (L/h)", 15, 145);
            txtYakit = Yardimci.Kutu(sol, 15, 170, 250);

            Yardimci.Etiket(sol, "Ölçülen Harcanan Enerji (kWh)", 15, 215);
            txtEnerji = Yardimci.Kutu(sol, 15, 240, 250);

            Yardimci.Etiket(sol, "Egzoz Gazı Sıcaklığı (EGT, °C)", 15, 285);
            txtEgt = Yardimci.Kutu(sol, 15, 310, 250);

            Yardimci.Etiket(sol, "Teknisyen Notu", 15, 355);
            txtNot = new TextBox();
            txtNot.Location = new Point(15, 380);
            txtNot.Size = new Size(400, 90);
            txtNot.Multiline = true;
            sol.Controls.Add(txtNot);

            lblBilgi = Yardimci.Etiket(sol, "", 15, 485, 10f, true);

            btnKaydet = Yardimci.Dugme(sol, "KAYDET", 15, 535, 250, 55, Color.DarkBlue);
            btnKaydet.Click += btnKaydet_Click;

            // ---- Sağ: kaydedilen kayıtlar ----
            var sag = Yardimci.Grup(this, "Kaydedilen Canlı Gözlem Kayıtları", 470, 15, 455, 610);

            lstKayitlar = new ListBox();
            lstKayitlar.Location = new Point(15, 30);
            lstKayitlar.Size = new Size(425, 560);
            lstKayitlar.Font = new Font("Consolas", 9f);
            sag.Controls.Add(lstKayitlar);

            WindowState = FormWindowState.Maximized;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            var p = TestOturumu.Parametreler;
            if (p == null)
            {
                MessageBox.Show("Henüz mühendis bilgi girişi yapmadı");
                return;
            }

            if (!Yardimci.SayiOku(txtRpm, "Anlık RPM", out double rpm) ||
                !Yardimci.SayiOku(txtYakit, "Anlık yakıt", out double yakit) ||
                !Yardimci.SayiOku(txtEnerji, "Harcanan enerji", out double enerji) ||
                !Yardimci.SayiOku(txtEgt, "EGT", out double egt))
                return;

            double sapma = Hesaplayici.SapmaYuzde(yakit, p.YakitDebisi);
            TestDurumu durum = Hesaplayici.DurumBul(sapma);

            RpmCubuguGuncelle(rpm);

            TestOturumu.KayitEkle(new CanliKayit
            {
                Zaman = DateTime.Now,
                OlculenRpm = rpm,
                OlculenYakitDebisi = yakit,
                OlculenEnerji = enerji,
                OlculenEgt = egt,
                SapmaYuzde = sapma,
                Durum = durum,
                Not = txtNot.Text
            });

            if (durum == TestDurumu.Kritik)
                MessageBox.Show("KRİTİK SAPMA! Mühendis onayı bekleniyor.");
        }

        private void RpmCubuguGuncelle(double rpm)
        {
            int deger = (int)rpm;
            if (deger < cubukRpm.Minimum) deger = cubukRpm.Minimum;
            if (deger > cubukRpm.Maximum) deger = cubukRpm.Maximum;

            cubukRpm.Value = deger;
            lblRpmDeger.Text = rpm.ToString("F0") + " RPM";
        }

        private void EkraniGuncelle()
        {
            btnKaydet.Enabled = TestOturumu.KayitGirilebilir;

            if (TestOturumu.Parametreler == null)
                lblBilgi.Text = "Mühendis parametreleri bekleniyor";
            else if (TestOturumu.TestDurduruldu)
                lblBilgi.Text = "Test durduruldu";
            else if (TestOturumu.OnayBekliyor)
                lblBilgi.Text = "Kritik sapma: mühendis onayı bekleniyor";
            else
                lblBilgi.Text = "Test devam ediyor (" + TestOturumu.Parametreler.Model + ")";

            lstKayitlar.Items.Clear();
            foreach (var k in TestOturumu.Kayitlar)
            {
                lstKayitlar.Items.Add(
                    k.Zaman.ToString("HH:mm:ss") +
                    " | RPM " + k.OlculenRpm.ToString("F0") +
                    " | " + k.OlculenYakitDebisi.ToString("F1") + " L/h" +
                    " | %" + k.SapmaYuzde.ToString("F1") +
                    " | " + k.Durum);
            }
        }
    }
}