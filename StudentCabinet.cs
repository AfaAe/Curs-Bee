using Curs_Bee;
using System.Drawing.Drawing2D;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class StudentCabinet : Form
    {
        public StudentCabinet()
        {
            InitializeComponent();
            Round(SettingsBut, 25);
            this.Resize += (s, e) => LayoutTabs();
            this.Shown += (s, e) => LayoutTabs();
            LayoutTabs();
            LoadUserInfo();

            ReviewsButton.ForeColor = Color.FromArgb(181, 171, 162);
            ReviewsButton.BackColor = Color.FromArgb(255, 251, 241);
            CoursesButton.ForeColor = Color.FromArgb(255, 251, 241);
            CoursesButton.BackColor = Color.FromArgb(181, 171, 162);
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

        private void label2_Click(object sender, EventArgs e)
        {
            var catalog = new Catalog();
            catalog.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f is Catalog || f is SettingsWindow || f is CursRead) f.Close();
        }

        private void CoursesButton_Click(object sender, EventArgs e)
        {
            ReviewsButton.ForeColor = Color.FromArgb(181, 171, 162);
            ReviewsButton.BackColor = Color.FromArgb(255, 251, 241);
            CoursesButton.ForeColor = Color.FromArgb(255, 251, 241);
            CoursesButton.BackColor = Color.FromArgb(181, 171, 162);

            ContentPanel.Controls.Clear();
            LoadMyCourses();
        }

        private void ReviewsButton_Click(object sender, EventArgs e)
        {
            CoursesButton.ForeColor = Color.FromArgb(181, 171, 162);
            CoursesButton.BackColor = Color.FromArgb(255, 251, 241);
            ReviewsButton.ForeColor = Color.FromArgb(255, 251, 241);
            ReviewsButton.BackColor = Color.FromArgb(181, 171, 162);

            ContentPanel.Controls.Clear();
            LoadMyReviews();
        }

        private void LoadUserInfo()
        {
            var u = AppData.CurrentUser;

            StudName.Text = u.Name;
            login.Text = u.Login;
            email.Text = u.Email;
            Interests.Text = u.Interests;
            Group.Text = u.GroupName;

            MakeCircle(AvatarPic);
            _ = LoadAvatar(AvatarPic, u.AvatarUrl);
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

        private void MakeCircle(PictureBox box)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, box.Width, box.Height);
            box.Region = new Region(path);
        }

        private void LayoutTabs()
        {
            int total = this.ClientSize.Width;
            int half = total / 2;
            int y = CoursesButton.Top;

            CoursesButton.Location = new Point(0, y);
            CoursesButton.Width = half;

            ReviewsButton.Location = new Point(half, y);
            ReviewsButton.Width = total - half;
        }

        private void LoadMyCourses()
        {
            ContentPanel.Controls.Clear();
            ContentPanel.SuspendLayout();

            foreach (var c in AppData.GetMyCourses())
                ContentPanel.Controls.Add(CreateStudentCourseRow(c));

            ContentPanel.ResumeLayout();
        }

        private void LoadMyReviews()
        {
            ContentPanel.Controls.Clear();
            ContentPanel.SuspendLayout();

            var list = AppData.GetMyReviews();

            if (list.Count == 0)
            {
                var empty = new Label
                {
                    Text = "Отзывов нет",
                    AutoSize = true,
                    Location = new Point(20, 20),
                    Font = new Font("Sylfaen", 14),
                    ForeColor = Color.FromArgb(150, 130, 120)
                };
                ContentPanel.Controls.Add(empty);
                ContentPanel.ResumeLayout();
                return;
            }

            foreach (var r in list)
            {
                ContentPanel.Controls.Add(CreateReviewRow(r));
                ContentPanel.Controls.Add(CreateSeparator());
            }

            ContentPanel.ResumeLayout();
        }

        private Panel CreateStudentCourseRow(StudentCourse course)
        {
            int rowW = this.ClientSize.Width - 100;
            int rowH = 300;

            int coverW = 190;
            int coverH = 250;

            var row = new Panel
            {
                Width = rowW,
                Height = rowH,
                Margin = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var cover = new PictureBox
            {
                Width = coverW,
                Height = coverH,
                Location = new Point(20, 20),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(230, 230, 230),
                Image = Properties.Resources.CursBee_logoWithStroke
            };
            _ = LoadCover(cover, course.CoverUrl);

            var title = new Label
            {
                Text = course.Title,
                AutoSize = true,
                Location = new Point(230, 15),
                Font = new Font("Sylfaen", 20),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var category = new Label
            {
                Text = $"Категория: {course.CategoryTitle}",
                AutoSize = true,
                Location = new Point(230, 60),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var level = new Label
            {
                Text = $"Уровень: {course.Complexity}",
                AutoSize = true,
                Location = new Point(230, 90),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var progress = new Label
            {
                Text = $"Пройдено: {course.ProgressPercent:0}%",
                AutoSize = true,
                Location = new Point(230, 185),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var go = new Label
            {
                Text = "Перейти к курсу >",
                AutoSize = true,
                Location = new Point(230, 220),
                Font = new Font("Sylfaen", 18),
                ForeColor = Color.FromArgb(50, 15, 3),
                Cursor = Cursors.Hand
            };
            go.Click += (s, e) =>
            {
                var fullCourse = AppData.GetCourseById(course.Id);
                if (fullCourse == null)
                {
                    MessageBox.Show("Курс не найден");
                    return;
                }

                var form = new CursRead(fullCourse);
                form.Show();
                this.Hide();
            };

            var delete = new Label
            {
                Text = "Удалить",
                AutoSize = true,
                Font = new Font("Sylfaen", 16),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleRight
            };
            delete.Location = new Point(row.Width - delete.PreferredWidth - 20, 20);
            delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            delete.Click += (s, e) =>
            {
                if (MessageBox.Show("Уверены, что хотите удалить курс?", "Удаление",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AppData.StudentCourses.Remove(course);
                    LoadMyCourses();
                }
            };

            row.Controls.Add(cover);
            row.Controls.Add(title);
            row.Controls.Add(category);
            row.Controls.Add(level);
            row.Controls.Add(progress);
            row.Controls.Add(go);
            row.Controls.Add(delete);

            return row;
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

            var date = new Label
            {
                Text = r.Date.ToString("dd.MM.yyyy"),
                AutoSize = true,
                Location = new Point(20, 10),
                Font = new Font("Sylfaen", 16),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var mark = new Label
            {
                Text = $"Оценка: {r.Mark}/10",
                AutoSize = true,
                Location = new Point(20, 47),
                Font = new Font("Sylfaen", 14),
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
            course.Click += (s, e) =>
            {
                var fullCourse = AppData.Catalog.FirstOrDefault(c => c.Title == r.CourseTitle);
                if (fullCourse == null) return;

                var form = new CursRead(fullCourse);
                form.Show();
                this.Hide();
            };

            var text = new Label
            {
                Text = r.Text,
                AutoSize = false,
                Width = row.Width - 40,
                Height = 90,
                Location = new Point(20, 78),
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var delete = new Label
            {
                Text = "Удалить",
                AutoSize = true,
                Location = new Point(20, 185),
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand
            };
            delete.Click += (s, e) =>
            {
                if (MessageBox.Show("Удалить отзыв?", "Удаление",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AppData.Reviews.Remove(r);
                    LoadMyReviews();
                }
            };

            row.Controls.Add(date);
            row.Controls.Add(mark);
            row.Controls.Add(course);
            row.Controls.Add(text);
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

        private void StudentCabinet_Load(object sender, EventArgs e)
        {
            LoadMyCourses();
        }

        private void SettingsBut_Click(object sender, EventArgs e)
        {
            var settings = new SettingsWindow();
            settings.Show();
            this.Hide();
        }
    }
}