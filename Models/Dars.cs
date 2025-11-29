//=====================================================================================
// اسم الملف: Dars.cs
// الوصف: نموذج لتمثيل كائن "الدرس" في الكود.
//=====================================================================================

using System;
using System.Collections.Generic;

namespace TaizSunnahDashboard.Models
{
    // تعريف الفئة (النموذج) Dars
    public class Dars
    {
        // تمثل المفتاح الأساسي (Primary Key) في جدول الدروس
        public int DarsID { get; set; }

        // عنوان الدرس
        public string Title { get; set; }

        // وصف مختصر للدرس
        public string Description { get; set; }

        // رابط الملف الصوتي للدرس
        public string AudioURL { get; set; }

        // ----------------------------------------------------
        // المفتاح الأجنبي (Foreign Key): يربط هذا الدرس بالشيخ الذي قدمه
        public int SheikhID { get; set; }

        // خاصية تمثل كائن الشيخ الفعلي (تُستخدم لتسهيل جلب اسم الشيخ)
        public Sheikh Sheikh { get; set; }
        // ----------------------------------------------------
    }
}