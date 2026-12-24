namespace Curs_Bee
{
    partial class AdminPanel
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
            label3 = new Label();
            Content = new Panel();
            SearchPole = new Panel();
            textBox1 = new TextBox();
            pictureBox2 = new PictureBox();
            Iconpic = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            PanelFlow = new FlowLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            button3 = new Button();
            panel1.SuspendLayout();
            SearchPole.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Iconpic).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(50, 15, 3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Content);
            panel1.Controls.Add(SearchPole);
            panel1.Controls.Add(Iconpic);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1703, 119);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Sylfaen", 25F);
            label3.ForeColor = Color.FromArgb(255, 251, 241);
            label3.Location = new Point(1509, 20);
            label3.Name = "label3";
            label3.Size = new Size(169, 66);
            label3.TabIndex = 11;
            label3.Text = "Выход";
            label3.Click += label3_Click;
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
            label1.Size = new Size(520, 91);
            label1.TabIndex = 0;
            label1.Text = "Curs Bee Admin";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sylfaen", 25F);
            label2.ForeColor = Color.FromArgb(50, 15, 3);
            label2.Location = new Point(12, 151);
            label2.Name = "label2";
            label2.Size = new Size(171, 66);
            label2.TabIndex = 5;
            label2.Text = "Курсы";
            // 
            // PanelFlow
            // 
            PanelFlow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PanelFlow.AutoScroll = true;
            PanelFlow.Location = new Point(5, 226);
            PanelFlow.Name = "PanelFlow";
            PanelFlow.Padding = new Padding(20);
            PanelFlow.Size = new Size(1700, 976);
            PanelFlow.TabIndex = 10;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(181, 171, 162);
            button1.FlatAppearance.BorderColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Sylfaen", 20F);
            button1.ForeColor = Color.FromArgb(50, 15, 3);
            button1.Location = new Point(801, 156);
            button1.Name = "button1";
            button1.Size = new Size(284, 64);
            button1.TabIndex = 10;
            button1.Text = "Курсы";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.BackColor = Color.FromArgb(181, 171, 162);
            button2.FlatAppearance.BorderColor = Color.FromArgb(50, 15, 3);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Sylfaen", 20F);
            button2.ForeColor = Color.FromArgb(50, 15, 3);
            button2.Location = new Point(1108, 156);
            button2.Name = "button2";
            button2.Size = new Size(284, 64);
            button2.TabIndex = 11;
            button2.Text = "Отзывы";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(50, 15, 3);
            panel2.Location = new Point(5, 220);
            panel2.Name = "panel2";
            panel2.Size = new Size(1703, 10);
            panel2.TabIndex = 12;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button3.BackColor = Color.FromArgb(181, 171, 162);
            button3.FlatAppearance.BorderColor = Color.FromArgb(50, 15, 3);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Sylfaen", 20F);
            button3.ForeColor = Color.FromArgb(50, 15, 3);
            button3.Location = new Point(1418, 156);
            button3.Name = "button3";
            button3.Size = new Size(284, 64);
            button3.TabIndex = 13;
            button3.Text = "Пользователи";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // AdminPanel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 251, 241);
            ClientSize = new Size(1708, 1201);
            Controls.Add(button3);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(PanelFlow);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "AdminPanel";
            Text = "Curs Bee";
            WindowState = FormWindowState.Maximized;
            Load += AdminPanel_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            SearchPole.ResumeLayout(false);
            SearchPole.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Iconpic).EndInit();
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
        private Panel Content;
        private Label label2;
        private FlowLayoutPanel PanelFlow;
        private Button button1;
        private Label label3;
        private Button button2;
        private Panel panel2;
        private Button button3;
    }
}
