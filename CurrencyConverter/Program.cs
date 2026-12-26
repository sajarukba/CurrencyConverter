using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // عشان الارقام العشرية تنقرا بالنقطة على اي جهاز
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            List<string> errors = AppSession.Archive.LoadFolder(dataFolder);
            if (errors.Count > 0)
            {
                UiHelper.ShowError("تعذر تحميل بعض ملفات الأسعار:\n" + string.Join("\n", errors));
            }

            // لو عمل تسجيل خروج بنرجع لشاشة الدخول، غير هيك بنسكر البرنامج
            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                bool loggedOut;
                using (MainForm mainForm = new MainForm())
                {
                    mainForm.ShowDialog();
                    loggedOut = mainForm.LoggedOut;
                }

                if (!loggedOut)
                {
                    return;
                }
            }
        }
    }
}
