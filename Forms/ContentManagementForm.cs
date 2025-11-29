//=====================================================================================
// اسم الملف: ContentManagementForm.cs
// الوصف: شاشة إدارة الدروس (Duroos) والفتاوى (Fatawa).
// الهدف: استخدام TabControl لتنظيم الواجهة وتطبيق CRUD على كيانات الموقع.
//=====================================================================================

using System;
using System.Windows.Forms;
using System.Drawing;
using TaizSunnahDashboard.Data;
using System.Data;
using Microsoft.Data.SqlClient;

namespace TaizSunnahDashboard
{
    public class ContentManagementForm : Form
    {
        // ------------------ تعاريف عناصر الواجهة ------------------

        // TabControl: لتنظيم شاشات الإدارة (دروس وفتاوى)
        private TabControl tabControl;
        // DataGridViews: لعرض الدروس والفتاوى
        private DataGridView dgvDuroos;
        private DataGridView dgvFatawa;
        // عناصر إدخال الدروس
        private ComboBox cmbSheikhs, cmbType; // ComboBox: لاختيار الشيخ ونوع المحتوى
        private TextBox txtDarsTitle, txtAudioUrl;
        private Button btnAddDars, btnUpdateDars, btnDeleteDars, btnClearDars;
        private int selectedDarsId = 0; // معرف الدرس المحدد

        // عناصر إدخال الفتاوى
        private TextBox txtFatwaQuestion, txtFatwaAnswer;
        private DateTimePicker dtpFatwaDate; // لاختيار تاريخ الفتوى
        private Button btnAddFatwa, btnUpdateFatwa, btnDeleteFatwa, btnClearFatwa;
        private int selectedFatwaId = 0; // معرف الفتوى المحددة

        // ------------------ دالة البناء ------------------

        public ContentManagementForm()
        {
            InitializeComponent();
            LoadData(); // تحميل البيانات فور فتح الشاشة
        }

        // ------------------ دالة تحميل البيانات الرئيسية ------------------

        private void LoadData()
        {
            LoadSheikhsToCombobox(); // تحميل قائمة المشايخ لأزرار الإدخال
            LoadDuroosData(); // تحميل بيانات الدروس
            LoadFatawaData(); // تحميل بيانات الفتاوى
        }

        // ------------------ دالة إنشاء المكونات برمجياً ------------------

        private void InitializeComponent()
        {
            // 1. إعداد خصائص النموذج الرئيسي
            this.Text = "إدارة المحتوى (الدروس والفتاوى)";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.ClientSize = new Size(950, 650);

            // 2. إعداد الـ TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill; // ملء النموذج بالكامل
            tabControl.Font = new Font("Cairo", 12, FontStyle.Regular);

            // إنشاء صفحات التبويب
            TabPage tpDuroos = new TabPage("إدارة الدروس الصوتية");
            TabPage tpFatawa = new TabPage("إدارة الفتاوى المكتوبة");

            // إضافة الصفحات إلى TabControl
            tabControl.Controls.Add(tpDuroos);
            tabControl.Controls.Add(tpFatawa);

            this.Controls.Add(tabControl);

            // 3. بناء واجهة إدارة الدروس داخل tpDuroos
            SetupDuroosTab(tpDuroos);

            // 4. بناء واجهة إدارة الفتاوى داخل tpFatawa
            SetupFatawaTab(tpFatawa);
        }

        // ------------------ بناء تبويب إدارة الدروس ------------------

        private void SetupDuroosTab(TabPage tab)
        {
            // 1. DataGridView لعرض الدروس
            dgvDuroos = new DataGridView();
            dgvDuroos.Location = new Point(10, 10);
            dgvDuroos.Size = new Size(920, 300);
            dgvDuroos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDuroos.AllowUserToAddRows = false;
            dgvDuroos.ReadOnly = true;
            dgvDuroos.BackgroundColor = ColorTranslator.FromHtml("#EFE0F7");
            dgvDuroos.SelectionChanged += DgvDuroos_SelectionChanged;
            tab.Controls.Add(dgvDuroos);

            // 2. GroupBox للإدخال
            GroupBox gbInput = new GroupBox { Text = "بيانات الدرس/الخطبة", Location = new Point(10, 320), Size = new Size(920, 250) };
            gbInput.Font = new Font("Cairo", 12, FontStyle.Bold);
            gbInput.ForeColor = ColorTranslator.FromHtml("#5A2D87");
            tab.Controls.Add(gbInput);

            // 3. عناصر الإدخال (ComboBox و TextBox)
            // وسم اختيار الشيخ
            Label lblSheikh = new Label { Text = "الشيخ:", Location = new Point(800, 40), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            cmbSheikhs = new ComboBox { Location = new Point(600, 40), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            // وسم نوع المحتوى
            Label lblType = new Label { Text = "النوع:", Location = new Point(480, 40), Size = new Size(50, 25), TextAlign = ContentAlignment.MiddleLeft };
            cmbType = new ComboBox { Location = new Point(350, 40), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new string[] { "درس", "خطبة", "محاضرة" });

            // وسم العنوان
            Label lblTitle = new Label { Text = "العنوان:", Location = new Point(800, 80), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtDarsTitle = new TextBox { Location = new Point(350, 80), Size = new Size(430, 25) };

            // وسم رابط الصوت
            Label lblUrl = new Label { Text = "رابط الصوت:", Location = new Point(800, 120), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtAudioUrl = new TextBox { Location = new Point(350, 120), Size = new Size(430, 25) };

            gbInput.Controls.AddRange(new Control[] { lblSheikh, cmbSheikhs, lblType, cmbType, lblTitle, txtDarsTitle, lblUrl, txtAudioUrl });

            // 4. أزرار العمليات
            btnAddDars = CreateButton("إضافة درس", new Point(20, 180), ColorTranslator.FromHtml("#7C4BB2"));
            btnAddDars.Click += BtnAddDars_Click;

            btnUpdateDars = CreateButton("تعديل درس", new Point(150, 180), Color.DarkOrange);
            btnUpdateDars.Click += BtnUpdateDars_Click;
            btnUpdateDars.Enabled = false;

            btnDeleteDars = CreateButton("حذف درس", new Point(280, 180), Color.Red);
            btnDeleteDars.Click += BtnDeleteDars_Click;
            btnDeleteDars.Enabled = false;

            btnClearDars = CreateButton("مسح", new Point(410, 180), Color.Gray);
            btnClearDars.Click += BtnClearDars_Click;

            gbInput.Controls.AddRange(new Control[] { btnAddDars, btnUpdateDars, btnDeleteDars, btnClearDars });
        }

        // ------------------ بناء تبويب إدارة الفتاوى ------------------

        private void SetupFatawaTab(TabPage tab)
        {
            // 1. DataGridView لعرض الفتاوى
            dgvFatawa = new DataGridView();
            dgvFatawa.Location = new Point(10, 10);
            dgvFatawa.Size = new Size(920, 300);
            dgvFatawa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFatawa.AllowUserToAddRows = false;
            dgvFatawa.ReadOnly = true;
            dgvFatawa.BackgroundColor = ColorTranslator.FromHtml("#EFE0F7");
            dgvFatawa.SelectionChanged += DgvFatawa_SelectionChanged;
            tab.Controls.Add(dgvFatawa);

            // 2. GroupBox للإدخال
            GroupBox gbInput = new GroupBox { Text = "بيانات الفتوى", Location = new Point(10, 320), Size = new Size(920, 300) };
            gbInput.Font = new Font("Cairo", 12, FontStyle.Bold);
            gbInput.ForeColor = ColorTranslator.FromHtml("#5A2D87");
            tab.Controls.Add(gbInput);

            // 3. عناصر الإدخال
            // وسم السؤال
            Label lblQuestion = new Label { Text = "السؤال:", Location = new Point(800, 40), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtFatwaQuestion = new TextBox { Location = new Point(50, 40), Size = new Size(730, 25), Multiline = true, Height = 60 };

            // وسم الجواب
            Label lblAnswer = new Label { Text = "الجواب:", Location = new Point(800, 110), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            txtFatwaAnswer = new TextBox { Location = new Point(50, 110), Size = new Size(730, 25), Multiline = true, Height = 60 };

            // وسم التاريخ
            Label lblDate = new Label { Text = "تاريخ الفتوى:", Location = new Point(800, 180), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleLeft };
            dtpFatwaDate = new DateTimePicker { Location = new Point(50, 180), Size = new Size(200, 25), Value = DateTime.Now };

            gbInput.Controls.AddRange(new Control[] { lblQuestion, txtFatwaQuestion, lblAnswer, txtFatwaAnswer, lblDate, dtpFatwaDate });

            // 4. أزرار العمليات
            btnAddFatwa = CreateButton("إضافة فتوى", new Point(20, 240), ColorTranslator.FromHtml("#7C4BB2"));
            btnAddFatwa.Click += BtnAddFatwa_Click;

            btnUpdateFatwa = CreateButton("تعديل فتوى", new Point(150, 240), Color.DarkOrange);
            btnUpdateFatwa.Click += BtnUpdateFatwa_Click;
            btnUpdateFatwa.Enabled = false;

            btnDeleteFatwa = CreateButton("حذف فتوى", new Point(280, 240), Color.Red);
            btnDeleteFatwa.Click += BtnDeleteFatwa_Click;
            btnDeleteFatwa.Enabled = false;

            btnClearFatwa = CreateButton("مسح", new Point(410, 240), Color.Gray);
            btnClearFatwa.Click += BtnClearFatwa_Click;

            gbInput.Controls.AddRange(new Control[] { btnAddFatwa, btnUpdateFatwa, btnDeleteFatwa, btnClearFatwa });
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

        // ------------------ منطق تحميل البيانات ------------------

        // تحميل أسماء المشايخ إلى ComboBox (مهم للربط)
        private void LoadSheikhsToCombobox()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "SELECT SheikhID, NameAR FROM Shuyookh ORDER BY NameAR";
            DataTable dt = dbHelper.ExecuteQuery(query);

            if (dt != null)
            {
                // DataSource: مصدر البيانات
                cmbSheikhs.DataSource = dt;
                // DisplayMember: العمود الذي سيظهر للمستخدم (اسم الشيخ)
                cmbSheikhs.DisplayMember = "NameAR";
                // ValueMember: العمود الذي يتم تخزينه كقيمة (معرف الشيخ)
                cmbSheikhs.ValueMember = "SheikhID";

                // تحديد أول عنصر كقيمة افتراضية
                if (cmbSheikhs.Items.Count > 0)
                    cmbSheikhs.SelectedIndex = 0;
            }
        }

        // تحميل بيانات الدروس
        private void LoadDuroosData()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            // استعلام لجلب بيانات الدروس مع اسم الشيخ المرتبط بها (JOIN)
            string query = @"SELECT D.DarsID, S.NameAR AS 'الشيخ', D.Title AS 'العنوان', 
                             D.Type AS 'النوع', D.AudioURL AS 'رابط الصوت', D.DateAdded AS 'تاريخ الإضافة', D.SheikhID
                             FROM Duroos D JOIN Shuyookh S ON D.SheikhID = S.SheikhID ORDER BY D.DateAdded DESC";

            DataTable dt = dbHelper.ExecuteQuery(query);

            if (dt != null)
            {
                dgvDuroos.DataSource = dt;
                dgvDuroos.Columns["DarsID"].Visible = false;
                // إخفاء الـ SheikhID لأنه موجود في الـ NameAR
                dgvDuroos.Columns["SheikhID"].Visible = false;
            }
        }

        // تحميل بيانات الفتاوى
        private void LoadFatawaData()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "SELECT FatwaID, Question AS 'السؤال', Answer AS 'الجواب', FatwaDate AS 'التاريخ' FROM Fatawa ORDER BY FatwaDate DESC";

            DataTable dt = dbHelper.ExecuteQuery(query);

            if (dt != null)
            {
                dgvFatawa.DataSource = dt;
                dgvFatawa.Columns["FatwaID"].Visible = false;
            }
        }

        // ------------------ منطق الأحداث - تبويب الدروس ------------------

        // عند اختيار صف في جدول الدروس
        private void DgvDuroos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDuroos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDuroos.SelectedRows[0];

                selectedDarsId = Convert.ToInt32(row.Cells["DarsID"].Value);
                txtDarsTitle.Text = row.Cells["العنوان"].Value.ToString();
                txtAudioUrl.Text = row.Cells["رابط الصوت"].Value.ToString();
                cmbType.SelectedItem = row.Cells["النوع"].Value.ToString();

                // تعيين الـ ComboBox لاختيار الشيخ الصحيح
                string sheikhName = row.Cells["الشيخ"].Value.ToString();
                cmbSheikhs.Text = sheikhName; // تحديد النص مباشرة

                btnUpdateDars.Enabled = true;
                btnDeleteDars.Enabled = true;
            }
            else
            {
                selectedDarsId = 0;
                btnUpdateDars.Enabled = false;
                btnDeleteDars.Enabled = false;
            }
        }

        // مسح حقول الدروس
        private void BtnClearDars_Click(object sender, EventArgs e)
        {
            txtDarsTitle.Clear();
            txtAudioUrl.Clear();
            selectedDarsId = 0;
            cmbSheikhs.SelectedIndex = 0;
            cmbType.SelectedIndex = -1; // لا يتم اختيار أي نوع
            btnUpdateDars.Enabled = false;
            btnDeleteDars.Enabled = false;
            dgvDuroos.ClearSelection();
        }

        // إضافة درس (INSERT)
        private void BtnAddDars_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDarsTitle.Text) || cmbSheikhs.SelectedValue == null)
            {
                MessageBox.Show("الرجاء إدخال العنوان واختيار الشيخ.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "INSERT INTO Duroos (Title, AudioURL, Type, SheikhID) VALUES (@Title, @Url, @Type, @SheikhID)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Title", txtDarsTitle.Text),
                new SqlParameter("@Url", txtAudioUrl.Text),
                new SqlParameter("@Type", cmbType.Text), // نوع المحتوى من ComboBox
                // القيمة المحددة من ComboBox
                new SqlParameter("@SheikhID", Convert.ToInt32(cmbSheikhs.SelectedValue))
            };

            if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("تم إضافة الدرس بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuroosData();
                BtnClearDars_Click(sender, e);
            }
        }

        // تعديل درس (UPDATE)
        private void BtnUpdateDars_Click(object sender, EventArgs e)
        {
            if (selectedDarsId == 0 || cmbSheikhs.SelectedValue == null) return;

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "UPDATE Duroos SET Title = @Title, AudioURL = @Url, Type = @Type, SheikhID = @SheikhID WHERE DarsID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Title", txtDarsTitle.Text),
                new SqlParameter("@Url", txtAudioUrl.Text),
                new SqlParameter("@Type", cmbType.Text),
                new SqlParameter("@SheikhID", Convert.ToInt32(cmbSheikhs.SelectedValue)),
                new SqlParameter("@ID", selectedDarsId)
            };

            if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("تم تعديل بيانات الدرس بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuroosData();
                BtnClearDars_Click(sender, e);
            }
        }

        // حذف درس (DELETE)
        private void BtnDeleteDars_Click(object sender, EventArgs e)
        {
            if (selectedDarsId == 0) return;

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الدرس؟", "تأكيد الحذف",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                string query = "DELETE FROM Duroos WHERE DarsID = @ID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ID", selectedDarsId)
                };

                if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("تم حذف الدرس بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuroosData();
                    BtnClearDars_Click(sender, e);
                }
            }
        }

        // ------------------ منطق الأحداث - تبويب الفتاوى ------------------

        // عند اختيار صف في جدول الفتاوى
        private void DgvFatawa_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFatawa.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvFatawa.SelectedRows[0];

                selectedFatwaId = Convert.ToInt32(row.Cells["FatwaID"].Value);
                txtFatwaQuestion.Text = row.Cells["السؤال"].Value.ToString();
                txtFatwaAnswer.Text = row.Cells["الجواب"].Value.ToString();
                dtpFatwaDate.Value = Convert.ToDateTime(row.Cells["التاريخ"].Value);

                btnUpdateFatwa.Enabled = true;
                btnDeleteFatwa.Enabled = true;
            }
            else
            {
                selectedFatwaId = 0;
                btnUpdateFatwa.Enabled = false;
                btnDeleteFatwa.Enabled = false;
            }
        }

        // مسح حقول الفتاوى
        private void BtnClearFatwa_Click(object sender, EventArgs e)
        {
            txtFatwaQuestion.Clear();
            txtFatwaAnswer.Clear();
            dtpFatwaDate.Value = DateTime.Now;
            selectedFatwaId = 0;
            btnUpdateFatwa.Enabled = false;
            btnDeleteFatwa.Enabled = false;
            dgvFatawa.ClearSelection();
        }

        // إضافة فتوى (INSERT)
        private void BtnAddFatwa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFatwaQuestion.Text) || string.IsNullOrWhiteSpace(txtFatwaAnswer.Text))
            {
                MessageBox.Show("الرجاء إدخال السؤال والجواب.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "INSERT INTO Fatawa (Question, Answer, FatwaDate) VALUES (@Q, @A, @Date)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Q", txtFatwaQuestion.Text),
                new SqlParameter("@A", txtFatwaAnswer.Text),
                new SqlParameter("@Date", dtpFatwaDate.Value.Date) // تخزين التاريخ فقط
            };

            if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("تم إضافة الفتوى بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFatawaData();
                BtnClearFatwa_Click(sender, e);
            }
        }

        // تعديل فتوى (UPDATE)
        private void BtnUpdateFatwa_Click(object sender, EventArgs e)
        {
            if (selectedFatwaId == 0 || string.IsNullOrWhiteSpace(txtFatwaQuestion.Text) || string.IsNullOrWhiteSpace(txtFatwaAnswer.Text)) return;

            DatabaseHelper dbHelper = new DatabaseHelper();
            string query = "UPDATE Fatawa SET Question = @Q, Answer = @A, FatwaDate = @Date WHERE FatwaID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Q", txtFatwaQuestion.Text),
                new SqlParameter("@A", txtFatwaAnswer.Text),
                new SqlParameter("@Date", dtpFatwaDate.Value.Date),
                new SqlParameter("@ID", selectedFatwaId)
            };

            if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("تم تعديل الفتوى بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFatawaData();
                BtnClearFatwa_Click(sender, e);
            }
        }

        // حذف فتوى (DELETE)
        private void BtnDeleteFatwa_Click(object sender, EventArgs e)
        {
            if (selectedFatwaId == 0) return;

            if (MessageBox.Show("هل أنت متأكد من حذف هذه الفتوى؟", "تأكيد الحذف",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                string query = "DELETE FROM Fatawa WHERE FatwaID = @ID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ID", selectedFatwaId)
                };

                if (dbHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("تم حذف الفتوى بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFatawaData();
                    BtnClearFatwa_Click(sender, e);
                }
            }
        }
    }
}