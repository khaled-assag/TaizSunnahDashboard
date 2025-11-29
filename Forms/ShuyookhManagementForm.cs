//=====================================================================================
// اسم الملف: ShuyookhManagementForm.cs
// الوصف: شاشة إدارة بيانات المشايخ (CRUD).
// الهدف: تلبية متطلبات الدكتور (DataGridView, Event Handling, Key Feature).
//=====================================================================================

using System;
using System.Windows.Forms;
using System.Drawing;
using TaizSunnahDashboard.Data; // لاستخدام طبقة الاتصال بقاعدة البيانات
using System.Data; // لاستخدام DataTable
using Microsoft.Data.SqlClient; // لاستخدام SqlParameter

namespace TaizSunnahDashboard
{
    // تعريف الكلاس الخاص بنموذج إدارة المشايخ
    public class ShuyookhManagementForm : Form
    {
        // ------------------ تعاريف عناصر الواجهة ------------------

        // DataGridView: لعرض البيانات من جدول Shuyookh (مطلب الدكتور)
        private DataGridView dgvShuyookh;
        // GroupBox: لتجميع حقول الإدخال لتصميم أفضل
        private GroupBox gbInput;
        // TextBoxes: لإدخال اسم الشيخ ورابط الصورة
        private TextBox txtName, txtPhotoUrl;
        // Buttons: لتنفيذ عمليات الإدارة
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        // متغير سري لحفظ معرف الشيخ المحدد حالياً (عند التعديل أو الحذف)
        private int selectedSheikhId = 0;

        // ------------------ دالة البناء ------------------

        public ShuyookhManagementForm()
        {
            InitializeComponent();
            LoadShuyookhData(); // عند تشغيل الشاشة، يتم تحميل البيانات مباشرة
        }

        // ------------------ دالة إنشاء المكونات برمجياً ------------------

        private void InitializeComponent()
        {
            // 1. إعداد خصائص النموذج الرئيسي
            this.Text = "إدارة المشايخ والمحتوى";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            // يجب أن يكون النموذج الفرعي أكبر من لوحة المحتوى (contentPanel)
            this.ClientSize = new Size(950, 650);

            // 2. إعداد الـ DataGridView (عرض البيانات)
            dgvShuyookh = new DataGridView();
            // تحديد الموقع والحجم
            dgvShuyookh.Location = new Point(10, 20);
            dgvShuyookh.Size = new Size(930, 350);
            // خصائص جمالية ومرونة
            dgvShuyookh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // ملء الأعمدة لكامل العرض
            dgvShuyookh.AllowUserToAddRows = false; // منع المستخدم من إضافة صفوف مباشرة
            dgvShuyookh.ReadOnly = true; // جعل الجدول للقراءة فقط
            dgvShuyookh.BackgroundColor = ColorTranslator.FromHtml("#EFE0F7"); // لون بنفسجي فاتح
            // ربط الحدث: عند اختيار صف في الجدول (Event Handling)
            dgvShuyookh.SelectionChanged += DgvShuyookh_SelectionChanged;

            this.Controls.Add(dgvShuyookh); // إضافة الجدول إلى النموذج

            // 3. إعداد مجموعة الإدخال (GroupBox)
            gbInput = new GroupBox();
            gbInput.Text = "بيانات الشيخ";
            gbInput.Location = new Point(10, 390);
            gbInput.Size = new Size(930, 200);
            gbInput.Font = new Font("Cairo", 12, FontStyle.Bold);
            gbInput.ForeColor = ColorTranslator.FromHtml("#5A2D87");
            this.Controls.Add(gbInput);

            // 4. إعداد عناصر الإدخال داخل GroupBox (الاسم ورابط الصورة)
            // وسم اسم الشيخ
            Label lblName = new Label { Text = "اسم الشيخ:", Location = new Point(800, 40), Size = new Size(100, 25) };
            txtName = new TextBox { Location = new Point(500, 40), Size = new Size(280, 25) };

            // وسم رابط الصورة
            Label lblPhoto = new Label { Text = "رابط الصورة:", Location = new Point(800, 80), Size = new Size(100, 25) };
            txtPhotoUrl = new TextBox { Location = new Point(500, 80), Size = new Size(280, 25) };

            gbInput.Controls.Add(lblName);
            gbInput.Controls.Add(txtName);
            gbInput.Controls.Add(lblPhoto);
            gbInput.Controls.Add(txtPhotoUrl);

            // 5. إعداد أزرار العمليات (الإضافة، التعديل، الحذف، المسح)
            // زر الإضافة
            btnAdd = CreateButton("إضافة", new Point(20, 150), ColorTranslator.FromHtml("#7C4BB2"));
            btnAdd.Click += BtnAdd_Click;
            gbInput.Controls.Add(btnAdd);

            // زر التعديل
            btnUpdate = CreateButton("تعديل", new Point(160, 150), Color.DarkOrange);
            btnUpdate.Click += BtnUpdate_Click;
            btnUpdate.Enabled = false; // غير مفعل في البداية
            gbInput.Controls.Add(btnUpdate);

            // زر الحذف
            btnDelete = CreateButton("حذف", new Point(300, 150), Color.Red);
            btnDelete.Click += BtnDelete_Click;
            btnDelete.Enabled = false; // غير مفعل في البداية
            gbInput.Controls.Add(btnDelete);

            // زر المسح/الإلغاء
            btnClear = CreateButton("مسح الحقول", new Point(440, 150), Color.Gray);
            btnClear.Click += BtnClear_Click;
            gbInput.Controls.Add(btnClear);
        }

        // ------------------ دالة مساعدة لإنشاء الأزرار (لتنظيم الكود) ------------------
        private Button CreateButton(string text, Point location, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = location;
            btn.Size = new Size(120, 35);
            btn.Font = new Font("Cairo", 12, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ------------------ منطق تحميل البيانات (SELECT) ------------------

        private void LoadShuyookhData()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            // استعلام SQL لجلب جميع المشايخ
            string query = "SELECT SheikhID, NameAR AS 'اسم الشيخ', Bio AS 'نبذة', PhotoURL AS 'رابط الصورة' FROM Shuyookh";

            DataTable dt = dbHelper.ExecuteQuery(query);

            if (dt != null)
            {
                // ربط جدول البيانات بالـ DataGridView
                dgvShuyookh.DataSource = dt;
                // إخفاء عمود المعرف لأنه ليس ضرورياً للمستخدم (ولكننا نحتاجه برمجياً)
                dgvShuyookh.Columns["SheikhID"].Visible = false;
            }
        }

        // ------------------ منطق الأحداث (Event Handling) ------------------

        // عند النقر على صف في الجدول (لتعبئة حقول التعديل)
        private void DgvShuyookh_SelectionChanged(object sender, EventArgs e)
        {
            // تحقق من وجود صفوف محددة
            if (dgvShuyookh.SelectedRows.Count > 0)
            {
                // جلب بيانات الصف المحدد
                DataGridViewRow row = dgvShuyookh.SelectedRows[0];

                // تخزين معرف الشيخ المحدد لاستخدامه في التعديل والحذف
                selectedSheikhId = Convert.ToInt32(row.Cells["SheikhID"].Value);
                // تعبئة حقول الإدخال
                txtName.Text = row.Cells["اسم الشيخ"].Value.ToString();
                txtPhotoUrl.Text = row.Cells["رابط الصورة"].Value.ToString();

                // تفعيل زري التعديل والحذف
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                // إذا لم يتم تحديد أي شيء، نعود إلى وضع الإضافة
                selectedSheikhId = 0;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        // مسح الحقول وإلغاء التحديد
        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPhotoUrl.Clear();
            selectedSheikhId = 0;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            dgvShuyookh.ClearSelection(); // إلغاء تحديد أي صف في الجدول
        }

        // منطق الإضافة (INSERT)
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الشيخ.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "INSERT INTO Shuyookh (NameAR, PhotoURL) VALUES (@Name, @PhotoUrl)";

            // إنشاء المعاملات (Parameters)
            SqlParameter[] parameters = new SqlParameter[]
      {
        new SqlParameter("@Name", txtName.Text),
        new SqlParameter("@PhotoUrl", txtPhotoUrl.Text)
      };

            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("تم إضافة الشيخ بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShuyookhData(); // تحديث الجدول لعرض البيانات الجديدة
                BtnClear_Click(sender, e); // مسح الحقول
            }
        }

        // منطق التعديل (UPDATE)
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSheikhId == 0 || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء تحديد شيخ للتعديل وإدخال الاسم.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "UPDATE Shuyookh SET NameAR = @Name, PhotoURL = @PhotoUrl WHERE SheikhID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Name", txtName.Text),
        new SqlParameter("@PhotoUrl", txtPhotoUrl.Text),
        new SqlParameter("@ID", selectedSheikhId)
            };

            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("تم تعديل بيانات الشيخ بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShuyookhData();
                BtnClear_Click(sender, e);
            }
        }

        // منطق الحذف (DELETE)
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSheikhId == 0)
            {
                MessageBox.Show("الرجاء تحديد شيخ للحذف.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الشيخ؟ سيتم حذف جميع دروسه أيضاً.", "تأكيد الحذف",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                // نستخدم الكود المعتاد، وسيقوم الـ SQL بإزالة الدروس المرتبطة بسبب ON DELETE CASCADE
                string query = "DELETE FROM Shuyookh WHERE SheikhID = @ID";

                SqlParameter[] parameters = new SqlParameter[]
                {
          new SqlParameter("@ID", selectedSheikhId)
                };

                int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("تم حذف الشيخ بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadShuyookhData();
                    BtnClear_Click(sender, e);
                }
            }
        }
    }
}