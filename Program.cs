using System;
using System.Windows.Forms;

namespace HavacilikMotorYakıtTakibi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Teknisyen penceresi mühendisle birlikte açılır
            new TeknisyenForm().Show();

            // new YoneticiForm().Show();   // Yönetici formunu ekleyince başına // koyduğumuz bu satırı açacağız

            // Mühendis ana penceredir: kapanınca program biter
            Application.Run(new MuhendisForm());
        }
    }
}