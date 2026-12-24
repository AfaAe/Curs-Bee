namespace Curs_Bee
{
    partial class StudentCabinet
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
            Iconpic = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            AvatarPic = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            Group = new Label();
            panel4 = new Panel();
            CoursesButton = new Button();
            ReviewsButton = new Button();
            CreateCurs = new Button();
            SettingsBut = new Button();
            Interests = new Label();
            role = new Label();
            email = new Label();
            login = new Label();
            StudName = new Label();
            panel3 = new Panel();
            ContentPanel = new FlowLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Iconpic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AvatarPic).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(50, 15, 3);
            panel1.Controls.Add(Iconpic);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1703, 119);
            panel1.TabIndex = 0;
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(42, 84);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1706, 0);
            flowLayoutPanel1.TabIndex = 3;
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
            // AvatarPic
            // 
            AvatarPic.Location = new Point(99, 72);
            AvatarPic.Name = "AvatarPic";
            AvatarPic.Size = new Size(230, 230);
            AvatarPic.SizeMode = PictureBoxSizeMode.Zoom;
            AvatarPic.TabIndex = 1;
            AvatarPic.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sylfaen", 35F);
            label2.ForeColor = Color.FromArgb(50, 15, 3);
            label2.Location = new Point(-3, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 91);
            label2.TabIndex = 2;
            label2.Text = "←";
            label2.Click += label2_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(Group);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(CoursesButton);
            panel2.Controls.Add(ReviewsButton);
            panel2.Controls.Add(CreateCurs);
            panel2.Controls.Add(SettingsBut);
            panel2.Controls.Add(Interests);
            panel2.Controls.Add(role);
            panel2.Controls.Add(email);
            panel2.Controls.Add(login);
            panel2.Controls.Add(StudName);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(AvatarPic);
            panel2.Location = new Point(2, 115);
            panel2.Name = "panel2";
            panel2.Size = new Size(1703, 523);
            panel2.TabIndex = 2;
            // 
            // Group
            // 
            Group.AutoSize = true;
            Group.Font = new Font("Sylfaen", 20F);
            Group.ForeColor = Color.FromArgb(181, 171, 162);
            Group.Location = new Point(385, 250);
            Group.Name = "Group";
            Group.Size = new Size(128, 52);
            Group.TabIndex = 12;
            Group.Text = "Group";
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top;
            panel4.BackColor = Color.FromArgb(181, 171, 162);
            panel4.Location = new Point(848, 467);
            panel4.Name = "panel4";
            panel4.Size = new Size(10, 50);
            panel4.TabIndex = 4;
            // 
            // CoursesButton
            // 
            CoursesButton.FlatAppearance.BorderSize = 0;
            CoursesButton.FlatStyle = FlatStyle.Flat;
            CoursesButton.Font = new Font("Sylfaen", 18F);
            CoursesButton.ForeColor = Color.FromArgb(181, 171, 162);
            CoursesButton.Location = new Point(0, 467);
            CoursesButton.Name = "CoursesButton";
            CoursesButton.Size = new Size(843, 57);
            CoursesButton.TabIndex = 10;
            CoursesButton.Text = "Мои курсы";
            CoursesButton.UseVisualStyleBackColor = false;
            CoursesButton.Click += CoursesButton_Click;
            // 
            // ReviewsButton
            // 
            ReviewsButton.FlatAppearance.BorderSize = 0;
            ReviewsButton.FlatStyle = FlatStyle.Flat;
            ReviewsButton.Font = new Font("Sylfaen", 18F);
            ReviewsButton.ForeColor = Color.FromArgb(181, 171, 162);
            ReviewsButton.Location = new Point(849, 467);
            ReviewsButton.Name = "ReviewsButton";
            ReviewsButton.Size = new Size(852, 57);
            ReviewsButton.TabIndex = 11;
            ReviewsButton.Text = "Отзывы";
            ReviewsButton.UseVisualStyleBackColor = false;
            ReviewsButton.Click += ReviewsButton_Click;
            // 
            // CreateCurs
            // 
            CreateCurs.BackColor = Color.FromArgb(50, 15, 3);
            CreateCurs.FlatAppearance.BorderSize = 0;
            CreateCurs.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            CreateCurs.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            CreateCurs.FlatStyle = FlatStyle.Flat;
            CreateCurs.Font = new Font("Sylfaen", 18F);
            CreateCurs.ForeColor = Color.FromArgb(255, 251, 241);
            CreateCurs.Location = new Point(57, 383);
            CreateCurs.Name = "CreateCurs";
            CreateCurs.Size = new Size(312, 70);
            CreateCurs.TabIndex = 9;
            CreateCurs.Text = "Создать курс";
            CreateCurs.UseVisualStyleBackColor = false;
            // 
            // SettingsBut
            // 
            SettingsBut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SettingsBut.BackColor = Color.FromArgb(50, 15, 3);
            SettingsBut.FlatAppearance.BorderSize = 0;
            SettingsBut.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            SettingsBut.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            SettingsBut.FlatStyle = FlatStyle.Flat;
            SettingsBut.Font = new Font("Sylfaen", 18F);
            SettingsBut.ForeColor = Color.FromArgb(255, 251, 241);
            SettingsBut.Location = new Point(1443, 21);
            SettingsBut.Name = "SettingsBut";
            SettingsBut.Size = new Size(224, 70);
            SettingsBut.TabIndex = 8;
            SettingsBut.Text = "Настройки";
            SettingsBut.UseVisualStyleBackColor = false;
            SettingsBut.Click += SettingsBut_Click;
            // 
            // Interests
            // 
            Interests.Font = new Font("Sylfaen", 10F);
            Interests.ForeColor = Color.FromArgb(50, 15, 3);
            Interests.Location = new Point(385, 302);
            Interests.Name = "Interests";
            Interests.Size = new Size(883, 162);
            Interests.TabIndex = 7;
            Interests.Text = "StudInterests";
            // 
            // role
            // 
            role.AutoSize = true;
            role.Font = new Font("Sylfaen", 20F);
            role.ForeColor = Color.FromArgb(50, 15, 3);
            role.Location = new Point(128, 315);
            role.Name = "role";
            role.Size = new Size(168, 52);
            role.TabIndex = 6;
            role.Text = "Студент";
            // 
            // email
            // 
            email.AutoSize = true;
            email.Font = new Font("Sylfaen", 20F);
            email.ForeColor = Color.FromArgb(181, 171, 162);
            email.Location = new Point(385, 203);
            email.Name = "email";
            email.Size = new Size(118, 52);
            email.TabIndex = 5;
            email.Text = "Email";
            // 
            // login
            // 
            login.AutoSize = true;
            login.Font = new Font("Sylfaen", 20F);
            login.ForeColor = Color.FromArgb(181, 171, 162);
            login.Location = new Point(385, 151);
            login.Name = "login";
            login.Size = new Size(106, 52);
            login.TabIndex = 4;
            login.Text = "login";
            // 
            // StudName
            // 
            StudName.AutoSize = true;
            StudName.Font = new Font("Sylfaen", 30F);
            StudName.ForeColor = Color.FromArgb(50, 15, 3);
            StudName.Location = new Point(375, 72);
            StudName.Name = "StudName";
            StudName.Size = new Size(182, 79);
            StudName.TabIndex = 3;
            StudName.Text = "Name";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(181, 171, 162);
            panel3.Location = new Point(2, 628);
            panel3.Name = "panel3";
            panel3.Size = new Size(1703, 10);
            panel3.TabIndex = 3;
            // 
            // ContentPanel
            // 
            ContentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ContentPanel.AutoScroll = true;
            ContentPanel.FlowDirection = FlowDirection.TopDown;
            ContentPanel.Location = new Point(-1, 638);
            ContentPanel.Name = "ContentPanel";
            ContentPanel.Padding = new Padding(20, 10, 20, 10);
            ContentPanel.Size = new Size(1706, 562);
            ContentPanel.TabIndex = 4;
            ContentPanel.WrapContents = false;
            // 
            // StudentCabinet
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 251, 241);
            ClientSize = new Size(1708, 1201);
            Controls.Add(ContentPanel);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "StudentCabinet";
            Text = "Curs Bee";
            WindowState = FormWindowState.Maximized;
            Load += StudentCabinet_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Iconpic).EndInit();
            ((System.ComponentModel.ISupportInitialize)AvatarPic).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox Iconpic;
        private PictureBox AvatarPic;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Label StudName;
        private Label role;
        private Label email;
        private Label login;
        private Button SettingsBut;
        private Label Interests;
        private Button ReviewsButton;
        private Button CoursesButton;
        private Button CreateCurs;
        private Panel panel3;
        private Panel panel4;
        private FlowLayoutPanel ContentPanel;
        private Label Group;
    }
}
