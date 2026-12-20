using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HavacilikMotorYakıtTakibi
{


    public class TestParametreleri  // mühendis tarafından kaydedilen test parametreleri
    {
        public string Model { get; set; }
        public double HedefRpm { get; set; }

        public double YakitDebisi { get; set; }

        public double TestSuresiDk { get; set; }

        public double BeklenenHarcama { get; set; }

    }
}
