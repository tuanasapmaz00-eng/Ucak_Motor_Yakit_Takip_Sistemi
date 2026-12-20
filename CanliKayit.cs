using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HavacilikMotorYakıtTakibi
{
    public class CanliKayit //teknisyenin girdiği canlı kayıtlar
    {
        public DateTime Zaman { get; set; }

        public double OlculenRpm { get; set; }

        public double OlculenYakitDebisi { get; set; }

        public double OlculenEnerji { get; set; }

        public double OlculenEgt { get; set; }

        public double SapmaYuzde { get; set; }

        public TestDurumu Durum { get; set; }

        public string Not { get; set; }



    }
}
