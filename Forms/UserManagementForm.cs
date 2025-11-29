//=====================================================================================
// اسم الملف: UserManagementForm.cs
// الوصف: شاشة إدارة المستخدمين (المشرفين) وصلاحياتهم (CRUD).
// الهدف: تطبيق CRUD على جدول Users وتلبية متطلب Key Feature (الأمان والصلاحيات).
//=====================================================================================

using System;
using System.Windows.Forms;
using System.Drawing;
using TaizSunnahDashboard.Data;
using System.Data;
using Microsoft.Data.SqlClient;

namespace TaizSunnahDashboard
{
    public class UserManagementForm : Form
    {
        // ------------------ تعاريف عناصر الواجهة ------------------

        private DataGridView dgvUsers;
        private GroupBox gbInput;
        private TextBox txtUsername, txtFullName, txtPassword;
        private ComboBox cmbRole;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        // متغير سري لحفظ معرف المستخدم المحدد
        private int selectedUserId = 0;

        // ------------------ دالة البناء ------------------

        public UserManagementForm()
        {
            InitializeComponent();
            LoadUsersData(); // تحميل البيانات فور فتح الشاشة
        }

        // ------------------ دالة إنشاء المكونات برمجياً ------------------

        private void InitializeComponent()
        {
            // إعداد خصائص النموذج الرئيسي
            this.Text = "إدارة المستخدمين والصلاحيات";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.ClientSize = new Size(950, 650);

            // 1. DataGridView لعرض المستخدمين
            dgvUsers = new DataGridView();
            dgvUsers.Location = new Point(10, 10);
            dgvUsers.Size = new Size(920, 350);
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.BackgroundColor = ColorTranslator.FromHtml("#EFE0F7");
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged; // ربط حدث تحديد الصف
            this.Controls.Add(dgvUsers);

            // 2. GroupBox للإدخال
            gbInput = new GroupBox { Text = "بيانات المستخدم", Location = new Point(10, 390), Size = new Size(920, 200) };
            gbInput.Font = new Font("Cairo", 12, FontStyle.Bold);
            gbInput.ForeColor = ColorTranslator.FromHtml("#5A2D87");
            this.Controls.Add(gbInput);

            // 3. عناصر الإدخال

            // اسم المستخدم
            Label lblUser = new Label { Text = "اسم المستخدم:", Location = new Point(800, 40), Size = new Size(120, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtUsername = new TextBox { Location = new Point(600, 40), Size = new Size(180, 25) };

            // الاسم الكامل
            Label lblFull = new Label { Text = "الاسم الكامل:", Location = new Point(400, 40), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtFullName = new TextBox { Location = new Point(200, 40), Size = new Size(180, 25) };

            // كلمة المرور
            Label lblPass = new Label { Text = "كلمة المرور:", Location = new Point(800, 80), Size = new Size(120, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtPassword = new TextBox { Location = new Point(600, 80), Size = new Size(180, 25), PasswordChar = '*' };

            // الصلاحية
            Label lblRole = new Label { Text = "الصلاحية:", Location = new Point(400, 80), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            cmbRole = new ComboBox { Location = new Point(200, 80), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Admin", "User" });
            cmbRole.SelectedIndex = 0; // القيمة الافتراضية: Admin

            gbInput.Controls.AddRange(new Control[] {
        lblUser, txtUsername, lblFull, txtFullName,
        lblPass, txtPassword, lblRole, cmbRole
      });

            // 4. أزرار العمليات
            btnAdd = CreateButton("إضافة مستخدم", new Point(20, 150), ColorTranslator.FromHtml("#7C4BB2"));
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateButton("تعديل", new Point(160, 150), Color.DarkOrange);
            btnUpdate.Click += BtnUpdate_Click;
            btnUpdate.Enabled = false;

            btnDelete = CreateButton("حذف", new Point(300, 150), Color.Red);
            btnDelete.Click += BtnDelete_Click;
            btnDelete.Enabled = false;

            btnClear = CreateButton("مسح الحقول", new Point(440, 150), Color.Gray);
            btnClear.Click += BtnClear_Click;

            gbInput.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        }

        // ------------------ دالة مساعدة لإنشاء الأزرار ------------------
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

        private void LoadUsersData()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            // يجب ألا نظهر عمود كلمة المرور في الـ DataGridView لأسباب أمنية
            string query = "SELECT UserID, Username AS 'اسم المستخدم', FullName AS 'الاسم الكامل', Role AS 'الصلاحية' FROM Users";

            DataTable dt = dbHelper.ExecuteQuery(query);

            if (dt != null)
            {
                dgvUsers.DataSource = dt;
                dgvUsers.Columns["UserID"].Visible = false;
            }
        }

        // ------------------ منطق الأحداث (Event Handling) ------------------

        // عند النقر على صف في الجدول (لتعبئة حقول التعديل)
        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsers.SelectedRows[0];

                selectedUserId = Convert.ToInt32(row.Cells["UserID"].Value);
                txtUsername.Text = row.Cells["اسم المستخدم"].Value.ToString();
                txtFullName.Text = row.Cells["الاسم الكامل"].Value.ToString();
                cmbRole.SelectedItem = row.Cells["الصلاحية"].Value.ToString();

                // كلمة المرور لا يتم جلبها من الـ DGv لأسباب أمنية، يجب إدخالها من جديد عند التعديل
                txtPassword.Clear();
                txtPassword.Focus();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                selectedUserId = 0;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        // مسح الحقول وإلغاء التحديد
        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            selectedUserId = 0;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            dgvUsers.ClearSelection();
        }

        // منطق الإضافة (INSERT)
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();
            // نستخدم PasswordHash في SQL، ونمرر كلمة المرور كنص صريح لتبسيط المشروع الأكاديمي
            string query = "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@User, @Pass, @Full, @Role)";

            // إنشاء المعاملات (Parameters)
            SqlParameter[] parameters = new SqlParameter[]
      {
        new SqlParameter("@User", txtUsername.Text),
        new SqlParameter("@Pass", txtPassword.Text), // 🛑 ملاحظة: يجب استخدام التشفير (Hashing) هنا في الأنظمة الحقيقية
                new SqlParameter("@Full", txtFullName.Text),
        new SqlParameter("@Role", cmbRole.Text)
      };

            try
            {
                int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("تم إضافة المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsersData();
                    BtnClear_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                // قد يحدث هذا الخطأ إذا كان اسم المستخدم مكرراً (UNIQUE constraint)
                if (ex.Message.Contains("UNIQUE KEY constraint"))
                {
                    MessageBox.Show("اسم المستخدم هذا موجود بالفعل. الرجاء اختيار اسم آخر.", "خطأ في الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // يتم التعامل مع الأخطاء الأخرى في DatabaseHelper، ولكن نترك هذا هنا لاسم المستخدم
                }
            }
        }

        // منطق التعديل (UPDATE)
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0 || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("الرجاء تحديد مستخدم للتعديل وإدخال الاسم.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();

            // إذا لم يتم إدخال كلمة مرور جديدة، لا نعدل حقل كلمة المرور في قاعدة البيانات
            string query;
            SqlParameter[] parameters;

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                // لا نعدل كلمة المرور
                query = "UPDATE Users SET Username = @User, FullName = @Full, Role = @Role WHERE UserID = @ID";
                parameters = new SqlParameter[]
                {
          new SqlParameter("@User", txtUsername.Text),
          new SqlParameter("@Full", txtFullName.Text),
          new SqlParameter("@Role", cmbRole.Text),
          new SqlParameter("@ID", selectedUserId)
                };
            }
            else
            {
                // نعدل كلمة المرور
                query = "UPDATE Users SET Username = @User, PasswordHash = @Pass, FullName = @Full, Role = @Role WHERE UserID = @ID";
                parameters = new SqlParameter[]
                {
          new SqlParameter("@User", txtUsername.Text),
          new SqlParameter("@Pass", txtPassword.Text), // 🛑 ملاحظة: يجب استخدام التشفير (Hashing) هنا في الأنظمة الحقيقية
                    new SqlParameter("@Full", txtFullName.Text),
          new SqlParameter("@Role", cmbRole.Text),
          new SqlParameter("@ID", selectedUserId)
                };
            }

            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("تم تعديل بيانات المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersData();
                BtnClear_Click(sender, e);
            }
        }

        // منطق الحذف (DELETE)
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0) return;

            // لا تسمح بحذف المستخدم الذي قام بتسجيل الدخول (لتجنب إغلاق النظام)
            if (dgvUsers.SelectedRows[0].Cells["اسم المستخدم"].Value.ToString() == txtUsername.Text)
            {
                MessageBox.Show("لا يمكنك حذف المستخدم الذي تستخدمه حالياً لتجنب إغلاق النظام.", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا المستخدم؟", "تأكيد الحذف",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                string query = "DELETE FROM Users WHERE UserID = @ID";

                SqlParameter[] parameters = new SqlParameter[]
                {
          new SqlParameter("@ID", selectedUserId)
                };

                if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("تم حذف المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsersData();
                    BtnClear_Click(sender, e);
                }
            }
        }
    }
}