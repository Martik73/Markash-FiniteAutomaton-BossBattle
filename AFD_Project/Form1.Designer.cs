namespace AFD_Project
{
    partial class Form1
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
            btnNameF1 = new Button();
            lblNameF1 = new Label();
            txtSetnameF1 = new TextBox();
            lblContext4 = new TextBox();
            txtMName = new TextBox();
            textBox1 = new TextBox();
            piboxLogo = new PictureBox();
            piboxGuide = new PictureBox();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)piboxLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)piboxGuide).BeginInit();
            SuspendLayout();
            // 
            // btnNameF1
            // 
            btnNameF1.BackColor = Color.LimeGreen;
            btnNameF1.Cursor = Cursors.Hand;
            btnNameF1.Font = new Font("Harrington", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNameF1.ForeColor = Color.White;
            btnNameF1.Location = new Point(74, 248);
            btnNameF1.Name = "btnNameF1";
            btnNameF1.Size = new Size(274, 54);
            btnNameF1.TabIndex = 0;
            btnNameF1.Text = "Get into the fight";
            btnNameF1.UseVisualStyleBackColor = false;
            btnNameF1.Click += btnNameF1_Click;
            // 
            // lblNameF1
            // 
            lblNameF1.AutoSize = true;
            lblNameF1.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNameF1.Location = new Point(22, 165);
            lblNameF1.Name = "lblNameF1";
            lblNameF1.Size = new Size(417, 22);
            lblNameF1.TabIndex = 1;
            lblNameF1.Text = "First of all, input your warrior name ahhhh: \r\n";
            lblNameF1.Click += lblNameF1_Click;
            // 
            // txtSetnameF1
            // 
            txtSetnameF1.Font = new Font("Tahoma", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSetnameF1.Location = new Point(98, 202);
            txtSetnameF1.Name = "txtSetnameF1";
            txtSetnameF1.PlaceholderText = "Your name here";
            txtSetnameF1.Size = new Size(237, 40);
            txtSetnameF1.TabIndex = 2;
            txtSetnameF1.TextChanged += txtSetnameF1_TextChanged;
            // 
            // lblContext4
            // 
            lblContext4.BackColor = Color.WhiteSmoke;
            lblContext4.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContext4.Location = new Point(121, 60);
            lblContext4.Multiline = true;
            lblContext4.Name = "lblContext4";
            lblContext4.ReadOnly = true;
            lblContext4.Size = new Size(561, 40);
            lblContext4.TabIndex = 11;
            lblContext4.Tag = "";
            lblContext4.Text = "Hoa fighters! Welcome to this Finite Automaton created by:";
            lblContext4.TextAlign = HorizontalAlignment.Center;
            // 
            // txtMName
            // 
            txtMName.BackColor = Color.DarkMagenta;
            txtMName.Cursor = Cursors.No;
            txtMName.Font = new Font("Harrington", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMName.ForeColor = Color.White;
            txtMName.Location = new Point(286, 12);
            txtMName.Name = "txtMName";
            txtMName.ReadOnly = true;
            txtMName.Size = new Size(237, 42);
            txtMName.TabIndex = 12;
            txtMName.Text = "Markash - AFD";
            txtMName.TextAlign = HorizontalAlignment.Center;
            txtMName.TextChanged += txtMName_TextChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkBlue;
            textBox1.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = SystemColors.HighlightText;
            textBox1.Location = new Point(209, 106);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(398, 56);
            textBox1.TabIndex = 13;
            textBox1.Tag = "";
            textBox1.Text = "Pérez Ramírez Josué Martin -  223379562\r\nZepeda Briseño Juan Jesus - 219522156\r\n";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // piboxLogo
            // 
            piboxLogo.BorderStyle = BorderStyle.FixedSingle;
            piboxLogo.Location = new Point(394, 202);
            piboxLogo.Name = "piboxLogo";
            piboxLogo.Size = new Size(230, 131);
            piboxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            piboxLogo.TabIndex = 14;
            piboxLogo.TabStop = false;
            // 
            // piboxGuide
            // 
            piboxGuide.BorderStyle = BorderStyle.FixedSingle;
            piboxGuide.Location = new Point(641, 174);
            piboxGuide.Name = "piboxGuide";
            piboxGuide.Size = new Size(149, 159);
            piboxGuide.SizeMode = PictureBoxSizeMode.Zoom;
            piboxGuide.TabIndex = 15;
            piboxGuide.TabStop = false;
            piboxGuide.Click += piboxGuide_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.Control;
            btnExit.Location = new Point(715, 12);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 32);
            btnExit.TabIndex = 16;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 356);
            Controls.Add(btnExit);
            Controls.Add(piboxGuide);
            Controls.Add(piboxLogo);
            Controls.Add(textBox1);
            Controls.Add(txtMName);
            Controls.Add(lblContext4);
            Controls.Add(txtSetnameF1);
            Controls.Add(lblNameF1);
            Controls.Add(btnNameF1);
            Name = "Form1";
            Text = "Presentation";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)piboxLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)piboxGuide).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNameF1;
        private Label lblNameF1;
        private TextBox txtSetnameF1;
        private TextBox lblContext4;
        private TextBox txtMName;
        private TextBox textBox1;
        private PictureBox piboxLogo;
        private PictureBox piboxGuide;
        private Button btnExit;
    }
}
