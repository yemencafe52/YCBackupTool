using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace YCBackupTool
{
    static class CProgram
    {
        private static Mutex myMutex = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            LogManager.AddNewEvent(new Event("تشغيل أداة النسخ الاحتياطي لنظام يمن كافي", DateTime.Now));

            bool has_created = false;

            myMutex = new Mutex(true, "YemenCafe", out has_created);

            if (!has_created)
            {
                LogManager.AddNewEvent(new Event(" النظام يعمل حالياً ...", DateTime.Now));
                MessageBox.Show("النظام يعمل حالياً");
                return;
            }


            Calendar defaultCalendar = CultureInfo.CurrentCulture.Calendar;

            if (!(defaultCalendar is GregorianCalendar))
            {
                MessageBox.Show("يجب ضبط تقويم نظام ويندوز كـ تقويم ميلادي (أنجليزي).", "يمن كافي", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                myMutex.Close();
                return;
            }

            if (!CUtilities.CheckServer())
            {
                MessageBox.Show("تعذر الاتصال بخادم LocalDb Sql Server\r\n(LocalDB)\\v11.0", "يمن كافي", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                myMutex.Close();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMain());

            LogManager.AddNewEvent(new Event("إيقاف تشغيل أداة النسخ الاحتياطي لنظام يمن كافي", DateTime.Now));
        }
    }
}
