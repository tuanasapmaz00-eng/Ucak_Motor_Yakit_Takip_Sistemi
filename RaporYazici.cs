using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HavacilikMotorYakıtTakibi
{
    public static class RaporYazici
    {
        public static void CsvYaz(string yol, List<CanliKayit> kayitlar, TestParametreleri p)
        {
            var tr = new CultureInfo("tr-TR");

            double beklenen = Hesaplayici.BeklenenToplamYakit(p);
            double gerceklesen = Hesaplayici.GerceklesenToplamYakit(kayitlar, p);
            double sapma = Hesaplayici.YakitSapmasiLitre(beklenen, gerceklesen);
            double verimlilik = Hesaplayici.VerimlilikYuzde(kayitlar, p);

            var sb = new StringBuilder();

            sb.AppendLine("GÜN SONU RAPORU");
            sb.AppendLine("Rapor Tarihi;" + DateTime.Now.ToString("dd.MM.yyyy HH:mm", tr));
            sb.AppendLine("Motor Modeli;" + p.Model);
            sb.AppendLine("Hedef RPM;" + p.HedefRpm.ToString("F0", tr));
            sb.AppendLine("Hedef Yakıt Debisi (L/h);" + p.YakitDebisi.ToString("F2", tr));
            sb.AppendLine("Test Süresi (dk);" + p.TestSuresiDk.ToString("F0", tr));
            sb.AppendLine("Beklenen Harcama (kWh);" + p.BeklenenHarcama.ToString("F2", tr));
            sb.AppendLine();
            sb.AppendLine("Beklenen Toplam Yakıt (L);" + beklenen.ToString("F2", tr));
            sb.AppendLine("Gerçekleşen Toplam Yakıt (L);" + gerceklesen.ToString("F2", tr));
            sb.AppendLine("Yakıt Sapması (L);" + sapma.ToString("F2", tr));
            sb.AppendLine("Enerji Verimliliği (%);" + verimlilik.ToString("F1", tr));
            sb.AppendLine();
            sb.AppendLine(Hesaplayici.OneriUret(kayitlar, p).Replace("\n", " "));
            sb.AppendLine();

            sb.AppendLine("Zaman;RPM;Yakıt (L/h);Enerji (kWh);EGT (C);Sapma (%);Durum;Not");
            foreach (var k in kayitlar)
            {
                sb.AppendLine(string.Join(";",
                    k.Zaman.ToString("dd.MM.yyyy HH:mm:ss", tr),
                    k.OlculenRpm.ToString("F0", tr),
                    k.OlculenYakitDebisi.ToString("F2", tr),
                    k.OlculenEnerji.ToString("F2", tr),
                    k.OlculenEgt.ToString("F1", tr),
                    k.SapmaYuzde.ToString("F1", tr),
                    k.Durum,
                    (k.Not ?? "").Replace(";", ",").Replace("\n", " ").Replace("\r", " ")));
            }

            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true));
        }
    }
}