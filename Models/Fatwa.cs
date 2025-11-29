//=====================================================================================
// اسم الملف: Fatwa.cs
// الوصف: نموذج لتمثيل جدول الفتاوى (Fatawa).
//=====================================================================================

using System;

namespace TaizSunnahDashboard.Models
{
    public class Fatwa
    {
        public int FatwaID { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public DateTime? FatwaDate { get; set; } // علامة الاستفهام تسمح بقيمة فارغة (null)
        public string Keywords { get; set; }
    }
}