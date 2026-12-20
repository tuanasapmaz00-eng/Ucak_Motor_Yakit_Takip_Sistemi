using System.Drawing;
using System.Windows.Forms;

namespace HavacilikMotorYakıtTakibi
{
    public static class Yardimci
    {
        public static bool SayiOku(TextBox kutu, string alanAdi, out double deger)
        {
            if (double.TryParse(kutu.Text, out deger))
                return true;

            MessageBox.Show(alanAdi + " alanına geçerli bir sayı giriniz");
            kutu.Focus();
            return false;
        }

        public static Label Etiket(Control ebeveyn, string metin, int x, int y, float punto = 10f, bool kalin = false)
        {
            var l = new Label
            {
                Text = metin,
                AutoSize = true,
                Location = new Point(x, y),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", punto, kalin ? FontStyle.Bold : FontStyle.Regular)
            };
            ebeveyn.Controls.Add(l);
            return l;
        }

        public static TextBox Kutu(Control ebeveyn, int x, int y, int genislik = 200, bool salt = false)
        {
            var t = new TextBox { Location = new Point(x, y), Width = genislik, ReadOnly = salt };
            ebeveyn.Controls.Add(t);
            return t;
        }

        public static Button Dugme(Control ebeveyn, string metin, int x, int y, int w, int h, Color renk)
        {
            var b = new Button
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            ebeveyn.Controls.Add(b);
            return b;
        }

        public static GroupBox Grup(Control ebeveyn, string baslik, int x, int y, int w, int h)
        {
            var g = new GroupBox
            {
                Text = baslik,
                Location = new Point(x, y),
                Size = new Size(w, h),
                ForeColor = Color.White,
                BackColor = Color.MidnightBlue
            };
            ebeveyn.Controls.Add(g);
            return g;
        }
    }
}