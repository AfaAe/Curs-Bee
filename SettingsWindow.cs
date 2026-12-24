using Curs_Bee;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class SettingsWindow : Form
    {
        private bool isPlaceholderActive1 = true;
        private bool isPlaceholderActiveOld = true;
        private bool isPlaceholderActiveNew = true;

        public SettingsWindow()
        {
            InitializeComponent();

            Round(SaveBut, 25);
            Round(DeleteAccount, 25);
            Round(button4, 25);
            Round(button6, 25);
            Round(button5, 25);

            avatar_url.Text = "Ссылка";
            avatar_url.ForeColor = Color.FromArgb(181, 171, 162);
            this.ActiveControl = null;

            RoundControl(EmailPole, 25);
            DrawBorder(EmailPole, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel6, 25);
            DrawBorder(panel6, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel8, 25);
            DrawBorder(panel8, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel10, 25);
            DrawBorder(panel10, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel12, 25);
            DrawBorder(panel12, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel14, 25);
            DrawBorder(panel14, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel15, 25);
            DrawBorder(panel15, Color.FromArgb(50, 15, 3), 2, 25);

            RoundControl(panel13, 25);
            DrawBorder(panel13, Color.FromArgb(50, 15, 3), 2, 25);

            panel8.SendToBack();
            panel10.SendToBack();
            panel12.SendToBack();
            panel14.SendToBack();

            NameEditBox.BringToFront();
            LoginEditBox.BringToFront();
            EmailEditBox.BringToFront();
            InterestsBoxx.BringToFront();

            Oldpassword.UseSystemPasswordChar = false;
            Oldpassword.Text = "Пароль";
            Oldpassword.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActiveOld = true;

            Newpassword.UseSystemPasswordChar = false;
            Newpassword.Text = "Новый пароль";
            Newpassword.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActiveNew = true;

            panel6.Visible = false;
            label3.Visible = false;
            label7.Visible = false;

            LoadUserInfo();
        }

        private void Round(Control control, int radius)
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

        private void LoadUserInfo()
        {
            var u = AppData.CurrentUser;

            usName.Text = u.Name;
            login.Text = u.Login;
            email.Text = u.Email;
            Interests.Text = u.Interests;

            MakeCircle(AvatarPic);
            _ = LoadAvatar(AvatarPic, u.AvatarUrl);
        }

        private void SaveBut_Click(object sender, EventArgs e)
        {
            var u = AppData.CurrentUser;

            string newName = NameEditBox.Text.Trim();
            string newLogin = LoginEditBox.Text.Trim();
            string newEmail = EmailEditBox.Text.Trim();
            string newInterests = InterestsBoxx.Text.Trim();

            bool loginBusy = AppData.Users.Any(x => x.Id != u.Id && x.Login == newLogin);
            bool emailBusy = AppData.Users.Any(x => x.Id != u.Id && x.Email == newEmail);

            if (loginBusy || emailBusy)
            {
                label3.Text = "Логин или почта уже используются";
                label3.ForeColor = Color.FromArgb(180, 60, 60);
                label3.Visible = true;
                label3.BringToFront();
                return;
            }

            u.Name = newName;
            u.Login = newLogin;
            u.Email = newEmail;
            u.Interests = newInterests;

            usName.Text = u.Name;
            login.Text = u.Login;
            email.Text = u.Email;
            Interests.Text = u.Interests;

            panel6.Visible = false;

            label3.Text = "Изменения сохранены";
            label3.ForeColor = Color.FromArgb(80, 150, 80);
            label3.Visible = true;
            label3.BringToFront();
        }

        private void DeleteAccount_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Все данные и курсы будут удалены. Продолжить?",
                    "Удаление аккаунта",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string pass = PromptPassword();
            if (pass == null) return;

            if (pass != AppData.CurrentUser.Password)
            {
                label3.Text = "Неверный пароль";
                label3.ForeColor = Color.FromArgb(180, 60, 60);
                label3.Visible = true;
                label3.BringToFront();
                return;
            }

            AppData.Users.Remove(AppData.CurrentUser);
            AppData.Logout();

            var loginForm = new LoginCreate();
            loginForm.Show();
            this.Hide();
        }

        private string PromptPassword()
        {
            using var dlg = new Form
            {
                Text = "Подтвердите пароль",
                Width = 340,
                Height = 160,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var tb = new TextBox
            {
                UseSystemPasswordChar = true,
                Location = new Point(20, 25),
                Width = 280
            };

            var ok = new Button
            {
                Text = "Подтвердить",
                Location = new Point(200, 70),
                DialogResult = DialogResult.OK
            };

            var cancel = new Button
            {
                Text = "Отмена",
                Location = new Point(110, 70),
                DialogResult = DialogResult.Cancel
            };

            dlg.Controls.Add(tb);
            dlg.Controls.Add(ok);
            dlg.Controls.Add(cancel);
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;

            return dlg.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            string url = avatar_url.Text.Trim();

            if (string.IsNullOrWhiteSpace(url) || url == "Ссылка")
            {
                label3.Text = "Не правильная ссылка";
                label3.ForeColor = Color.FromArgb(180, 60, 60);
                label3.Visible = true;
                label3.BringToFront();
                return;
            }

            bool ok = await LoadAvatarBool(AvatarPic, url);
            if (!ok)
            {
                label3.Text = "Не правильная ссылка";
                label3.ForeColor = Color.FromArgb(180, 60, 60);
                label3.Visible = true;
                label3.BringToFront();
                return;
            }

            AppData.CurrentUser.AvatarUrl = url;
            label3.Text = "Аватар обновлён";
            label3.ForeColor = Color.FromArgb(80, 150, 80);
            label3.Visible = true;
            label3.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string oldPass = Oldpassword.Text.Trim();
            string newPass = Newpassword.Text.Trim();

            if (isPlaceholderActiveOld || isPlaceholderActiveNew ||
                string.IsNullOrWhiteSpace(oldPass) || string.IsNullOrWhiteSpace(newPass) ||
                oldPass == "Пароль" || newPass == "Новый пароль")
            {
                label7.Text = "Заполните все поля";
                label7.ForeColor = Color.FromArgb(180, 60, 60);
                label7.Visible = true;
                label7.BringToFront();
                return;
            }

            if (oldPass != AppData.CurrentUser.Password)
            {
                label7.Text = "Не правильный пароль";
                label7.ForeColor = Color.FromArgb(180, 60, 60);
                label7.Visible = true;
                label7.BringToFront();
                return;
            }

            AppData.CurrentUser.Password = newPass;

            Oldpassword.UseSystemPasswordChar = false;
            Oldpassword.Text = "Пароль";
            Oldpassword.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActiveOld = true;

            Newpassword.UseSystemPasswordChar = false;
            Newpassword.Text = "Новый пароль";
            Newpassword.ForeColor = Color.FromArgb(181, 171, 162);
            isPlaceholderActiveNew = true;

            label7.Text = "Пароль сменен";
            label7.ForeColor = Color.FromArgb(80, 150, 80);
            label7.Visible = true;
            label7.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/AfaAe/Curs-Bee",
                UseShellExecute = true
            });
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (AppData.CurrentUser.RoleName == "Преподаватель")
                new ProfCabinet().Show();
            else
                new StudentCabinet().Show();

            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f is ProfCabinet || f is StudentCabinet) f.Close();
        }

        private void avatar_url_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActive1) return;
            if (avatar_url.Text == "Ссылка")
            {
                avatar_url.Text = string.Empty;
                avatar_url.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActive1 = false;
            }
        }

        private void avatar_url_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(avatar_url.Text))
            {
                avatar_url.Text = "Ссылка";
                avatar_url.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActive1 = true;
            }
        }

        private void Oldpassword_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActiveOld) return;
            if (Oldpassword.Text == "Пароль")
            {
                Oldpassword.UseSystemPasswordChar = true;
                Oldpassword.Text = string.Empty;
                Oldpassword.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActiveOld = false;
            }
        }

        private void Oldpassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Oldpassword.Text))
            {
                Oldpassword.UseSystemPasswordChar = false;
                Oldpassword.Text = "Пароль";
                Oldpassword.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActiveOld = true;
            }
        }

        private void Newpassword_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActiveNew) return;
            if (Newpassword.Text == "Новый пароль")
            {
                Newpassword.UseSystemPasswordChar = true;
                Newpassword.Text = string.Empty;
                Newpassword.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActiveNew = false;
            }
        }

        private void Newpassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Newpassword.Text))
            {
                Newpassword.UseSystemPasswordChar = false;
                Newpassword.Text = "Новый пароль";
                Newpassword.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActiveNew = true;
            }
        }

        private async Task LoadAvatar(PictureBox box, string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            try
            {
                using var client = new HttpClient();
                byte[] data = await client.GetByteArrayAsync(url);

                using var ms = new MemoryStream(data);
                using var temp = Image.FromStream(ms);
                box.Image = new Bitmap(temp);
            }
            catch { }
        }

        private async Task<bool> LoadAvatarBool(PictureBox box, string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;

            try
            {
                using var client = new HttpClient();
                byte[] data = await client.GetByteArrayAsync(url);

                using var ms = new MemoryStream(data);
                using var temp = Image.FromStream(ms);
                box.Image = new Bitmap(temp);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void MakeCircle(PictureBox box)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, box.Width, box.Height);
            box.Region = new Region(path);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var u = AppData.CurrentUser;

            NameEditBox.Text = u.Name;
            LoginEditBox.Text = u.Login;
            EmailEditBox.Text = u.Email;
            InterestsBoxx.Text = u.Interests;

            panel6.Visible = true;
            panel6.BringToFront();

            NameEditBox.BringToFront();
            LoginEditBox.BringToFront();
            EmailEditBox.BringToFront();
            InterestsBoxx.BringToFront();

            label3.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel2.BringToFront();
            panel7.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel7.Visible = true;
            panel7.BringToFront();
            panel2.Visible = false;
        }

        private void SettingsWindow_Load(object sender, EventArgs e)
        {
            panel2.Visible = true;
            label7.Visible = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            label7.Text = "Отправилось письмо на почту со сбросом пароля";
            label7.ForeColor = Color.FromArgb(80, 150, 80);
            label7.Visible = true;
            label7.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Выход",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            AppData.Logout();

            var login = new LoginCreate();
            login.Show();
            this.Hide();
        }
    }
}