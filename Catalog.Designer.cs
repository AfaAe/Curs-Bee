namespace Curs_Bee
{
    partial class Catalog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label5 = new Label();
            Content = new Panel();
            AvatarPic = new PictureBox();
            Bellpic = new PictureBox();
            SearchPole = new Panel();
            textBox1 = new TextBox();
            pictureBox2 = new PictureBox();
            Iconpic = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            FilterPanel = new FlowLayoutPanel();
            CategoryPanel = new Panel();
            Triangle1 = new PictureBox();
            checkedListBox1 = new CheckedListBox();
            panel3 = new Panel();
            LvlPanel = new Panel();
            Triangle2 = new PictureBox();
            label4 = new Label();
            checkedListBox2 = new CheckedListBox();
            panel4 = new Panel();
            button1 = new Button();
            CoursesFlow = new FlowLayoutPanel();
            ClearFilter = new Label();
            NotificationPanel = new FlowLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AvatarPic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bellpic).BeginInit();
            SearchPole.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Iconpic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            FilterPanel.SuspendLayout();
            CategoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Triangle1).BeginInit();
            LvlPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Triangle2).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(50, 15, 3);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(Content);
            panel1.Controls.Add(AvatarPic);
            panel1.Controls.Add(Bellpic);
            panel1.Controls.Add(SearchPole);
            panel1.Controls.Add(Iconpic);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1703, 119);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Sylfaen", 20F);
            label5.ForeColor = Color.FromArgb(255, 251, 241);
            label5.Location = new Point(1564, 32);
            label5.Name = "label5";
            label5.Size = new Size(130, 52);
            label5.TabIndex = 5;
            label5.Text = "Войти";
            label5.Visible = false;
            label5.Click += label5_Click;
            // 
            // Content
            // 
            Content.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Content.AutoScroll = true;
            Content.Location = new Point(0, 115);
            Content.Name = "Content";
            Content.Size = new Size(1703, 914);
            Content.TabIndex = 1;
            // 
            // AvatarPic
            // 
            AvatarPic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AvatarPic.Location = new Point(1587, 18);
            AvatarPic.Name = "AvatarPic";
            AvatarPic.Size = new Size(83, 83);
            AvatarPic.SizeMode = PictureBoxSizeMode.Zoom;
            AvatarPic.TabIndex = 4;
            AvatarPic.TabStop = false;
            AvatarPic.Click += AvatarPic_Click;
            // 
            // Bellpic
            // 
            Bellpic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Bellpic.Image = Properties.Resources.Bell;
            Bellpic.Location = new Point(1468, 25);
            Bellpic.Name = "Bellpic";
            Bellpic.Size = new Size(83, 68);
            Bellpic.SizeMode = PictureBoxSizeMode.Zoom;
            Bellpic.TabIndex = 3;
            Bellpic.TabStop = false;
            Bellpic.Click += Bellpic_Click;
            // 
            // SearchPole
            // 
            SearchPole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SearchPole.BackColor = Color.FromArgb(255, 251, 241);
            SearchPole.Controls.Add(textBox1);
            SearchPole.Controls.Add(pictureBox2);
            SearchPole.Location = new Point(1019, 18);
            SearchPole.Name = "SearchPole";
            SearchPole.Size = new Size(402, 75);
            SearchPole.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(255, 251, 241);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Sylfaen", 23F);
            textBox1.ForeColor = Color.FromArgb(50, 15, 3);
            textBox1.Location = new Point(70, 7);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(329, 61);
            textBox1.TabIndex = 1;
            textBox1.TabStop = false;
            textBox1.Enter += textBox1_Enter;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox1.Leave += textBox1_Leave;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Search;
            pictureBox2.Location = new Point(12, 7);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(52, 58);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // Iconpic
            // 
            Iconpic.Image = Properties.Resources.CursBee_logoWithStroke;
            Iconpic.Location = new Point(3, 11);
            Iconpic.Name = "Iconpic";
            Iconpic.Size = new Size(109, 98);
            Iconpic.SizeMode = PictureBoxSizeMode.Zoom;
            Iconpic.TabIndex = 1;
            Iconpic.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sylfaen", 35F);
            label1.ForeColor = Color.FromArgb(255, 251, 241);
            label1.Location = new Point(118, 18);
            label1.Name = "label1";
            label1.Size = new Size(298, 91);
            label1.TabIndex = 0;
            label1.Text = "Curs Bee";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sylfaen", 30F);
            label2.ForeColor = Color.FromArgb(50, 15, 3);
            label2.Location = new Point(110, 153);
            label2.Name = "label2";
            label2.Size = new Size(205, 79);
            label2.TabIndex = 5;
            label2.Text = "Курсы";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Filter;
            pictureBox1.Location = new Point(31, 164);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(73, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Sylfaen", 25F);
            label3.ForeColor = Color.FromArgb(255, 251, 241);
            label3.Location = new Point(4, 7);
            label3.Name = "label3";
            label3.Size = new Size(278, 75);
            label3.TabIndex = 0;
            label3.Text = "Категории";
            label3.Click += CategoryPanel_Click;
            // 
            // FilterPanel
            // 
            FilterPanel.BackColor = Color.FromArgb(181, 171, 162);
            FilterPanel.Controls.Add(CategoryPanel);
            FilterPanel.Controls.Add(checkedListBox1);
            FilterPanel.Controls.Add(panel3);
            FilterPanel.Controls.Add(LvlPanel);
            FilterPanel.Controls.Add(checkedListBox2);
            FilterPanel.Controls.Add(panel4);
            FilterPanel.Location = new Point(5, 235);
            FilterPanel.Name = "FilterPanel";
            FilterPanel.Padding = new Padding(10);
            FilterPanel.Size = new Size(434, 734);
            FilterPanel.TabIndex = 7;
            FilterPanel.Visible = false;
            // 
            // CategoryPanel
            // 
            CategoryPanel.Controls.Add(Triangle1);
            CategoryPanel.Controls.Add(label3);
            CategoryPanel.Location = new Point(13, 13);
            CategoryPanel.Name = "CategoryPanel";
            CategoryPanel.Size = new Size(410, 92);
            CategoryPanel.TabIndex = 8;
            CategoryPanel.Click += CategoryPanel_Click;
            // 
            // Triangle1
            // 
            Triangle1.Image = Properties.Resources.Triangle;
            Triangle1.Location = new Point(363, 27);
            Triangle1.Name = "Triangle1";
            Triangle1.Size = new Size(44, 36);
            Triangle1.SizeMode = PictureBoxSizeMode.Zoom;
            Triangle1.TabIndex = 1;
            Triangle1.TabStop = false;
            Triangle1.Click += CategoryPanel_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.BackColor = Color.FromArgb(181, 171, 162);
            checkedListBox1.Font = new Font("Sylfaen", 15F);
            checkedListBox1.ForeColor = Color.FromArgb(255, 251, 241);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(13, 111);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(400, 224);
            checkedListBox1.TabIndex = 8;
            checkedListBox1.Visible = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(50, 15, 3);
            panel3.Location = new Point(13, 341);
            panel3.Name = "panel3";
            panel3.Size = new Size(416, 10);
            panel3.TabIndex = 10;
            // 
            // LvlPanel
            // 
            LvlPanel.Controls.Add(Triangle2);
            LvlPanel.Controls.Add(label4);
            LvlPanel.Location = new Point(13, 357);
            LvlPanel.Name = "LvlPanel";
            LvlPanel.Size = new Size(410, 92);
            LvlPanel.TabIndex = 9;
            LvlPanel.Click += LvlPanel_Click;
            // 
            // Triangle2
            // 
            Triangle2.Image = Properties.Resources.Triangle;
            Triangle2.Location = new Point(363, 27);
            Triangle2.Name = "Triangle2";
            Triangle2.Size = new Size(44, 36);
            Triangle2.SizeMode = PictureBoxSizeMode.Zoom;
            Triangle2.TabIndex = 2;
            Triangle2.TabStop = false;
            Triangle2.Click += LvlPanel_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Sylfaen", 25F);
            label4.ForeColor = Color.FromArgb(255, 251, 241);
            label4.Location = new Point(4, 10);
            label4.Name = "label4";
            label4.Size = new Size(278, 70);
            label4.TabIndex = 0;
            label4.Text = "Уровень";
            label4.Click += LvlPanel_Click;
            // 
            // checkedListBox2
            // 
            checkedListBox2.BackColor = Color.FromArgb(181, 171, 162);
            checkedListBox2.Font = new Font("Sylfaen", 15F);
            checkedListBox2.ForeColor = Color.FromArgb(255, 251, 241);
            checkedListBox2.FormattingEnabled = true;
            checkedListBox2.Location = new Point(13, 455);
            checkedListBox2.Name = "checkedListBox2";
            checkedListBox2.Size = new Size(400, 180);
            checkedListBox2.TabIndex = 9;
            checkedListBox2.Visible = false;
            // 
            // panel4
            // 
            panel4.Controls.Add(button1);
            panel4.Location = new Point(13, 641);
            panel4.Name = "panel4";
            panel4.Size = new Size(410, 81);
            panel4.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.BorderColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Sylfaen", 20F);
            button1.ForeColor = Color.FromArgb(255, 251, 241);
            button1.Location = new Point(62, 14);
            button1.Name = "button1";
            button1.Size = new Size(284, 64);
            button1.TabIndex = 10;
            button1.Text = "Применить";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // CoursesFlow
            // 
            CoursesFlow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CoursesFlow.AutoScroll = true;
            CoursesFlow.Location = new Point(5, 235);
            CoursesFlow.Name = "CoursesFlow";
            CoursesFlow.Padding = new Padding(120, 20, 100, 20);
            CoursesFlow.Size = new Size(1700, 967);
            CoursesFlow.TabIndex = 10;
            // 
            // ClearFilter
            // 
            ClearFilter.AutoSize = true;
            ClearFilter.Font = new Font("Sylfaen", 27F);
            ClearFilter.ForeColor = Color.FromArgb(50, 15, 3);
            ClearFilter.Location = new Point(321, 165);
            ClearFilter.Name = "ClearFilter";
            ClearFilter.Size = new Size(72, 70);
            ClearFilter.TabIndex = 8;
            ClearFilter.Text = "✕";
            ClearFilter.Visible = false;
            ClearFilter.Click += ClearFilter_Click;
            // 
            // NotificationPanel
            // 
            NotificationPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            NotificationPanel.AutoScroll = true;
            NotificationPanel.BackColor = Color.FromArgb(181, 171, 162);
            NotificationPanel.Location = new Point(1309, 118);
            NotificationPanel.Name = "NotificationPanel";
            NotificationPanel.Padding = new Padding(10);
            NotificationPanel.Size = new Size(396, 205);
            NotificationPanel.TabIndex = 9;
            NotificationPanel.Visible = false;
            // 
            // Catalog
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 251, 241);
            ClientSize = new Size(1708, 1201);
            Controls.Add(NotificationPanel);
            Controls.Add(ClearFilter);
            Controls.Add(FilterPanel);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(CoursesFlow);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Catalog";
            Text = "Curs Bee";
            WindowState = FormWindowState.Maximized;
            Load += Catalog_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AvatarPic).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bellpic).EndInit();
            SearchPole.ResumeLayout(false);
            SearchPole.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Iconpic).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            FilterPanel.ResumeLayout(false);
            CategoryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Triangle1).EndInit();
            LvlPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Triangle2).EndInit();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox Iconpic;
        private Panel SearchPole;
        private PictureBox pictureBox2;
        private TextBox textBox1;
        private PictureBox Bellpic;
        private PictureBox AvatarPic;
        private Panel Content;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private FlowLayoutPanel FilterPanel;
        private CheckedListBox checkedListBox1;
        private CheckedListBox checkedListBox2;
        private Button button1;
        private Panel CategoryPanel;
        private Panel panel4;
        private Panel LvlPanel;
        private Label label4;
        private Label ClearFilter;
        private Panel panel3;
        private PictureBox Triangle1;
        private PictureBox Triangle2;
        private FlowLayoutPanel NotificationPanel;
        private FlowLayoutPanel CoursesFlow;
        private Label label5;
    }
}
