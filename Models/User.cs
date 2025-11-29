//=====================================================================================
// اسم الملف: User.cs
// الوصف: نموذج لتمثيل كائن "المستخدم/المشرف" في الكود.
//=====================================================================================

using System;

namespace TaizSunnahDashboard.Models
{
    // تعريف الفئة (النموذج) User
    public class User
    {
        // المفتاح الأساسي
        public int UserID { get; set; }

        // اسم المستخدم (يستخدم في تسجيل الدخول)
        public string Username { get; set; }

        // كلمة المرور (يجب أن تكون مشفرة في قاعدة البيانات)
        public string PasswordHash { get; set; }

        // دور المستخدم: 'Admin' أو 'User' (مهم لتحديد الصلاحيات)
        public string Role { get; set; }

        // تاريخ آخر تسجيل دخول
        public DateTime LastLogin { get; set; }
    }
}