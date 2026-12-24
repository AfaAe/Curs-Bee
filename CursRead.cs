using Curs_Bee;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class CursRead : Form
    {
        private CourseCard currentCourse;
        private Lesson selectedLesson;

        public CursRead() : this(null)
        {
        }

        public CursRead(CourseCard course)
        {
            InitializeComponent();
            currentCourse = course;
            MakeInterfaceRight();
            LoadCourseInfo();
            ReloadPanel();
        }

        private void MakeInterfaceRight()
        {
            PanelFlow.FlowDirection = FlowDirection.TopDown;
            PanelFlow.WrapContents = false;
            PanelFlow.AutoScroll = true;
            this.ActiveControl = null;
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

        private void MakeCircle(PictureBox box)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, box.Width, box.Height);
            box.Region = new Region(path);
        }

        private void LoadCourseInfo()
        {
            if (currentCourse == null) return;

            label2.Text = currentCourse.Title;
            label1.Text = currentCourse.CategoryTitle;
            label3.Text = currentCourse.Complexity.ToString();
            label6.Text = currentCourse.Rating % 1 == 0
                ? $"{currentCourse.Rating:0}"
                : $"{currentCourse.Rating:0.0}";
            label4.Text = currentCourse.AuthorName;
            label7.Text = currentCourse.Description;

            _ = LoadCover(pictureBox1, currentCourse.CoverUrl);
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

        private void ReloadPanel()
        {
            PanelFlow.Controls.Clear();
            PanelFlow.SuspendLayout();

            if (currentCourse?.Lessons != null && currentCourse.Lessons.Count > 0)
            {
                foreach (var module in currentCourse.Lessons.OrderBy(m => m.Num))
                    PanelFlow.Controls.Add(CreateModuleBlock(module));
            }
            else
            {
                var empty = new Label
                {
                    Text = "В курсе пока нет модулей",
                    AutoSize = true,
                    Location = new Point(20, 20),
                    Font = new Font("Sylfaen", 14),
                    ForeColor = Color.FromArgb(150, 130, 120)
                };
                PanelFlow.Controls.Add(empty);
            }

            PanelFlow.Controls.Add(new Panel
            {
                Width = GetPanelWidth(),
                Height = 6,
                Margin = new Padding(0, 15, 0, 15),
                BackColor = Color.FromArgb(50, 15, 3)
            });

            if (selectedLesson != null)
            {
                PanelFlow.Controls.Add(CreateLessonTextBlock());
            }

            PanelFlow.Controls.Add(CreateReviewsBlock());

            if (currentCourse != null)
            {
                var approved = AppData.GetApprovedReviewsForCourse(currentCourse.Title);
                foreach (var r in approved)
                {
                    PanelFlow.Controls.Add(CreateApprovedReviewRow(r));
                    PanelFlow.Controls.Add(CreateSeparator());
                }
            }

            PanelFlow.ResumeLayout(true);
            PanelFlow.PerformLayout();
            PanelFlow.Refresh();
        }

        private int GetPanelWidth()
        {
            int w = PanelFlow.ClientSize.Width;
            if (w < 400) w = this.ClientSize.Width;
            return Math.Max(200, w - 40);
        }

        private Panel CreateModuleBlock(Module module)
        {
            int blockW = GetPanelWidth();

            int lessonsCount = module.Lessons?.Count ?? 0;
            int height = 60 + lessonsCount * 40 + 10;

            var block = new Panel
            {
                Width = blockW,
                Height = height,
                Margin = new Padding(0, 10, 0, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var bullet = new Panel
            {
                Width = 16,
                Height = 16,
                Location = new Point(20, 16),
                BackColor = Color.FromArgb(255, 251, 241)
            };
            bullet.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(50, 15, 3), 2);
                e.Graphics.DrawEllipse(pen, 1, 1, 12, 12);
            };

            var title = new Label
            {
                Text = module.Title,
                AutoSize = true,
                Location = new Point(42, 12),
                Font = new Font("Sylfaen", 18),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            block.Controls.Add(bullet);
            block.Controls.Add(title);

            int y = 60;
            if (module.Lessons != null)
            {
                foreach (var lesson in module.Lessons.OrderBy(l => l.Num))
                {
                    var lessonLabel = new Label
                    {
                        Text = $"{lesson.Num}. {lesson.Title}",
                        AutoSize = true,
                        Location = new Point(60, y),
                        Font = new Font("Sylfaen", 14),
                        ForeColor = Color.FromArgb(50, 15, 3),
                        Cursor = Cursors.Hand
                    };

                    if (AppData.IsAuthorized &&
                        AppData.CurrentUser.RoleName == "Студент" &&
                        AppData.IsLessonCompleted(AppData.CurrentUser.Id, lesson.Id))
                    {
                        lessonLabel.Font = new Font("Sylfaen", 14, FontStyle.Strikeout);
                        lessonLabel.ForeColor = Color.FromArgb(150, 130, 120);
                    }

                    var capturedLesson = lesson;
                    lessonLabel.Click += (s, e) =>
                    {
                        selectedLesson = capturedLesson;

                        if (AppData.IsAuthorized && AppData.CurrentUser.RoleName == "Студент")
                        {
                            bool already = AppData.StudentCourses.Any(sc =>
                                sc.StudentId == AppData.CurrentUser.Id &&
                                sc.Title == currentCourse.Title);

                            if (!already)
                            {
                                AppData.StudentCourses.Add(new StudentCourse
                                {
                                    Id = AppData.StudentCourses.Count > 0
                                        ? AppData.StudentCourses.Max(c => c.Id) + 1
                                        : 1,
                                    StudentId = AppData.CurrentUser.Id,
                                    Title = currentCourse.Title,
                                    CategoryTitle = currentCourse.CategoryTitle,
                                    Complexity = currentCourse.Complexity,
                                    CoverUrl = currentCourse.CoverUrl,
                                    ProgressPercent = 0,
                                    StatusTitle = "Не начат"
                                });
                            }

                            AppData.MarkLessonCompleted(AppData.CurrentUser.Id, capturedLesson.Id);
                            UpdateStudentProgress();
                        }

                        ReloadPanel();
                    };

                    block.Controls.Add(lessonLabel);
                    y += 40;
                }
            }

            var sep = new Panel
            {
                Width = blockW,
                Height = 2,
                Location = new Point(0, height - 2),
                BackColor = Color.FromArgb(50, 15, 3)
            };
            block.Controls.Add(sep);

            return block;
        }

        private Panel CreateLessonTextBlock()
        {
            int blockW = GetPanelWidth();

            var block = new Panel
            {
                Width = blockW,
                Height = 180,
                Margin = new Padding(0, 10, 0, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var title = new Label
            {
                Text = $"{selectedLesson.Num}. {selectedLesson.Title}",
                AutoSize = true,
                Location = new Point(20, 10),
                Font = new Font("Sylfaen", 18),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            string body = string.IsNullOrWhiteSpace(selectedLesson.TextContent)
                ? "Пока текста нет"
                : selectedLesson.TextContent;

            var text = new Label
            {
                Text = body,
                AutoSize = false,
                Width = blockW - 40,
                Height = 90,
                Location = new Point(20, 55),
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            block.Controls.Add(title);
            block.Controls.Add(text);

            var sep = new Panel
            {
                Width = blockW,
                Height = 2,
                Location = new Point(0, 168),
                BackColor = Color.FromArgb(50, 15, 3)
            };
            block.Controls.Add(sep);

            return block;
        }

        private void UpdateStudentProgress()
        {
            if (currentCourse == null || !AppData.IsAuthorized) return;

            int total = currentCourse.Lessons?.Sum(m => m.Lessons?.Count ?? 0) ?? 0;
            if (total == 0) return;

            int completed = currentCourse.Lessons
                .SelectMany(m => m.Lessons ?? new List<Lesson>())
                .Count(l => AppData.IsLessonCompleted(AppData.CurrentUser.Id, l.Id));

            double percent = (double)completed / total * 100.0;

            var sc = AppData.GetMyCourses()
                .FirstOrDefault(c => c.Title == currentCourse.Title);

            if (sc != null)
            {
                sc.ProgressPercent = percent;
                sc.StatusTitle = percent >= 100 ? "Завершён" : percent > 0 ? "В процессе" : "Не начат";
            }
        }

        private Panel CreateReviewsBlock()
        {
            int blockW = GetPanelWidth();

            var block = new Panel
            {
                Width = blockW,
                Height = 200,
                Margin = new Padding(0, 20, 0, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var header = new Label
            {
                Text = "Отзывы",
                AutoSize = true,
                Location = new Point(20, 10),
                Font = new Font("Sylfaen", 18),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var input = new TextBox
            {
                Multiline = true,
                Width = Math.Max(150, blockW - 350),
                Height = 80,
                Location = new Point(20, 45),
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var markLabel = new Label
            {
                Text = "Оценка:",
                AutoSize = true,
                Location = new Point(input.Right, 45),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var markBox = new ComboBox
            {
                Width = 60,
                Location = new Point(input.Right + 100, 42),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };
            for (int i = 1; i <= 5; i++)
                markBox.Items.Add(i.ToString());
            markBox.SelectedIndex = 4;

            var publish = new Button
            {
                Text = "Опубликовать",
                Width = 180,
                Height = 40,
                Location = new Point(input.Right + 15, 85),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(50, 15, 3),
                ForeColor = Color.FromArgb(255, 251, 241),
                Font = new Font("Sylfaen", 12),
                Cursor = Cursors.Hand
            };
            publish.FlatAppearance.BorderSize = 0;
            Round(publish, 15);

            publish.Click += (s, e) =>
            {
                if (!AppData.IsAuthorized)
                {
                    MessageBox.Show("Войдите, чтобы оставить отзыв");
                    return;
                }

                string text = input.Text.Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    MessageBox.Show("Введите текст отзыва");
                    return;
                }

                int mark = int.TryParse(markBox.SelectedItem?.ToString(), out var m) ? m : 5;

                AppData.Reviews.Add(new Review
                {
                    Id = AppData.Reviews.Count > 0 ? AppData.Reviews.Max(r => r.Id) + 1 : 1,
                    StudentId = AppData.CurrentUser.Id,
                    CourseTitle = currentCourse.Title,
                    StudentName = AppData.CurrentUser.Name,
                    Mark = mark,
                    Text = text,
                    Date = DateTime.Now,
                    StatusTitle = "На модерации"
                });

                input.Text = string.Empty;
                MessageBox.Show("Отзыв отправлен на модерацию");
            };

            block.Controls.Add(header);
            block.Controls.Add(input);
            block.Controls.Add(markLabel);
            block.Controls.Add(markBox);
            block.Controls.Add(publish);

            return block;
        }

        private Panel CreateApprovedReviewRow(Review r)
        {
            int rowW = GetPanelWidth() + 50;

            var row = new Panel
            {
                Width = rowW,
                Height = 200,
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
                Text = $"Оценка: {r.Mark}/5",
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
                Height = 60,
                Location = new Point(105, 80),
                Font = new Font("Sylfaen", 13),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var date = new Label
            {
                Text = r.Date.ToString("dd.MM.yyyy"),
                AutoSize = true,
                Location = new Point(105, 141),
                Font = new Font("Sylfaen", 11),
                ForeColor = Color.FromArgb(150, 130, 120)
            };

            row.Controls.Add(avatar);
            row.Controls.Add(loginLabel);
            row.Controls.Add(mark);
            row.Controls.Add(text);
            row.Controls.Add(date);

            return row;
        }

        private Panel CreateSeparator()
        {
            return new Panel
            {
                Width = GetPanelWidth(),
                Height = 2,
                BackColor = Color.FromArgb(181, 171, 162),
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        private void CursRead_Load(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
            new Catalog().Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f is Catalog || f is StudentCabinet || f is CursRead || f is AdminPanel || f is ProfCabinet) f.Close();
        }

        private void CursRead_Load_1(object sender, EventArgs e)
        {
            ReloadPanel();

            bool isAdmin = AppData.IsAuthorized &&
                           AppData.CurrentUser.RoleName == "Администратор";

            button1.Visible = isAdmin;
            button2.Visible = isAdmin;
        }

        private void AdminApprove_Click(object sender, EventArgs e)
        {
            if (currentCourse == null) return;

            currentCourse.StatusTitle = "Одобрен";
            MessageBox.Show("Курс одобрен");
            var catalog = new AdminPanel();
            catalog.Show();
            this.Hide();
        }

        private void AdminDelete_Click(object sender, EventArgs e)
        {
            if (currentCourse == null) return;

            if (MessageBox.Show("Удалить курс?", "Удаление",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            AppData.Catalog.Remove(currentCourse);

            var catalog = new AdminPanel();
            catalog.Show();
            this.Hide();
        }
    }
}