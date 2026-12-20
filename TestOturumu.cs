using System;
using System.Collections.Generic;

namespace HavacilikMotorYakıtTakibi
{
    public static class TestOturumu
    {
        public static TestParametreleri Parametreler { get; private set; }
        public static List<CanliKayit> Kayitlar { get; } = new List<CanliKayit>();
        public static bool TestDurduruldu { get; private set; }
        public static bool OnayBekliyor { get; private set; }

        // Teknisyen kayıt girebilir mi?
        public static bool KayitGirilebilir =>
            Parametreler != null && !TestDurduruldu && !OnayBekliyor;

        // Her değişiklikte çağrılır, formlar buna abone olur
        public static event Action DurumDegisti;
        // "Teknisyen penceresini öne getir" haberi
        public static event Action TeknisyeneGecildi;

        public static void TeknisyeneGec()
        {
            TeknisyeneGecildi?.Invoke();
        }

        public static void ParametreKaydet(TestParametreleri p)
        {
            Parametreler = p;
            DurumDegisti?.Invoke();
        }

        public static void KayitEkle(CanliKayit k)
        {
            Kayitlar.Add(k);
            if (k.Durum == TestDurumu.Kritik)
                OnayBekliyor = true;
            DurumDegisti?.Invoke();
        }

        public static void SapmaOnayla()
        {
            OnayBekliyor = false;
            DurumDegisti?.Invoke();
        }

        public static void TestiDurdur()
        {
            TestDurduruldu = true;
            DurumDegisti?.Invoke();
        }
    }
}