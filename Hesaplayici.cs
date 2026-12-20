using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HavacilikMotorYakıtTakibi
{
    public static class Hesaplayici
    {

        public static double SapmaYuzde(double olculen, double hedef)
        {
            if (hedef == 0) return 0;
            return (olculen - hedef) / hedef * 100.0;

        }

        public static TestDurumu DurumBul(double sapmaYuzde)
        {
            double mutlak = Math.Abs(sapmaYuzde);
            if (mutlak > 10) return TestDurumu.Kritik;
            if (mutlak > 5) return TestDurumu.Ikaz;
            return TestDurumu.Normal;


        }


        public static double BeklenenToplamYakit(TestParametreleri p)
        {
                        return p.YakitDebisi * (p.TestSuresiDk / 60.0);

        }

        public static double GerceklesenToplamYakit(List<CanliKayit>kayitlar, TestParametreleri p)
        {
            if (kayitlar.Count == 0) return 0;
            double ortalamaDebi = kayitlar.Average(k => k.OlculenYakitDebisi); //average ile listedeki değerlerin ortalaması hesaplanır

            return ortalamaDebi * (p.TestSuresiDk / 60.0);
        }

        public static double YakitSapmasiLitre(double beklenen,double gerceklesen) 
        {
            return gerceklesen - beklenen;
        }

        public static double VerimlilikYuzde(List<CanliKayit> kayitlar, TestParametreleri p)
        {
            if (kayitlar.Count == 0) return 0;
            double ortalamaEnerji = kayitlar.Average(k => k.OlculenEnerji);
            if(ortalamaEnerji == 0) return 0; //0a bölünmez çünkü


            return p.BeklenenHarcama/ortalamaEnerji * 100.0;
        }

        public static string OneriUret(List<CanliKayit> kayitlar, TestParametreleri p)
        {
            if (kayitlar.Count == 0)
                return "Henüz kayıt yok.";

            double beklenen = BeklenenToplamYakit(p);
            double gerceklesen = GerceklesenToplamYakit(kayitlar, p);
            double sapmaYuzde = SapmaYuzde(gerceklesen, beklenen);

            int ikaz = kayitlar.Count(k => k.Durum == TestDurumu.Ikaz);
            int kritik = kayitlar.Count(k => k.Durum == TestDurumu.Kritik);

            string metin = "Toplam kayıt: " + kayitlar.Count + "\n" +
                           "İkaz: " + ikaz + "  Kritik: " + kritik + "\n\n";

            if (sapmaYuzde > 5)
                metin += "Yakıt tüketimi hedefin üzerinde. Enjektör ve yakıt hattı kontrol edilmeli.\n";
            else if (sapmaYuzde < -5)
                metin += "Yakıt tüketimi hedefin altında. Ölçüm sensörü kalibrasyonu doğrulanmalı.\n";
            else
                metin += "Yakıt tüketimi hedef aralığında.\n";

            if (kritik > 0)
                metin += "Kritik sapma görüldü: test koşulları ve mühendis kararları gözden geçirilmeli.\n";

            return metin;
        }



    }
}
