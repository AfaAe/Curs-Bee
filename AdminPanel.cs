using Curs_Bee;
using System.Drawing.Drawing2D;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class AdminPanel : Form
    {
        private bool isPlaceholderActive = true;

        public AdminPanel()
        {
            InitializeComponent();
            MakeInterfaceRight();
        }

        private void MakeInterfaceRight()
        {
            Round(SearchPole, 25);
            textBox1.Text = "Поиск";
            textBox1.ForeColor = Color.FromArgb(181, 171, 162);
            this.ActiveControl = null;

            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.UseVisualStyleBackColor = false;

            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.UseVisualStyleBackColor = false;

            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.UseVisualStyleBackColor = false;

            SetTab(1);
        }

        private void SetTab(int tab)
        {
            button1.ForeColor = Color.FromArgb(50, 15, 3);
            button1.BackColor = Color.FromArgb(181, 171, 162);
            button2.ForeColor = Color.FromArgb(50, 15, 3);
            button2.BackColor = Color.FromArgb(181, 171, 162);
            button3.ForeColor = Color.FromArgb(50, 15, 3);
            button3.BackColor = Color.FromArgb(181, 171, 162);

            if (tab == 1)
            {
                button1.ForeColor = Color.FromArgb(255, 251, 241);
                button1.BackColor = Color.FromArgb(50, 15, 3);
                label2.Text = "Курсы";
                ShowCourses();
            }
            else if (tab == 2)
            {
                button2.ForeColor = Color.FromArgb(255, 251, 241);
                button2.BackColor = Color.FromArgb(50, 15, 3);
                label2.Text = "Отзывы";
                ShowReviews();
            }
            else if (tab == 3)
            {
                button3.ForeColor = Color.FromArgb(255, 251, 241);
                button3.BackColor = Color.FromArgb(50, 15, 3);
                label2.Text = "Пользователи";
                ShowUsers();
            }
        }

        private void button1_Click(object sender, EventArgs e) => SetTab(1);
        private void button2_Click(object sender, EventArgs e) => SetTab(2);
        private void button3_Click(object sender, EventArgs e) => SetTab(3);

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

        private void MakeCircle(PictureBox box)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, box.Width, box.Height);
            box.Region = new Region(path);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (!isPlaceholderActive) return;
            if (textBox1.Text == "Поиск")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.FromArgb(50, 15, 3);
                isPlaceholderActive = false;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Поиск";
                textBox1.ForeColor = Color.FromArgb(181, 171, 162);
                isPlaceholderActive = true;
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                string query = textBox1.Text.Trim();

                if (string.IsNullOrWhiteSpace(query) || query == "Поиск")
                {
                    ShowCourses();
                    return;
                }

                var filtered = AppData.GetPendingCourses()
                    .Where(c => c.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                PanelFlow.Controls.Clear();
                PanelFlow.SuspendLayout();
                foreach (var c in filtered)
                    PanelFlow.Controls.Add(CreateCourseCard(c));
                PanelFlow.ResumeLayout();
            }
        }

        // Курсы
        private void ShowCourses()
        {
            PanelFlow.Controls.Clear();
            PanelFlow.SuspendLayout();

            foreach (var course in AppData.GetPendingCourses())
                PanelFlow.Controls.Add(CreateCourseCard(course));

            PanelFlow.ResumeLayout();
        }

        private Panel CreateCourseCard(CourseCard course)
        {
            int coverW = 320;
            int coverH = 426;
            int textBlockH = 30 + 24 + 24 + 24;

            var card = new Panel
            {
                Width = coverW,
                Height = coverH + textBlockH,
                Margin = new Padding(30),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var cover = new PictureBox
            {
                Width = coverW,
                Height = coverH,
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(230, 230, 230),
                Image = Properties.Resources.CursBee_logoWithStroke,
                Cursor = Cursors.Hand
            };
            _ = LoadCover(cover, course.CoverUrl);

            cover.Click += (s, e) =>
            {
                var form = new CursRead(course);
                form.Show();
                this.Hide();
            };

            var title = new Label
            {
                Text = course.Title,
                AutoSize = false,
                Width = coverW,
                Height = 30,
                Location = new Point(0, coverH + 6),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Sylfaen", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var category = new Label
            {
                Text = course.CategoryTitle,
                AutoSize = false,
                Width = coverW,
                Height = 24,
                Location = new Point(0, coverH + 38),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Sylfaen", 10),
                ForeColor = Color.FromArgb(120, 93, 84)
            };

            var rating = new Label
            {
                Text = course.Rating % 1 == 0
                    ? $"{course.Rating:0}"
                    : $"{course.Rating:0.0}",
                AutoSize = false,
                Width = coverW,
                Height = 24,
                Location = new Point(0, coverH + 64),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            card.Controls.Add(cover);
            card.Controls.Add(title);
            card.Controls.Add(category);
            card.Controls.Add(rating);
            return card;
        }

        private async Task LoadCover(PictureBox box, string url)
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

        // Отзывы
        private void ShowReviews()
        {
            PanelFlow.Controls.Clear();
            PanelFlow.SuspendLayout();

            var list = AppData.GetPendingReviews();

            if (list.Count == 0)
            {
                var empty = new Label
                {
                    Text = "Нет отзывов на модерации",
                    AutoSize = true,
                    Location = new Point(20, 20),
                    Font = new Font("Sylfaen", 14),
                    ForeColor = Color.FromArgb(150, 130, 120)
                };
                PanelFlow.Controls.Add(empty);
                PanelFlow.ResumeLayout();
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                PanelFlow.Controls.Add(CreateReviewRow(list[i]));
                if (i < list.Count - 1)
                    PanelFlow.Controls.Add(CreateSeparator());
            }

            PanelFlow.ResumeLayout();
        }

        private Panel CreateReviewRow(Review r)
        {
            int rowW = this.ClientSize.Width - 100;

            var row = new Panel
            {
                Width = rowW,
                Height = 230,
                BackColor = Color.FromArgb(255, 251, 241),
                Margin = new Padding(0, 10, 0, 10)
            };

            var avatar = new PictureBox
            {
                Width = 70,
                Height = 70,
                Location = new Point(20, 15),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(230, 230, 230)
            };
            MakeCircle(avatar);

            var author = AppData.Users.FirstOrDefault(u => u.Id == r.StudentId);
            if (author != null)
                _ = LoadCover(avatar, author.AvatarUrl);

            var loginLabel = new Label
            {
                Text = author != null ? author.Login : r.StudentName,
                AutoSize = true,
                Location = new Point(105, 15),
                Font = new Font("Sylfaen", 16),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var mark = new Label
            {
                Text = $"Оценка: {r.Mark}/10",
                AutoSize = true,
                Location = new Point(105, 55),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var text = new Label
            {
                Text = r.Text,
                AutoSize = false,
                Width = row.Width - 140,
                Height = 50,
                Location = new Point(105, 80),
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var date = new Label
            {
                Text = r.Date.ToString("dd.MM.yyyy"),
                AutoSize = true,
                Location = new Point(105, 130),
                Font = new Font("Sylfaen", 11),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var course = new Label
            {
                Text = $"{r.CourseTitle}  >",
                AutoSize = true,
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(180, 160, 150),
                Cursor = Cursors.Hand
            };
            course.Location = new Point(row.Width - course.PreferredWidth - 20, 10);
            course.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            var approve = new Button
            {
                Text = "Одобрить",
                Width = 115,
                Height = 34,
                Location = new Point(105, 160),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 150, 80),
                ForeColor = Color.FromArgb(255, 251, 241),
                Font = new Font("Sylfaen", 11),
                Cursor = Cursors.Hand
            };
            approve.FlatAppearance.BorderSize = 0;
            approve.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 160, 90);
            approve.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 140, 70);

            approve.Click += (s, e) =>
            {
                r.StatusTitle = "Одобрен";
                ShowReviews();
            };

            var delete = new Button
            {
                Text = "Удалить",
                Width = 110,
                Height = 34,
                Location = new Point(105 + approve.Width + 20, 160),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(150, 130, 120),
                ForeColor = Color.FromArgb(255, 251, 241),
                Font = new Font("Sylfaen", 11),
                Cursor = Cursors.Hand
            };
            delete.FlatAppearance.BorderSize = 0;
            delete.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 140, 130);
            delete.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 120, 110);

            delete.Click += (s, e) =>
            {
                if (MessageBox.Show("Удалить отзыв?", "Удаление",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AppData.Reviews.Remove(r);
                    ShowReviews();
                }
            };

            row.Controls.Add(avatar);
            row.Controls.Add(loginLabel);
            row.Controls.Add(mark);
            row.Controls.Add(text);
            row.Controls.Add(date);
            row.Controls.Add(course);
            row.Controls.Add(approve);
            row.Controls.Add(delete);

            return row;
        }

        private Panel CreateSeparator()
        {
            return new Panel
            {
                Width = this.ClientSize.Width - 100,
                Height = 2,
                BackColor = Color.FromArgb(181, 171, 162),
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        // Пользователи
        private void ShowUsers()
        {
            PanelFlow.Controls.Clear();
            PanelFlow.SuspendLayout();

            for (int i = 0; i < AppData.Users.Count; i++)
            {
                var user = AppData.Users[i];
                PanelFlow.Controls.Add(CreateUserRow(user));

                if (i < AppData.Users.Count - 1)
                    PanelFlow.Controls.Add(CreateUserSeparator());
            }

            PanelFlow.ResumeLayout();
        }

        private Panel CreateUserRow(User user)
        {
            int rowW = this.ClientSize.Width - 100;

            var row = new Panel
            {
                Width = rowW,
                Height = 120,
                Margin = new Padding(0, 5, 0, 5),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var avatar = new PictureBox
            {
                Width = 60,
                Height = 60,
                Location = new Point(20, 15),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(230, 230, 230)
            };
            MakeCircle(avatar);
            _ = LoadCover(avatar, user.AvatarUrl);

            var name = new Label
            {
                Text = user.Name,
                AutoSize = true,
                Location = new Point(100, 15),
                Font = new Font("Sylfaen", 16),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var login = new Label
            {
                Text = $"Логин: {user.Login}",
                AutoSize = true,
                Location = new Point(100, 56),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var email = new Label
            {
                Text = $"Почта: {user.Email}",
                AutoSize = true,
                Location = new Point(100, 79),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var role = new Label
            {
                Text = user.RoleName,
                AutoSize = true,
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var changeRole = new Label
            {
                Text = "Сменить роль",
                AutoSize = true,
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var delete = new Label
            {
                Text = "Удалить",
                AutoSize = true,
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            role.Location = new Point(row.Width - role.PreferredWidth - 20, 15);
            changeRole.Location = new Point(row.Width - changeRole.PreferredWidth - 20, 45);
            delete.Location = new Point(row.Width - delete.PreferredWidth - 20, 75);

            changeRole.Click += (s, e) =>
            {
                if (user.RoleName == "Студент")
                    user.RoleName = "Преподаватель";
                else if (user.RoleName == "Преподаватель")
                    user.RoleName = "Студент";

                ShowUsers();
            };

            delete.Click += (s, e) =>
            {
                if (user == AppData.CurrentUser)
                {
                    MessageBox.Show("Нельзя удалить самого себя");
                    return;
                }

                if (MessageBox.Show("Удалить пользователя?", "Удаление",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AppData.Users.Remove(user);
                    ShowUsers();
                }
            };

            row.Controls.Add(avatar);
            row.Controls.Add(name);
            row.Controls.Add(login);
            row.Controls.Add(email);
            row.Controls.Add(role);
            row.Controls.Add(changeRole);
            row.Controls.Add(delete);

            return row;
        }

        private Panel CreateUserSeparator()
        {
            return new Panel
            {
                Width = this.ClientSize.Width - 100,
                Height = 2,
                BackColor = Color.FromArgb(50, 15, 3),
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        private void label5_Click(object sender, EventArgs e)
        {
            var login = new LoginCreate();
            login.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            var login = new LoginCreate();
            login.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f is LoginCreate || f is StudentCabinet) f.Close();
        }

        private void AdminPanel_Load(object sender, EventArgs e)
        {
            SetTab(1);
        }
    }
}