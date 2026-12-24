using Curs_Bee;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class CursRedact : Form
    {
        private CourseCard currentCourse;
        private Lesson selectedLesson;

        private bool isEditMode;

        public CursRedact() : this(null)
        {
        }

        public CursRedact(CourseCard course)
        {
            InitializeComponent();
            currentCourse = course;
            isEditMode = course != null;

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

        private void LoadCourseInfo()
        {
            if (currentCourse != null)
            {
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
            else
            {
                label2.Text = "Новый курс";
                label1.Text = AppData.Categories.FirstOrDefault() ?? "Программирование";
                label3.Text = "1";
                label6.Text = "0";
                label4.Text = AppData.CurrentUser?.Name ?? "Автор";
                label7.Text = "Описание курса";
            }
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

        private async Task<bool> TryLoadCover(PictureBox box, string url)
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

        private void ReloadPanel()
        {
            PanelFlow.Controls.Clear();
            PanelFlow.SuspendLayout();

            PanelFlow.Controls.Add(CreateSaveBlock());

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

            PanelFlow.Controls.Add(CreateAddModuleBlock());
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

        private Panel CreateSaveBlock()
        {
            int blockW = GetPanelWidth();

            var block = new Panel
            {
                Width = blockW,
                Height = 330,
                Margin = new Padding(0, 10, 0, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var titleLabel = new Label
            {
                Text = "Название курса:",
                AutoSize = true,
                Location = new Point(20, 15),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var titleBox = new TextBox
            {
                Text = currentCourse?.Title ?? "",
                Width = blockW - 40,
                Location = new Point(20, 40),
                Font = new Font("Sylfaen", 14),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var descLabel = new Label
            {
                Text = "Описание курса:",
                AutoSize = true,
                Location = new Point(20, 75),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var descBox = new TextBox
            {
                Multiline = true,
                Text = currentCourse?.Description ?? "",
                Width = blockW - 40,
                Height = 55,
                Location = new Point(20, 100),
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var coverLabel = new Label
            {
                Text = "Ссылка на обложку:",
                AutoSize = true,
                Location = new Point(20, 165),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var coverBox = new TextBox
            {
                Text = currentCourse?.CoverUrl ?? "",
                Width = blockW - 40,
                Location = new Point(20, 190),
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var catLabel = new Label
            {
                Text = "Категория:",
                AutoSize = true,
                Location = new Point(20, 225),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var catBox = new ComboBox
            {
                Width = 250,
                Location = new Point(20, 250),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            catBox.Items.Clear();
            foreach (var cat in AppData.Categories)
                catBox.Items.Add(cat);

            string currentCat = currentCourse?.CategoryTitle ?? label1.Text;
            if (catBox.Items.Contains(currentCat))
                catBox.SelectedItem = currentCat;
            else if (catBox.Items.Count > 0)
                catBox.SelectedIndex = 0;

            var levelLabel = new Label
            {
                Text = "Уровень:",
                AutoSize = true,
                Location = new Point(300, 225),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var levelBox = new ComboBox
            {
                Width = 100,
                Location = new Point(300, 250),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            levelBox.Items.Clear();
            for (int i = 1; i <= 5; i++)
                levelBox.Items.Add(i.ToString());

            string currentLevel = currentCourse?.Complexity.ToString() ?? label3.Text;
            if (levelBox.Items.Contains(currentLevel))
                levelBox.SelectedItem = currentLevel;
            else
                levelBox.SelectedIndex = 0;

            var save = new Button
            {
                Text = isEditMode ? "Сохранить изменения" : "Создать курс",
                Width = 220,
                Height = 40,
                Location = new Point(20, 285),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 150, 80),
                ForeColor = Color.FromArgb(255, 251, 241),
                Font = new Font("Sylfaen", 12),
                Cursor = Cursors.Hand
            };
            save.FlatAppearance.BorderSize = 0;
            save.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 160, 90);
            save.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 140, 70);
            Round(save, 15);

            save.Click += async (s, e) =>
            {
                string newTitle = titleBox.Text.Trim();
                string newDesc = descBox.Text.Trim();
                string newCover = coverBox.Text.Trim();
                string newCat = catBox.SelectedItem?.ToString() ?? "";
                int newLevel = int.TryParse(levelBox.SelectedItem?.ToString(), out var lv) ? lv : 1;

                if (string.IsNullOrWhiteSpace(newTitle))
                {
                    MessageBox.Show("Введите название курса");
                    return;
                }

                bool duplicate = AppData.Catalog.Any(c =>
                    c.Title.Equals(newTitle, StringComparison.OrdinalIgnoreCase) &&
                    (currentCourse == null || c.Id != currentCourse.Id));

                if (duplicate)
                {
                    MessageBox.Show("Курс с таким названием уже существует");
                    return;
                }

                bool coverUpdated = false;
                if (!string.IsNullOrWhiteSpace(newCover))
                {
                    coverUpdated = await TryLoadCover(pictureBox1, newCover);
                }

                if (currentCourse == null)
                {
                    currentCourse = new CourseCard
                    {
                        Id = AppData.Catalog.Count > 0
                            ? AppData.Catalog.Max(c => c.Id) + 1
                            : 1,
                        Title = newTitle,
                        CategoryTitle = newCat,
                        Complexity = newLevel,
                        Rating = 0,
                        AuthorName = AppData.CurrentUser?.Name ?? "Автор",
                        Description = newDesc,
                        CoverUrl = coverUpdated ? newCover : "",
                        StatusTitle = "На модерации",
                        Lessons = new List<Module>()
                    };

                    AppData.Catalog.Add(currentCourse);

                    if (AppData.CurrentUser != null &&
                        AppData.CurrentUser.RoleName == "Преподаватель")
                    {
                        AppData.TeacherCourses.Add(new TeacherCourse
                        {
                            Id = AppData.TeacherCourses.Count > 0
                                ? AppData.TeacherCourses.Max(c => c.Id) + 1
                                : 1,
                            ProfId = AppData.CurrentUser.Id,
                            Title = currentCourse.Title,
                            CategoryTitle = currentCourse.CategoryTitle,
                            Complexity = currentCourse.Complexity,
                            CoverUrl = currentCourse.CoverUrl,
                            StudentsCount = 0
                        });
                    }

                    isEditMode = true;
                    MessageBox.Show(coverUpdated || string.IsNullOrWhiteSpace(newCover)
                        ? "Курс создан"
                        : "Курс создан (обложка не обновлена: недействительная ссылка)");
                }
                else
                {
                    var tc = AppData.TeacherCourses.FirstOrDefault(t =>
                        t.ProfId == AppData.CurrentUser.Id &&
                        t.Title == currentCourse.Title);

                    currentCourse.Title = newTitle;
                    currentCourse.Description = newDesc;
                    currentCourse.CategoryTitle = newCat;
                    currentCourse.Complexity = newLevel;

                    if (coverUpdated)
                    {
                        currentCourse.CoverUrl = newCover;
                    }

                    if (tc != null)
                    {
                        tc.Title = newTitle;
                        tc.CategoryTitle = newCat;
                        tc.Complexity = newLevel;

                        if (coverUpdated)
                            tc.CoverUrl = newCover;
                    }

                    MessageBox.Show(coverUpdated || string.IsNullOrWhiteSpace(newCover)
                        ? "Изменения сохранены"
                        : "Изменения сохранены (обложка не обновлена: недействительная ссылка)");
                }

                label2.Text = currentCourse.Title;
                label7.Text = currentCourse.Description;
                label1.Text = currentCourse.CategoryTitle;
                label3.Text = currentCourse.Complexity.ToString();

                ReloadPanel();
            };

            block.Controls.Add(titleLabel);
            block.Controls.Add(titleBox);
            block.Controls.Add(descLabel);
            block.Controls.Add(descBox);
            block.Controls.Add(coverLabel);
            block.Controls.Add(coverBox);
            block.Controls.Add(catLabel);
            block.Controls.Add(catBox);
            block.Controls.Add(levelLabel);
            block.Controls.Add(levelBox);
            block.Controls.Add(save);

            return block;
        }


        private Panel CreateModuleBlock(Module module)
        {
            int blockW = GetPanelWidth();

            int lessonsCount = module.Lessons?.Count ?? 0;
            int height = 60 + lessonsCount * 40 + 50;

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

                    var capturedLesson = lesson;
                    lessonLabel.Click += (s, e) =>
                    {
                        selectedLesson = capturedLesson;
                        ReloadPanel();
                    };

                    block.Controls.Add(lessonLabel);
                    y += 40;
                }
            }

            var addLesson = new Label
            {
                Text = "+ Добавить урок",
                AutoSize = true,
                Location = new Point(60, y),
                Font = new Font("Sylfaen", 12),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand
            };
            addLesson.Click += (s, e) =>
            {
                if (currentCourse == null)
                {
                    MessageBox.Show("Сначала сохраните курс");
                    return;
                }

                var newLesson = new Lesson
                {
                    Id = currentCourse.Lessons
                        .SelectMany(m => m.Lessons ?? new List<Lesson>())
                        .Select(l => l.Id)
                        .DefaultIfEmpty(0)
                        .Max() + 1,
                    Num = (module.Lessons?.Count ?? 0) + 1,
                    Title = "Новый урок",
                    TimeMinutes = 10,
                    TextContent = ""
                };

                module.Lessons ??= new List<Lesson>();
                module.Lessons.Add(newLesson);
                ReloadPanel();
            };

            block.Controls.Add(addLesson);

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

        private Panel CreateAddModuleBlock()
        {
            int blockW = GetPanelWidth();

            var block = new Panel
            {
                Width = blockW,
                Height = 50,
                Margin = new Padding(0, 5, 0, 5),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var addModule = new Label
            {
                Text = "+ Добавить модуль",
                AutoSize = true,
                Location = new Point(20, 15),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(150, 130, 120),
                Cursor = Cursors.Hand
            };

            addModule.Click += (s, e) =>
            {
                if (currentCourse == null)
                {
                    MessageBox.Show("Сначала сохраните курс");
                    return;
                }

                var newModule = new Module
                {
                    Id = (currentCourse.Lessons?.Select(m => m.Id).DefaultIfEmpty(0).Max() ?? 0) + 1,
                    Num = (currentCourse.Lessons?.Count ?? 0) + 1,
                    Title = $"Модуль {((currentCourse.Lessons?.Count ?? 0) + 1)}",
                    Lessons = new List<Lesson>()
                };

                currentCourse.Lessons ??= new List<Module>();
                currentCourse.Lessons.Add(newModule);
                ReloadPanel();
            };

            block.Controls.Add(addModule);
            return block;
        }

        private Panel CreateLessonTextBlock()
        {
            int blockW = GetPanelWidth();

            var block = new Panel
            {
                Width = blockW,
                Height = 220,
                Margin = new Padding(0, 10, 0, 10),
                BackColor = Color.FromArgb(255, 251, 241)
            };

            var titleLabel = new Label
            {
                Text = "Название урока:",
                AutoSize = true,
                Location = new Point(20, 10),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var titleBox = new TextBox
            {
                Text = selectedLesson.Title,
                Width = blockW - 40,
                Location = new Point(20, 35),
                Font = new Font("Sylfaen", 14),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var textLabel = new Label
            {
                Text = "Текст урока:",
                AutoSize = true,
                Location = new Point(20, 70),
                Font = new Font("Sylfaen", 14),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var textBox = new TextBox
            {
                Multiline = true,
                Text = selectedLesson.TextContent ?? "",
                Width = blockW - 40,
                Height = 70,
                Location = new Point(20, 95),
                Font = new Font("Sylfaen", 12),
                BackColor = Color.FromArgb(255, 251, 241),
                ForeColor = Color.FromArgb(50, 15, 3)
            };

            var save = new Button
            {
                Text = "Сохранить урок",
                Width = 180,
                Height = 36,
                Location = new Point(20, 175),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(50, 15, 3),
                ForeColor = Color.FromArgb(255, 251, 241),
                Font = new Font("Sylfaen", 12),
                Cursor = Cursors.Hand
            };
            save.FlatAppearance.BorderSize = 0;
            Round(save, 15);

            save.Click += (s, e) =>
            {
                selectedLesson.Title = titleBox.Text.Trim();
                selectedLesson.TextContent = textBox.Text.Trim();
                MessageBox.Show("Урок сохранён");
                ReloadPanel();
            };

            block.Controls.Add(titleLabel);
            block.Controls.Add(titleBox);
            block.Controls.Add(textLabel);
            block.Controls.Add(textBox);
            block.Controls.Add(save);

            var sep = new Panel
            {
                Width = blockW,
                Height = 2,
                Location = new Point(0, 208),
                BackColor = Color.FromArgb(50, 15, 3)
            };
            block.Controls.Add(sep);

            return block;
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
                if (f is ProfCabinet) f.Close();
        }

        private void CursRead_Load_1(object sender, EventArgs e)
        {
            ReloadPanel();
        }
    }
}