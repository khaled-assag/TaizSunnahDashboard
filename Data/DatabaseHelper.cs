//=====================================================================================
// اسم الملف: DatabaseHelper.cs
// الوصف: طبقة الاتصال بقاعدة البيانات (DAL) والمسؤولة عن تنفيذ الأوامر.
// التعديل: قراءة سلسلة الاتصال من App.config واستخدام الدوال العامة.
//=====================================================================================

using System.Configuration; // 🛑 المكتبة التي تسمح بقراءة الإعدادات من ملف App.config
using Microsoft.Data.SqlClient; // المكتبة الأساسية للاتصال بـ SQL Server
using System.Data; // مكتبة للتعامل مع البيانات على شكل DataTable
using System; // مكتبة عامة للتعامل مع الأخطاء (Exception)
using System.Security.Cryptography; // مكتبة لتشفير كلمة المرور (SHA256)
using System.Text; // مكتبة للتعامل مع الترميز (Encoding)
using System.Windows.Forms; // مكتبة لعرض رسائل الأخطاء (MessageBox)

namespace TaizSunnahDashboard.Data
{
    public class DatabaseHelper
    {
        // ------------------ استخراج سلسلة الاتصال من App.config ------------------

        private readonly string connectionString; // متغير لحفظ سلسلة الاتصال (القراءة فقط)

        // دالة البناء (Constructor) لقراءة سلسلة الاتصال عند إنشاء الكائن
        public DatabaseHelper()
        {
            try
            {
                // قراءة سلسلة الاتصال باسمها "TaizSunnahDBConnection" من ملف App.config
                // ConfigurationManager هو الكائن المسؤول عن قراءة هذا الملف
                connectionString = ConfigurationManager.ConnectionStrings["TaizSunnahDBConnection"].ConnectionString;
            }
            catch (Exception ex)
            {
                // إذا لم يتم العثور على السلسلة (مثلاً خطأ في كتابة الاسم)
                MessageBox.Show($"خطأ في تحميل سلسلة الاتصال من App.config: {ex.Message}", "خطأ في الإعدادات",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                // تعيين قيمة فارغة لمنع محاولات الاتصال الفاشلة
                connectionString = "";
            }
        }

        // ------------------ دالة تشفير كلمة المرور (Hashing) ------------------

        // دالة ثابتة (static) لا تحتاج لإنشاء كائن لاستدعائها (نستخدمها في أي مكان مباشرة)
        public static string HashPassword(string password)
        {
            // استخدام SHA256 لتشفير كلمة المرور (ممارسة أمنية ضرورية)
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // تحويل كلمة المرور من نص إلى مصفوفة بايت باستخدام ترميز UTF8
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                // تحويل البايتات المشفرة إلى نص عشري (Hexadecimal) للقراءة
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString(); // إرجاع السلسلة المشفرة
            }
        }

        // ------------------ دالة التحقق من تسجيل الدخول (AuthenticateUser) ------------------

        public bool AuthenticateUser(string username, string password)
        {
            // منع الاتصال إذا كانت سلسلة الاتصال فارغة (بسبب خطأ في App.config)
            if (string.IsNullOrEmpty(connectionString)) return false;

            // الاستعلام: جلب عدد الصفوف (COUNT) التي تحقق الشرط
            // 🛑 نستخدم المتغيرات (@User, @Pass) لمنع SQL Injection
            string query = "SELECT COUNT(1) FROM Users WHERE Username = @User AND PasswordHash = @Pass AND Role = 'Admin'";

            // إنشاء كائن الاتصال
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // إنشاء كائن الأمر (الذي يحمل الاستعلام ويسلمه للاتصال)
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // ربط المتغيرات (Parameters) بقيمها لمنع الاختراق
                    // 🛑 ملاحظة: إذا كنا نشفر في قاعدة البيانات، يجب أن نستخدم دالة HashPassword هنا
                    // لكن في هذا الكود، نفترض أن الكلمة المدخلة غير مشفرة ونقارنها بالتي في DB
                    command.Parameters.AddWithValue("@User", username);
                    command.Parameters.AddWithValue("@Pass", password);

                    try
                    {
                        connection.Open(); // فتح الاتصال بالخزنة

                        // ExecuteScalar: لتنفيذ الاستعلام وإرجاع القيمة الأولى فقط (وهي هنا العدد)
                        int count = (int)command.ExecuteScalar();

                        return count == 1; // إذا كان العدد 1، فالمصادقة ناجحة
                    }
                    catch (Exception ex)
                    {
                        // إظهار رسالة خطأ واضحة للمشرف في حال فشل الاتصال
                        MessageBox.Show($"خطأ في الاتصال بقاعدة البيانات: {ex.Message}", "خطأ كبير",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    finally
                    {
                        // 🛑 ضمان إغلاق الاتصال بعد الانتهاء، حتى لو حدث خطأ
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                    }
                }
            }
        }

        // ------------------ دالة عامة لتنفيذ أوامر (INSERT, UPDATE, DELETE) ------------------

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            // تحقق أولي من سلسلة الاتصال
            if (string.IsNullOrEmpty(connectionString)) return -1;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // إضافة المتغيرات التي تم تمريرها إلى الأمر
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        // ExecuteNonQuery: تنفذ الاستعلام وتُعيد عدد الصفوف المتأثرة (0، 1، أو أكثر)
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // إظهار خطأ إذا فشل الحذف أو الإضافة أو التعديل
                        MessageBox.Show($"خطأ في تنفيذ الأمر: {ex.Message}", "خطأ في قاعدة البيانات",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return -1; // إرجاع -1 للدلالة على فشل العملية
                    }
                }
            }
        }

        // ------------------ دالة عامة لجلب البيانات (SELECT) ------------------

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            // تحقق أولي من سلسلة الاتصال
            if (string.IsNullOrEmpty(connectionString)) return null;

            DataTable dataTable = new DataTable(); // الكائن الذي سيحتوي على جدول البيانات المسترجع

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // إضافة المتغيرات إذا كانت موجودة (مثل: جلب شيخ معين بـ ID)
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        // SqlDataAdapter: يقوم بدور "المحول" بين SQL Server و DataTable
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable); // ملء الـ DataTable بالنتائج المسترجعة
                        return dataTable;
                    }
                    catch (Exception ex)
                    {
                        // إظهار رسالة خطأ إذا فشل جلب البيانات
                        MessageBox.Show($"خطأ في جلب البيانات: {ex.Message}", "خطأ في قاعدة البيانات",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null; // إرجاع قيمة Null للدلالة على فشل العملية
                    }
                }
            }
        }
    }
}