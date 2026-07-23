namespace AFD_Project
{
    partial class Form3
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
            lblMessage = new Label();
            label1 = new Label();
            piboxF3 = new PictureBox();
            lblPicture = new Label();
            btnExit = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)piboxF3).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.AccessibleRole = AccessibleRole.Border;
            lblMessage.AutoSize = true;
            lblMessage.BackColor = Color.ForestGreen;
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Font = new Font("Harrington", 18.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = SystemColors.Control;
            lblMessage.Location = new Point(12, 21);
            lblMessage.Name = "lblMessage";
            lblMessage.Padding = new Padding(10);
            lblMessage.Size = new Size(22, 52);
            lblMessage.TabIndex = 0;
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            lblMessage.Click += lblMessage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Harrington", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(514, 252);
            label1.Name = "label1";
            label1.Size = new Size(202, 25);
            label1.TabIndex = 16;
            label1.Text = "Return to the menu";
            label1.Click += label1_Click;
            // 
            // piboxF3
            // 
            piboxF3.Location = new Point(259, 98);
            piboxF3.Name = "piboxF3";
            piboxF3.Size = new Size(347, 138);
            piboxF3.SizeMode = PictureBoxSizeMode.Zoom;
            piboxF3.TabIndex = 17;
            piboxF3.TabStop = false;
            piboxF3.Click += piboxF3_Click;
            // 
            // lblPicture
            // 
            lblPicture.AutoSize = true;
            lblPicture.Font = new Font("Harrington", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPicture.Location = new Point(37, 140);
            lblPicture.Name = "lblPicture";
            lblPicture.Size = new Size(198, 25);
            lblPicture.TabIndex = 18;
            lblPicture.Text = "Take your rewards";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Yellow;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(578, 280);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(89, 47);
            btnExit.TabIndex = 19;
            btnExit.Text = "Back";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkBlue;
            label2.Font = new Font("Harrington", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(12, 270);
            label2.Name = "label2";
            label2.Size = new Size(480, 58);
            label2.TabIndex = 20;
            label2.Text = "Pérez Ramírez Josué Martin -  223379562\r\nZepeda Briseño Juan Jesus   - 219522156 ";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 337);
            Controls.Add(label2);
            Controls.Add(btnExit);
            Controls.Add(lblPicture);
            Controls.Add(piboxF3);
            Controls.Add(label1);
            Controls.Add(lblMessage);
            Name = "Form3";
            Text = "End";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)piboxF3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessage;
        private Label label1;
        private PictureBox piboxF3;
        private Label lblPicture;
        private Button btnExit;
        private Label label2;
    }
}