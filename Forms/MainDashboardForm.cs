//=====================================================================================
// اسم الملف: MainDashboardForm.cs (الواجهة الرئيسية للوحة التحكم)
// الوصف: يعرض قائمة التنقل ويفتح نماذج الإدارة المختلفة.
// الهدف: بنية احترافية للمشروع لاستضافة شاشات الإدارة.
//=====================================================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using TaizSunnahDashboard.Forms;

namespace TaizSunnahDashboard
{
    // تعريف الكلاس الخاص بلوحة القيادة الرئيسية
    public class MainDashboardForm : Form
    {
        // ------------------ تعاريف العناصر ------------------

        // Panel: اللوحة الجانبية (Sidebar) التي تحتوي على أزرار التنقل
        private Panel sidebarPanel;
        // Panel: اللوحة الرئيسية (Content) التي سيتم تحميل النماذج الأخرى داخلها
        private Panel contentPanel;
        // Array: مصفوفة لحفظ أسماء الأزرار
        private string[] menuItems = { "الرئيسية", "إدارة المشايخ", "إدارة المحتوى", "إدارة المستخدمين", "تسجيل الخروج" };

        // ------------------ دالة البناء ------------------

        public MainDashboardForm()
        {
            InitializeDashboardComponent();
        }

        // ------------------ دالة إنشاء المكونات برمجياً ------------------

        private void InitializeDashboardComponent()
        {
            // 1. إعداد خصائص النموذج الرئيسي (MainDashboardForm)
            this.Text = "لوحة تحكم موقع أهل السنة والجماعة";
            this.Size = new Size(1200, 750);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            // 2. إعداد اللوحة الجانبية (sidebarPanel) - القائمة اليمنى
            sidebarPanel = new Panel();
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Size = new Size(250, this.ClientSize.Height);
            sidebarPanel.Dock = DockStyle.Right;
            sidebarPanel.BackColor = ColorTranslator.FromHtml("#5A2D87");
            this.Controls.Add(sidebarPanel);

            // 3. إعداد لوحة المحتوى الرئيسية (contentPanel) - المنطقة اليسرى
            contentPanel = new Panel();
            contentPanel.Location = new Point(0, 0);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.LightGray;
            this.Controls.Add(contentPanel);

            // 4. إنشاء أزرار قائمة التنقل برمجياً (حلقة تكرارية)
            int buttonY = 20;

            foreach (string item in menuItems)
            {
                Button btn = new Button();
                btn.Text = item;
                btn.Name = "btn" + item.Replace(" ", "");
                btn.Size = new Size(200, 50);
                btn.Location = new Point(25, buttonY);
                btn.Font = new Font("Cairo", 14, FontStyle.Bold);
                btn.BackColor = ColorTranslator.FromHtml("#7C4BB2");
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.Click += SidebarButton_Click;

                sidebarPanel.Controls.Add(btn);
                buttonY += 60;
            }

            // 5. تعديل حجم اللوحة الجانبية عند تغيير حجم النافذة
            this.Resize += (sender, e) => {
                sidebarPanel.Size = new Size(250, this.ClientSize.Height);
            };

            // عند فتح لوحة القيادة، يتم عرض "الرئيسية" افتراضياً
            LoadContent("الرئيسية");
        }

        // ------------------ دالة الأحداث (Event Handler) لأزرار القائمة ------------------

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            string buttonText = clickedButton.Text;
            LoadContent(buttonText);
        }

        // ------------------ دالة تحميل المحتوى في اللوحة الرئيسية (التعديل هنا) ------------------

        private void LoadContent(string contentName)
        {
            contentPanel.Controls.Clear();

            Form contentForm = null;

            switch (contentName)
            {
                case "الرئيسية":
                    // إنشاء نموذج ترحيب بسيط يظهر في لوحة المحتوى
                    Label welcomeLabel = new Label();
                    welcomeLabel.Text = "مرحباً بك في لوحة تحكم موقع أهل السنة والجماعة في تعز";
                    welcomeLabel.Font = new Font("Cairo", 24, FontStyle.Bold);
                    welcomeLabel.TextAlign = ContentAlignment.MiddleCenter;
                    welcomeLabel.Dock = DockStyle.Fill;
                    welcomeLabel.ForeColor = ColorTranslator.FromHtml("#5A2D87");
                    contentPanel.Controls.Add(welcomeLabel);
                    break;

                case "إدارة المشايخ":
                    contentForm = new ShuyookhManagementForm();
                    break;

                case "إدارة المحتوى":
                    contentForm = new ContentManagementForm();
                    break;

                case "إدارة المستخدمين":
                    // 🛑 تم تعديل هذا الجزء لإنشاء وفتح واجهة إدارة المستخدمين
                    contentForm = new UserManagementForm();
                    break;

                case "تسجيل الخروج":
                    if (MessageBox.Show("هل أنت متأكد من تسجيل الخروج؟", "تأكيد",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        this.Hide();
                        new LoginForm().Show();
                        this.Close();
                    }
                    break;
            }

            // 3. عرض النموذج الفرعي (إذا تم إنشاؤه)
            if (contentForm != null)
            {
                contentForm.TopLevel = false;
                contentForm.FormBorderStyle = FormBorderStyle.None;
                contentForm.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(contentForm);
                contentForm.Show();
            }
        }
    }
}