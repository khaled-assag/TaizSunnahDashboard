//=====================================================================================
// اسم الملف: Program.cs
// الوصف: نقطة البداية لتشغيل البرنامج.
// التعديل: تمت إضافة (using TaizSunnahDashboard.Forms) لأننا وضعنا النماذج داخل مجلد Forms.
//=====================================================================================

using System;
using System.Windows.Forms;

using TaizSunnahDashboard.Forms; 

namespace TaizSunnahDashboard
{
    static class Program
    {
        /// <summary>
        /// الدالة الرئيسية التي يبدأ منها التطبيق.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // الآن سيتعرف على LoginForm بدون مشاكل لأنه تم استدعاء المسار الصحيح بالأعلى
            Application.Run(new LoginForm());
        }
    }
}