using Curs_Bee;
using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Drawing2D;
using System.Net.Http;

namespace Curs_Bee
{
    public partial class Catalog : Form
    {
        private bool isPlaceholderActive = true;
        List<int> Lvls = new List<int> { 1, 2, 3, 4, 5 };

        private async void Catalog_Load(object sender, EventArgs e)
        {
            await LoadAvatar(AppData.CurrentUser.AvatarUrl);
            LoadCourses();
            LoadDataSettings();
            UpdateAuth();
        }

        public Catalog()
        {
            InitializeComponent();
            LoadDataSettings();
            MakeInterfaceRight();
        }

        private void MakeInterfaceRight()
        {
            Round(SearchPole, 25);
            textBox1.Text = "Поиск";
            textBox1.ForeColor = Color.FromArgb(181, 171, 162);
            this.ActiveControl = null;
            MakeCircle(AvatarPic);
            AvatarPic.Resize += (s, e) => MakeCircle(AvatarPic);
            DrawBorder(FilterPanel, Color.FromArgb(50, 15, 3), 10);
            Round(button1, 25);
            Triangle1.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
            Triangle2.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
            DrawBorder(NotificationPanel, Color.FromArgb(50, 15, 3), 10);
            NotificationPanel.HorizontalScroll.Enabled = false;
            NotificationPanel.HorizontalScroll.Visible = false;
            NotificationPanel.AutoScrollMinSize = new Size(0, 0);
            NotificationPanel.AutoScroll = true;
        }

        private void UpdateAuth()
        {
            bool authorized = AppData.IsAuthorized;

            label5.Visible = !authorized;
            AvatarPic.Visible = authorized;
            Bellpic.Visible = authorized;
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

        private async Task LoadAvatar(string url)
        {
            try
            {
                using var client = new HttpClient();
                byte[] data = await client.GetByteArrayAsync(url);

                using var ms = new MemoryStream(data);
                using var temp = Image.FromStream(ms);
                AvatarPic.Image = new Bitmap(temp);
            }
            catch
            {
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
            if (FilterPanel.Visible == false)
            {
                FilterPanel.Visible = true;
            }
            else
            {
                FilterPanel.Visible = false;
            }
        }

        private void Bellpic_Click(object sender, EventArgs e)
        {
            if (NotificationPanel.Visible == false)
            {
                LoadNotifications();
                NotificationPanel.Visible = true;
            }
            else
            {
                NotificationPanel.Visible = false;
            }
        }

        private void CategoryPanel_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.Visible == false)
            {
                checkedListBox1.Visible = true;
                Triangle1.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                Triangle1.Refresh();
            }
            else
            {
                checkedListBox1.Visible = false;
                Triangle1.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                Triangle1.Refresh();
            }
        }

        private void LvlPanel_Click(object sender, EventArgs e)
        {
            if (checkedListBox2.Visible == false)
            {
                checkedListBox2.Visible = true;
                Triangle2.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                Triangle2.Refresh();
            }
            else
            {
                checkedListBox2.Visible = false;
                Triangle2.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                Triangle2.Refresh();
            }
        }

        //Создание карточек курсов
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
                Image = Properties.Resources.CursBee_logoWithStroke
            };
            _ = LoadCover(cover, course.CoverUrl);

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
            catch
            {
            }
        }

        private void LoadCourses()
        {
            CoursesFlow.Controls.Clear();

            var courses = AppData.Catalog;

            CoursesFlow.SuspendLayout();
            foreach (var course in courses)
            {
                CoursesFlow.Controls.Add(CreateCourseCard(course));
            }
            CoursesFlow.ResumeLayout();
        }

        //Уведомления
        private void LoadNotifications()
        {
            NotificationPanel.Controls.Clear();

            var list = AppData.GetNotificationsForCurrentUser();

            if (list.Count == 0)
            {
                var empty = new Label
                {
                    Text = "Уведомлений нет",
                    AutoSize = false,
                    Width = NotificationPanel.ClientSize.Width - 20,
                    Height = 30,
                    Location = new Point(10, 10),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(120, 93, 84),
                    Font = new Font("Segoe UI", 11)
                };
                NotificationPanel.Controls.Add(empty);
                return;
            }

            int y = 10;
            for (int i = 0; i < list.Count; i++)
            {
                var n = list[i];

                var itemPanel = new Panel
                {
                    Width = NotificationPanel.ClientSize.Width - 20,
                    Height = 60,
                    Location = new Point(10, y),
                    BackColor = Color.FromArgb(255, 251, 241)
                };

                var lbl = new Label
                {
                    Text = n.Text,
                    AutoSize = false,
                    Width = itemPanel.Width - 10,
                    Height = 40,
                    Location = new Point(5, 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(50, 15, 3),
                    Font = new Font("Segoe UI", 10)
                };

                itemPanel.Controls.Add(lbl);
                NotificationPanel.Controls.Add(itemPanel);

                y += itemPanel.Height + 5;

                if (i < list.Count - 1)
                {
                    var sep = new Panel
                    {
                        Width = NotificationPanel.ClientSize.Width - 20,
                        Height = 10,
                        Location = new Point(10, y),
                        BackColor = Color.FromArgb(50, 15, 3)
                    };
                    NotificationPanel.Controls.Add(sep);
                    y += sep.Height + 5;
                }
            }
        }

        //Это чтоб данные перенесли в интерфейс
        private void LoadDataSettings()
        {
            checkedListBox1.Items.Clear();
            checkedListBox1.Items.AddRange(AppData.Categories.ToArray());

            checkedListBox2.Items.Clear();
            foreach (int level in Lvls)
            {
                checkedListBox2.Items.Add(level.ToString());
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            FilterPanel.Visible = false;
            ClearFilter.Visible = true;

            var cats = checkedListBox1.CheckedItems.Cast<string>().ToList();
            var lvls = checkedListBox2.CheckedItems.Cast<string>().Select(int.Parse).ToList();

            var filtered = AppData.GetCourses(
                textBox1.Text == "Поиск" ? null : textBox1.Text,
                cats,
                lvls);

            CoursesFlow.Controls.Clear();
            CoursesFlow.SuspendLayout();
            foreach (var c in filtered)
                CoursesFlow.Controls.Add(CreateCourseCard(c));
            CoursesFlow.ResumeLayout();
        }

        private void ClearFilter_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);

            for (int i = 0; i < checkedListBox2.Items.Count; i++)
                checkedListBox2.SetItemChecked(i, false);

            ClearFilter.Visible = false;
            LoadCourses();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                string query = textBox1.Text.Trim();

                if (string.IsNullOrWhiteSpace(query) || query == "Поиск")
                {
                    LoadCourses();
                    return;
                }

                var filtered = AppData.Catalog
                    .Where(c => c.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                CoursesFlow.Controls.Clear();
                CoursesFlow.SuspendLayout();
                foreach (var c in filtered)
                    CoursesFlow.Controls.Add(CreateCourseCard(c));
                CoursesFlow.ResumeLayout();
            }
        }

        private void label5_Click(object sender, EventArgs e)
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

        private void AvatarPic_Click(object sender, EventArgs e)
        {
            var user = AppData.CurrentUser;
            if (user.RoleName == "Преподаватель")
                new ProfCabinet().Show();
            else
                new StudentCabinet().Show();

            this.Hide();
        }
    }
}