using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HavacilikMotorYakıtTakibi
{
    public class MuhendisForm : Form
    {
        private ComboBox cmbModel;
        private TextBox txtHedefRpm, txtDebi, txtSure, txtHarcama;
        private TextBox txtHedefYakit, txtOlculenYakit, txtHedefEnerji, txtOlculenEnerji, txtSapma;
        private Label lblDurum;
        private Button btnParametreKaydet, btnOnayla, btnDurdur;

        public MuhendisForm()
        {
            ArayuzuKur();

            TestOturumu.DurumDegisti += EkraniGuncelle;
            FormClosed += (s, e) => TestOturumu.DurumDegisti -= EkraniGuncelle;
            EkraniGuncelle();
        }

        private void ArayuzuKur()
        {
            Text = "Mühendis";
            BackColor = Color.Navy;
            ClientSize = new Size(940, 560);
            StartPosition = FormStartPosition.CenterScreen;

            // ---- Sol: beklenen değerler ----
            var sol = Yardimci.Grup(this, "Beklenen Test Değerleri", 15, 15, 420, 530);

            Yardimci.Etiket(sol, "Motor Modeli / Test Kodu", 15, 35);
            cmbModel = new ComboBox
            {
                Location = new Point(15, 60),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbModel.Items.AddRange(new object[]
            {
                "Seçiniz", "TEI-TF6000", "TEI-TF10000", "TEI-PD170 / PD222", "TEI-TF35000"
            });
            cmbModel.SelectedIndex = 0;
            sol.Controls.Add(cmbModel);

            Yardimci.Etiket(sol, "Hedef Test Devri (RPM)", 15, 105);
            txtHedefRpm = Yardimci.Kutu(sol, 15, 130);

            Yardimci.Etiket(sol, "Beklenen Yakıt Debisi (L/h)", 15, 175);
            txtDebi = Yardimci.Kutu(sol, 15, 200);

            Yardimci.Etiket(sol, "Beklenen Test Süresi (dk)", 15, 245);
            txtSure = Yardimci.Kutu(sol, 15, 270);

            Yardimci.Etiket(sol, "Beklenen Harcanan Enerji (kWh)", 15, 315);
            txtHarcama = Yardimci.Kutu(sol, 15, 340);

            Yardimci.Etiket(sol, "İzin verilen tolerans sapması:", 15, 395);
            Yardimci.Etiket(sol, "±%5 İkaz", 15, 420, 10f, true).ForeColor = Color.Orange;
            Yardimci.Etiket(sol, "±%10 Kritik", 150, 420, 10f, true).ForeColor = Color.Red;

            btnParametreKaydet = Yardimci.Dugme(sol, "Parametreleri Kaydet", 15, 465, 250, 45, Color.DarkBlue);
            btnParametreKaydet.Click += btnParametreKaydet_Click;

            // ---- Sağ: karar istasyonu ----
            var sag = Yardimci.Grup(this, "Mühendis Karar İstasyonu", 450, 15, 475, 530);

            Yardimci.Etiket(sag, "Hedef Yakıt (L/h)", 15, 35);
            txtHedefYakit = Yardimci.Kutu(sag, 15, 60, 190, true);
            Yardimci.Etiket(sag, "Ölçülen Yakıt (L/h)", 240, 35);
            txtOlculenYakit = Yardimci.Kutu(sag, 240, 60, 190, true);

            Yardimci.Etiket(sag, "Hedef Enerji (kWh)", 15, 105);
            txtHedefEnerji = Yardimci.Kutu(sag, 15, 130, 190, true);
            Yardimci.Etiket(sag, "Ölçülen Enerji (kWh)", 240, 105);
            txtOlculenEnerji = Yardimci.Kutu(sag, 240, 130, 190, true);

            Yardimci.Etiket(sag, "Yakıt Sapması (%)", 15, 175);
            txtSapma = Yardimci.Kutu(sag, 15, 200, 190, true);

            lblDurum = new Label
            {
                Location = new Point(15, 250),
                Size = new Size(445, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White
            };
            sag.Controls.Add(lblDurum);

            btnOnayla = Yardimci.Dugme(sag, "Sapmayı Onayla ve Devam Et", 15, 340, 250, 90, Color.DarkRed);
            btnOnayla.Click += btnOnayla_Click;

            btnDurdur = Yardimci.Dugme(sag, "Testi Durdur", 290, 340, 170, 90, Color.Black);
            btnDurdur.Click += btnDurdur_Click;

            WindowState = FormWindowState.Maximized;
        }

        // ---------- Parametreleri kaydet ----------
        private void btnParametreKaydet_Click(object sender, EventArgs e)
        {
            if (cmbModel.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir model seçiniz");
                return;
            }

            if (!Yardimci.SayiOku(txtHedefRpm, "Hedef RPM", out double rpm) ||
                !Yardimci.SayiOku(txtDebi, "Yakıt Debisi", out double debi) ||
                !Yardimci.SayiOku(txtSure, "Beklenen Test Süresi", out double sure) ||
                !Yardimci.SayiOku(txtHarcama, "Beklenen Harcama", out double harcama))
                return;

            TestOturumu.ParametreKaydet(new TestParametreleri
            {
                Model = cmbModel.SelectedItem.ToString(),
                HedefRpm = rpm,
                YakitDebisi = debi,
                TestSuresiDk = sure,
                BeklenenHarcama = harcama
            });

            MessageBox.Show("Parametreler kaydedildi");
            TestOturumu.TeknisyeneGec();

        }

        // ---------- Karar butonları ----------
        private void btnOnayla_Click(object sender, EventArgs e)
        {
            TestOturumu.SapmaOnayla();
            MessageBox.Show("Sapma onaylandı, test devam ediyor.");
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Test durdurulsun mu?", "Onay",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            TestOturumu.TestiDurdur();
        }

        // ---------- Ortak veri değişince çalışır ----------
        private void EkraniGuncelle()
        {
            btnParametreKaydet.Enabled = !TestOturumu.TestDurduruldu;
            btnDurdur.Enabled = !TestOturumu.TestDurduruldu;
            btnOnayla.Enabled = TestOturumu.OnayBekliyor && !TestOturumu.TestDurduruldu;

            var p = TestOturumu.Parametreler;
            if (p == null || TestOturumu.Kayitlar.Count == 0)
            {
                lblDurum.Text = p == null ? "Parametre bekleniyor" : "Teknisyen kaydı bekleniyor";
                lblDurum.BackColor = Color.Gray;
                return;
            }

            var son = TestOturumu.Kayitlar.Last();

            txtHedefYakit.Text = p.YakitDebisi.ToString("F2");
            txtOlculenYakit.Text = son.OlculenYakitDebisi.ToString("F2");
            txtHedefEnerji.Text = p.BeklenenHarcama.ToString("F2");
            txtOlculenEnerji.Text = son.OlculenEnerji.ToString("F2");
            txtSapma.Text = son.SapmaYuzde.ToString("F1");

            if (TestOturumu.TestDurduruldu)
            {
                lblDurum.Text = "TEST DURDURULDU";
                lblDurum.BackColor = Color.Black;
            }
            else if (son.Durum == TestDurumu.Kritik)
            {
                lblDurum.Text = TestOturumu.OnayBekliyor ? "KRİTİK: ONAY BEKLENİYOR" : "KRİTİK (onaylandı)";
                lblDurum.BackColor = Color.Red;
            }
            else if (son.Durum == TestDurumu.Ikaz)
            {
                lblDurum.Text = "İKAZ";
                lblDurum.BackColor = Color.Orange;
            }
            else
            {
                lblDurum.Text = "NORMAL";
                lblDurum.BackColor = Color.Green;
            }
        }
    }
}