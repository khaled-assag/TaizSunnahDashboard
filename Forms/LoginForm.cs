using System;
using System.Windows.Forms;
using System.Drawing;
using TaizSunnahDashboard.Data;

namespace TaizSunnahDashboard.Forms
{
    public class LoginForm : Form
    {
        // تعريف العناصر التي ستظهر في الشاشة
        private Panel cardPanel; // لوحة تشبه البطاقة في المنتصف
        private Label lblIcon; // أيقونة رمزية بدلاً من صورة
        private Label lblTitle; // العنوان
        private TextBox txtUsername; // حقل اسم المستخدم
        private TextBox txtPassword; // حقل كلمة المرور
        private Button btnLogin; // زر الدخول

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // إعدادات النافذة الرئيسية (الخلفية والاتجاه)
            this.Text = "تسجيل الدخول - لوحة التحكم";
            this.Size = new Size(500, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke; // لون خلفية رمادي فاتح جداً لتمييز البطاقة
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // إعداد البطاقة الوسطية (الحاوية)
            cardPanel = new Panel();
            cardPanel.Size = new Size(350, 450);
            // توسيط البطاقة حسابياً
            cardPanel.Location = new Point((this.ClientSize.Width - cardPanel.Width) / 2, (this.ClientSize.Height - cardPanel.Height) / 2);
            cardPanel.BackColor = Color.White; // لون البطاقة أبيض ناصع
            this.Controls.Add(cardPanel);

            // الأيقونة الرمزية في الأعلى
            lblIcon = new Label();
            lblIcon.Text = "🕌"; // رمز المسجد
            lblIcon.Font = new Font("Segoe UI Emoji", 50); // حجم كبير للأيقونة
            lblIcon.AutoSize = false;
            lblIcon.Size = new Size(350, 80);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblIcon.Location = new Point(0, 20);
            cardPanel.Controls.Add(lblIcon);

            // العنوان الرئيسي
            lblTitle = new Label();
            lblTitle.Text = "أهل السنة والجماعة\nتعـز";
            lblTitle.Font = new Font("Cairo", 18, FontStyle.Bold);
            lblTitle.ForeColor = ColorTranslator.FromHtml("#5A2D87"); // اللون البنفسجي الغامق
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(350, 70);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(0, 100);
            cardPanel.Controls.Add(lblTitle);

            // حقل اسم المستخدم
            txtUsername = new TextBox();
            txtUsername.Font = new Font("Cairo", 12);
            txtUsername.Size = new Size(300, 35);
            txtUsername.Location = new Point(25, 190);
            txtUsername.Text = "اسم المستخدم";
            txtUsername.ForeColor = Color.Gray;
            // أحداث لتفريغ النص عند الكتابة
            txtUsername.Enter += (s, e) => { if (txtUsername.Text == "اسم المستخدم") { txtUsername.Text = ""; txtUsername.ForeColor = Color.Black; } };
            txtUsername.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtUsername.Text)) { txtUsername.Text = "اسم المستخدم"; txtUsername.ForeColor = Color.Gray; } };
            cardPanel.Controls.Add(txtUsername);

            // حقل كلمة المرور
            txtPassword = new TextBox();
            txtPassword.Font = new Font("Cairo", 12);
            txtPassword.Size = new Size(300, 35);
            txtPassword.Location = new Point(25, 240);
            txtPassword.Text = "كلمة المرور";
            txtPassword.ForeColor = Color.Gray;
            // أحداث لتشفير النص عند الكتابة
            txtPassword.Enter += (s, e) => {
                if (txtPassword.Text == "كلمة المرور")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.PasswordChar = '•';
                }
            };
            txtPassword.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.Text = "كلمة المرور";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                }
            };
            cardPanel.Controls.Add(txtPassword);

            // زر تسجيل الدخول
            btnLogin = new Button();
            btnLogin.Text = "تسجيل الدخول";
            btnLogin.Font = new Font("Cairo", 14, FontStyle.Bold);
            btnLogin.BackColor = ColorTranslator.FromHtml("#5A2D87"); // خلفية بنفسجية
            btnLogin.ForeColor = Color.White; // نص أبيض
            btnLogin.FlatStyle = FlatStyle.Flat; // نمط مسطح عصري
            btnLogin.FlatAppearance.BorderSize = 0; // بدون حدود
            btnLogin.Size = new Size(300, 50);
            btnLogin.Location = new Point(25, 320);
            btnLogin.Cursor = Cursors.Hand; // تغيير شكل الماوس عند المرور
            btnLogin.Click += BtnLogin_Click; // ربط حدث الضغط
            cardPanel.Controls.Add(btnLogin);
        }

        // دالة التحقق من البيانات
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            // التحقق من أن الحقول ليست فارغة
            if (user == "اسم المستخدم" || string.IsNullOrWhiteSpace(user) ||
                pass == "كلمة المرور" || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("يرجى إدخال البيانات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper db = new DatabaseHelper();
            if (db.AuthenticateUser(user, pass))
            {
                this.Hide(); // إخفاء هذه الشاشة
                MainDashboardForm dashboard = new MainDashboardForm(); // فتح الشاشة الرئيسية
                dashboard.Show();
                dashboard.FormClosed += (s, args) => this.Close(); // إغلاق التطبيق عند إغلاق الرئيسية
            }
            else
            {
                MessageBox.Show("بيانات الدخول غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}