namespace Curs_Bee
{
    partial class CursRead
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
            label2 = new Label();
            PanelFlow = new FlowLayoutPanel();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            button2 = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sylfaen", 18F);
            label2.ForeColor = Color.FromArgb(50, 15, 3);
            label2.Location = new Point(292, 9);
            label2.Name = "label2";
            label2.Size = new Size(109, 47);
            label2.TabIndex = 5;
            label2.Text = "Name";
            // 
            // PanelFlow
            // 
            PanelFlow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PanelFlow.AutoScroll = true;
            PanelFlow.FlowDirection = FlowDirection.TopDown;
            PanelFlow.Location = new Point(5, 345);
            PanelFlow.Name = "PanelFlow";
            PanelFlow.Padding = new Padding(20);
            PanelFlow.Size = new Size(1700, 857);
            PanelFlow.TabIndex = 10;
            PanelFlow.WrapContents = false;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(50, 15, 3);
            panel2.Location = new Point(2, 329);
            panel2.Name = "panel2";
            panel2.Size = new Size(1703, 10);
            panel2.TabIndex = 12;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(77, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(180, 241);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sylfaen", 18F);
            label1.ForeColor = Color.FromArgb(50, 15, 3);
            label1.Location = new Point(292, 56);
            label1.Name = "label1";
            label1.Size = new Size(156, 47);
            label1.TabIndex = 14;
            label1.Text = "Category";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sylfaen", 18F);
            label3.ForeColor = Color.FromArgb(181, 171, 162);
            label3.Location = new Point(292, 103);
            label3.Name = "label3";
            label3.Size = new Size(38, 47);
            label3.TabIndex = 15;
            label3.Text = "1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Sylfaen", 25F);
            label5.ForeColor = Color.FromArgb(50, 15, 3);
            label5.Location = new Point(2, 9);
            label5.Name = "label5";
            label5.Size = new Size(69, 66);
            label5.TabIndex = 18;
            label5.Text = "←";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sylfaen", 18F);
            label4.ForeColor = Color.FromArgb(181, 171, 162);
            label4.Location = new Point(292, 197);
            label4.Name = "label4";
            label4.Size = new Size(125, 47);
            label4.TabIndex = 19;
            label4.Text = "Автор:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sylfaen", 18F);
            label6.ForeColor = Color.FromArgb(181, 171, 162);
            label6.Location = new Point(292, 150);
            label6.Name = "label6";
            label6.Size = new Size(141, 47);
            label6.TabIndex = 20;
            label6.Text = "Оценка";
            // 
            // label7
            // 
            label7.Font = new Font("Sylfaen", 10F);
            label7.ForeColor = Color.FromArgb(50, 15, 3);
            label7.Location = new Point(77, 270);
            label7.Name = "label7";
            label7.Size = new Size(1603, 56);
            label7.TabIndex = 21;
            label7.Text = "description";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.BackColor = Color.Maroon;
            button2.FlatAppearance.BorderColor = Color.Maroon;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Maroon;
            button2.FlatAppearance.MouseOverBackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Sylfaen", 20F);
            button2.ForeColor = Color.FromArgb(255, 251, 241);
            button2.Location = new Point(1412, 14);
            button2.Name = "button2";
            button2.Size = new Size(284, 64);
            button2.TabIndex = 22;
            button2.Text = "Удалить";
            button2.UseVisualStyleBackColor = false;
            button2.Visible = false;
            button2.Click += AdminDelete_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.Green;
            button1.FlatAppearance.BorderColor = Color.Green;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Green;
            button1.FlatAppearance.MouseOverBackColor = Color.Green;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Sylfaen", 20F);
            button1.ForeColor = Color.FromArgb(255, 251, 241);
            button1.Location = new Point(1105, 14);
            button1.Name = "button1";
            button1.Size = new Size(284, 64);
            button1.TabIndex = 23;
            button1.Text = "Одобрить";
            button1.UseVisualStyleBackColor = false;
            button1.Visible = false;
            button1.Click += AdminApprove_Click;
            // 
            // CursRead
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 251, 241);
            ClientSize = new Size(1708, 1201);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(PanelFlow);
            ForeColor = Color.FromArgb(50, 15, 3);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CursRead";
            Text = "Curs Bee";
            WindowState = FormWindowState.Maximized;
            Load += CursRead_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private FlowLayoutPanel PanelFlow;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label6;
        private Label label7;
        private Button button2;
        private Button button1;
    }
}
