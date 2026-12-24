using System.Drawing.Drawing2D;


namespace Curs_Bee
{

    public partial class LoginCreate : Form
    {
        private bool isPlaceholderActive1 = true;
        private bool isPlaceholderActive2 = true;
        bool Mode = true;
        public LoginCreate()
        {
            InitializeComponent();
            textBox1.Text = "Почта";
            textBox1.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActive1 = true;

            textBox2.Text = "Пароль";
            textBox2.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActive2 = true;
            RoundControl(EmailPole, 25);
            RoundControl(PasswordPole, 25);

            this.ActiveControl = null;

            RoundControl(EmailPole, 25);
            DrawBorder(EmailPole, Color.FromArgb(50, 15, 3), 2, 25);
            RoundControl(PasswordPole, 25);
            DrawBorder(PasswordPole, Color.FromArgb(50, 15, 3), 2, 25);
            RoundControl(button1, 25);
        }

        private void RoundControl(Control control, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }
        public static void DrawBorder(Control control, Color color, float thickness, int radius = 0)
        {
            control.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(
                    thickness / 2f,
                    thickness / 2f,
                    control.Width - thickness,
                    control.Height - thickness);

                using var pen = new Pen(color, thickness);

                if (radius <= 0)
                {
                    e.Graphics.DrawRectangle(pen,
                        rect.X, rect.Y, rect.Width, rect.Height);
                }
                else
                {
                    using var path = new GraphicsPath();
                    float d = radius * 2f;

                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();

                    e.Graphics.DrawPath(pen, path);
                }
            };
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (Mode == true)
            {
                label3.Text = "Войти в аккаунт";
                button1.Text = "Создать";
                Mode = false;
            }
            else
            {
                label3.Text = "Создать аккаунт";
                button1.Text = "Войти";
                Mode = true;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Почта";
                textBox1.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActive1 = true;
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActive1) return;
            if (textBox1.Text == "Почта")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActive1 = false;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.Text = "Пароль";
                textBox2.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActive2 = true;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActive2) return;
            if (textBox2.Text == "Пароль")
            {
                textBox2.Text = string.Empty;
                textBox2.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActive2 = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AppData.Logout();
            var catalog = new Catalog();
            catalog.Show();
            this.Hide();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            label4.Visible = false;
            label5.Visible = false;

            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || email == "Почта" ||
                string.IsNullOrWhiteSpace(password) || password == "Пароль")
            {
                label4.Text = "Заполните все поля";
                label4.Visible = true;
                return;
            }

            if (Mode)
            {
                //Вход в акк
                var user = AppData.Authenticate(email, password);

                if (user == null)
                {
                    bool emailExists = AppData.Users.Any(u => u.Email == email);

                    if (!emailExists)
                    {
                        label4.Text = "Такого аккаунта нет";
                        label4.Visible = true;
                    }
                    else
                    {
                        label5.Text = "Неверный пароль";
                        label5.Visible = true;
                    }
                    return;
                }

                AppData.Login(user);

                if (user.RoleName == "Администратор")
                    new AdminPanel().Show();
                else
                    new Catalog().Show();

                this.Hide();
            }
            else
            {
                //Создание акка
                if (AppData.Users.Any(u => u.Email == email))
                {
                    label4.Text = "Такая почта уже используется";
                    label4.Visible = true;
                    return;
                }

                var newUser = new User
                {
                    Id = AppData.Users.Count > 0 ? AppData.Users.Max(u => u.Id) + 1 : 1,
                    Login = email,
                    Email = email,
                    Password = password,
                    Name = "Нет имени",
                    RoleName = "Студент",
                    AvatarUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    IsAuthorized = true
                };

                AppData.Users.Add(newUser);
                AppData.Login(newUser);

                new Catalog().Show();
                this.Hide();
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {
            var login = new Catalog();
            login.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f is Catalog || f is SettingsWindow || f is AdminPanel) f.Close();
        }
    }
}
