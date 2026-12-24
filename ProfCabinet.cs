using Curs_Bee;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Drawing2D;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class ProfCabinet : Form
    {
        public ProfCabinet()
        {
            InitializeComponent();
            Round(SettingsBut, 25);
            Round(CreateCurs, 25);

            this.Resize += (s, e) => LayoutTabs();
            this.Shown += (s, e) => LayoutTabs();
            LayoutTabs();

            LoadUserInfo();

            StudentsButton.ForeColor = Color.FromArgb(181, 171, 162);
            StudentsButton.BackColor = Color.FromArgb(255, 251, 241);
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
                if (f is Catalog || f is SettingsWindow) f.Close();
        }

        private void CoursesButton_Click(object sender, EventArgs e)
        {
            StudentsButton.ForeColor = Color.FromArgb(181, 171, 162);
            StudentsButton.BackColor = Color.FromArgb(255, 251, 241);
            CoursesButton.ForeColor = Color.FromArgb(255, 251, 241);
            CoursesButton.BackColor = Color.FromArgb(181, 171, 162);

            ContentPanel.Controls.Clear();
            LoadTeacherCourses();
        }

        private void StudentsButton_Click(object sender, EventArgs e)
        {
            CoursesButton.ForeColor = Color.FromArgb(181, 171, 162);
            CoursesButton.BackColor = Color.FromArgb(255, 251, 241);
            StudentsButton.ForeColor = Color.FromArgb(255, 251, 241);
            StudentsButton.BackColor = Color.FromArgb(181, 171, 162);

            ContentPanel.Controls.Clear();
            LoadStudents();
        }

        private void LoadUserInfo()
        {
            var u = AppData.CurrentUser;

            ProfName.Text = u.Name;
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

            StudentsButton.Location = new Point(half, y);
            StudentsButton.Width = total - half;
        }

        private static void DrawBorder(Control control, Color color, float thickness)
        {
            control.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using var pen = new Pen(color, thickness);
                e.Graphics.DrawRectangle(pen,
                    thickness / 2f, thickness / 2f,
                    control.Width - thickness, control.Height - thickness);
            };
        }

        private void LoadTeacherCourses()
        {
            ContentPanel.Controls.Clear();
            ContentPanel.SuspendLayout();

            foreach (var c in AppData.GetMyTeacherCourses())
                ContentPanel.Controls.Add(CreateTeacherCourseRow(c));

            ContentPanel.ResumeLayout();
        }

        private Panel CreateTeacherCourseRow(TeacherCourse course)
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

            var edit = new Label
            {
                Text = "Изменить",
                AutoSize = true,
                Location = new Point(230, 185),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand
            };
            edit.Click += (s, e) =>
            {
                var fullCourse = AppData.Catalog.FirstOrDefault(c => c.Title == course.Title);

                if (fullCourse == null)
                {
                    MessageBox.Show("Курс не найден в каталоге");
                    return;
                }

                var form = new CursRedact(fullCourse);
                form.Show();
                this.Hide();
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
                var fullCourse = AppData.Catalog.FirstOrDefault(c => c.Title == course.Title);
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
                    AppData.TeacherCourses.Remove(course);
                    LoadTeacherCourses();
                }
            };

            row.Controls.Add(cover);
            row.Controls.Add(title);
            row.Controls.Add(category);
            row.Controls.Add(level);
            row.Controls.Add(edit);
            row.Controls.Add(go);
            row.Controls.Add(delete);

            return row;
        }


        private void LoadStudents()
        {
            ContentPanel.Controls.Clear();
            ContentPanel.SuspendLayout();

            foreach (var course in AppData.GetMyTeacherCourses())
            {
                var students = AppData.GetStudentsByCourse(course.Id);
                ContentPanel.Controls.Add(CreateCourseStudentsBlock(course, students));
            }

            ContentPanel.ResumeLayout();
        }

        private Panel CreateCourseStudentsBlock(TeacherCourse course, List<StudentProgress> students)
        {
            int blockW = this.ClientSize.Width - 100;

            int coverW = 190;
            int coverH = 280;

            int rowH = 72;
            int headerH = 35;
            int listH = Math.Max(1, students.Count) * rowH + 4;

            int titleH = 44;

            var block = new Panel
            {
                Width = blockW,
                Height = Math.Max(coverH + 6 + titleH + 15, headerH + listH + 25),
                Margin = new Padding(20, 15, 20, 15),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var cover = new PictureBox
            {
                Width = coverW,
                Height = coverH,
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(230, 230, 230),
                Image = Properties.Resources.CursBee_logoWithStroke
            };
            _ = LoadCover(cover, course.CoverUrl);

            var title = new Label
            {
                Text = course.Title,
                AutoSize = false,
                Width = coverW,
                Height = titleH,
                Location = new Point(0, coverH + 6),
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var count = new Label
            {
                Text = $"{students.Count} студ.",
                AutoSize = true,
                Location = new Point(coverW + 20, 0),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            var list = new Panel
            {
                Width = blockW - coverW - 40,
                Height = listH,
                Location = new Point(coverW + 20, headerH),
                BackColor = Color.FromArgb(255, 251, 241)
            };
            DrawBorder(list, Color.FromArgb(50, 15, 3), 2);

            int y = 0;
            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                bool isLast = i == students.Count - 1;

                var row = CreateStudentRow(s, list.Width, rowH, isLast);
                row.Location = new Point(0, y);
                list.Controls.Add(row);
                y += rowH;
            }

            block.Controls.Add(cover);
            block.Controls.Add(title);
            block.Controls.Add(count);
            block.Controls.Add(list);

            return block;
        }

        private Panel CreateStudentRow(StudentProgress s, int width, int height, bool isLast)
        {
            var row = new Panel
            {
                Width = width,
                Height = height,
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var avatar = new PictureBox
            {
                Width = 44,
                Height = 44,
                Location = new Point(8, (height - 44) / 2 - 1),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(230, 230, 230)
            };
            MakeCircle(avatar);
            _ = LoadAvatar(avatar, s.AvatarUrl);

            var name = new Label
            {
                Text = s.Name,
                AutoSize = false,
                Width = width - 62 - 160,
                Height = height - 2,
                Location = new Point(62, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var progress = new Label
            {
                Text = $"Пройдено: {s.ProgressPercent:0}%",
                AutoSize = false,
                Width = 150,
                Height = height - 2,
                Location = new Point(width - 150 - 12, 0),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            row.Controls.Add(avatar);
            row.Controls.Add(name);
            row.Controls.Add(progress);

            if (!isLast)
            {
                var sep = new Panel
                {
                    Width = width,
                    Height = 2,
                    Location = new Point(0, height - 2),
                    BackColor = Color.FromArgb(50, 15, 3)
                };
                row.Controls.Add(sep);
            }

            return row;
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

        private void ProfCabinet_Load(object sender, EventArgs e)
        {
            LoadTeacherCourses();
        }

        private void SettingsBut_Click(object sender, EventArgs e)
        {
            var login = new SettingsWindow();
            login.Show();
            this.Hide();
        }

        private void CreateCurs_Click(object sender, EventArgs e)
        {
            var login = new CursRedact();
            login.Show();
            this.Hide();
        }
    }
}