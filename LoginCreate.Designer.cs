namespace Curs_Bee
{
    partial class LoginCreate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            Logo = new PictureBox();
            label1 = new Label();
            textBox1 = new TextBox();
            EmailPole = new Panel();
            PasswordPole = new Panel();
            textBox2 = new TextBox();
            label3 = new Label();
            button1 = new Button();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            EmailPole.SuspendLayout();
            PasswordPole.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.Font = new Font("Sylfaen", 50F);
            label2.ForeColor = Color.FromArgb(50, 15, 3);
            label2.Location = new Point(564, 598);
            label2.Name = "label2";
            label2.Size = new Size(589, 127);
            label2.TabIndex = 6;
            label2.Text = "Curs Bee";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Logo
            // 
            Logo.Anchor = AnchorStyles.Top;
            Logo.Image = Properties.Resources.CursBee_logo;
            Logo.Location = new Point(564, 2);
            Logo.Name = "Logo";
            Logo.Size = new Size(589, 593);
            Logo.SizeMode = PictureBoxSizeMode.Zoom;
            Logo.TabIndex = 7;
            Logo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sylfaen", 20F);
            label1.ForeColor = Color.FromArgb(181, 171, 162);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(307, 52);
            label1.TabIndex = 8;
            label1.Text = "Остаться гостем";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(255, 251, 241);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Sylfaen", 25F);
            textBox1.ForeColor = Color.FromArgb(50, 15, 3);
            textBox1.Location = new Point(13, 13);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(564, 66);
            textBox1.TabIndex = 1;
            textBox1.TabStop = false;
            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;
            // 
            // EmailPole
            // 
            EmailPole.Anchor = AnchorStyles.Top;
            EmailPole.BackColor = Color.FromArgb(255, 251, 241);
            EmailPole.Controls.Add(textBox1);
            EmailPole.Location = new Point(564, 742);
            EmailPole.Name = "EmailPole";
            EmailPole.Size = new Size(589, 92);
            EmailPole.TabIndex = 9;
            // 
            // PasswordPole
            // 
            PasswordPole.Anchor = AnchorStyles.Top;
            PasswordPole.BackColor = Color.FromArgb(255, 251, 241);
            PasswordPole.Controls.Add(textBox2);
            PasswordPole.Location = new Point(564, 879);
            PasswordPole.Name = "PasswordPole";
            PasswordPole.Size = new Size(589, 92);
            PasswordPole.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(255, 251, 241);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Sylfaen", 25F);
            textBox2.ForeColor = Color.FromArgb(50, 15, 3);
            textBox2.Location = new Point(13, 13);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(564, 66);
            textBox2.TabIndex = 1;
            textBox2.TabStop = false;
            textBox2.Enter += textBox2_Enter;
            textBox2.Leave += textBox2_Leave;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Sylfaen", 20F);
            label3.ForeColor = Color.FromArgb(181, 171, 162);
            label3.Location = new Point(554, 1020);
            label3.Name = "label3";
            label3.Size = new Size(309, 52);
            label3.TabIndex = 11;
            label3.Text = "Создать аккаунт";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top;
            button1.BackColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.BorderColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 15, 3);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 15, 3);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Sylfaen", 25F);
            button1.ForeColor = Color.FromArgb(255, 251, 241);
            button1.Location = new Point(869, 1020);
            button1.Name = "button1";
            button1.Size = new Size(284, 72);
            button1.TabIndex = 12;
            button1.Text = "Войти";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Sylfaen", 15F);
            label4.ForeColor = Color.FromArgb(181, 171, 162);
            label4.Location = new Point(564, 837);
            label4.Name = "label4";
            label4.Size = new Size(284, 39);
            label4.TabIndex = 13;
            label4.Text = "Такого аккаунта нет";
            label4.Visible = false;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Sylfaen", 15F);
            label5.ForeColor = Color.FromArgb(181, 171, 162);
            label5.Location = new Point(564, 974);
            label5.Name = "label5";
            label5.Size = new Size(323, 39);
            label5.TabIndex = 14;
            label5.Text = "Не правильный пароль";
            label5.Visible = false;
            // 
            // LoginCreate
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(255, 251, 241);
            ClientSize = new Size(1708, 1201);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(PasswordPole);
            Controls.Add(EmailPole);
            Controls.Add(label1);
            Controls.Add(Logo);
            Controls.Add(label2);
            Name = "LoginCreate";
            Text = "Curs Bee";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            EmailPole.ResumeLayout(false);
            EmailPole.PerformLayout();
            PasswordPole.ResumeLayout(false);
            PasswordPole.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private PictureBox Logo;
        private Label label1;
        private TextBox textBox1;
        private Panel EmailPole;
        private Panel PasswordPole;
        private TextBox textBox2;
        private Label label3;
        private Button button1;
        private Label label4;
        private Label label5;
    }
}