namespace AFD_Project
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            grbxScreen = new GroupBox();
            piboxActualState = new PictureBox();
            lblActualStateContext = new Label();
            txtActualState = new TextBox();
            btnExecute = new Button();
            prbPlayerHealth = new ProgressBar();
            prbMarkashHealth = new ProgressBar();
            txtInput = new TextBox();
            tabInputs = new TabControl();
            tabOneOne = new TabPage();
            lblContext4 = new TextBox();
            lblcontext2 = new Label();
            lblContext = new Label();
            tabFullstr = new TabPage();
            label2 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            lstAddings = new ListBox();
            btnAddall = new Button();
            txtInputAll = new TextBox();
            btnExecuteall = new Button();
            richTextBox1 = new RichTextBox();
            richTextBox2 = new RichTextBox();
            btnExit = new Button();
            lblPlayername = new Label();
            lblMarkash = new Label();
            grbxScreen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)piboxActualState).BeginInit();
            tabInputs.SuspendLayout();
            tabOneOne.SuspendLayout();
            tabFullstr.SuspendLayout();
            SuspendLayout();
            // 
            // grbxScreen
            // 
            grbxScreen.Controls.Add(piboxActualState);
            grbxScreen.Controls.Add(lblActualStateContext);
            grbxScreen.Controls.Add(txtActualState);
            grbxScreen.Location = new Point(21, 192);
            grbxScreen.Name = "grbxScreen";
            grbxScreen.Size = new Size(430, 273);
            grbxScreen.TabIndex = 0;
            grbxScreen.TabStop = false;
            grbxScreen.Text = "Screen";
            // 
            // piboxActualState
            // 
            piboxActualState.InitialImage = Properties.Resources._0;
            piboxActualState.Location = new Point(62, 64);
            piboxActualState.Name = "piboxActualState";
            piboxActualState.Size = new Size(305, 199);
            piboxActualState.SizeMode = PictureBoxSizeMode.Zoom;
            piboxActualState.TabIndex = 9;
            piboxActualState.TabStop = false;
            // 
            // lblActualStateContext
            // 
            lblActualStateContext.AutoSize = true;
            lblActualStateContext.Font = new Font("Harrington", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActualStateContext.Location = new Point(-1, 27);
            lblActualStateContext.Name = "lblActualStateContext";
            lblActualStateContext.Size = new Size(159, 29);
            lblActualStateContext.TabIndex = 8;
            lblActualStateContext.Text = "Actual state:";
            // 
            // txtActualState
            // 
            txtActualState.Enabled = false;
            txtActualState.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtActualState.Location = new Point(156, 22);
            txtActualState.Name = "txtActualState";
            txtActualState.ReadOnly = true;
            txtActualState.Size = new Size(268, 33);
            txtActualState.TabIndex = 7;
            txtActualState.TextAlign = HorizontalAlignment.Center;
            txtActualState.TextChanged += txtActualState_TextChanged;
            // 
            // btnExecute
            // 
            btnExecute.BackColor = Color.DarkViolet;
            btnExecute.Cursor = Cursors.Hand;
            btnExecute.Font = new Font("Harrington", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExecute.ForeColor = SystemColors.ButtonHighlight;
            btnExecute.Location = new Point(103, 193);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(163, 61);
            btnExecute.TabIndex = 1;
            btnExecute.Text = "Execute";
            btnExecute.UseVisualStyleBackColor = false;
            btnExecute.Click += btnExecute_Click;
            // 
            // prbPlayerHealth
            // 
            prbPlayerHealth.Location = new Point(72, 58);
            prbPlayerHealth.Maximum = 10;
            prbPlayerHealth.Name = "prbPlayerHealth";
            prbPlayerHealth.Size = new Size(278, 30);
            prbPlayerHealth.Style = ProgressBarStyle.Continuous;
            prbPlayerHealth.TabIndex = 2;
            prbPlayerHealth.Value = 10;
            // 
            // prbMarkashHealth
            // 
            prbMarkashHealth.ForeColor = SystemColors.ControlDarkDark;
            prbMarkashHealth.Location = new Point(73, 143);
            prbMarkashHealth.Maximum = 10;
            prbMarkashHealth.Name = "prbMarkashHealth";
            prbMarkashHealth.Size = new Size(279, 30);
            prbMarkashHealth.Style = ProgressBarStyle.Continuous;
            prbMarkashHealth.TabIndex = 3;
            prbMarkashHealth.Value = 10;
            // 
            // txtInput
            // 
            txtInput.BackColor = Color.WhiteSmoke;
            txtInput.Cursor = Cursors.IBeam;
            txtInput.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInput.Location = new Point(135, 125);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(108, 54);
            txtInput.TabIndex = 6;
            txtInput.Tag = "";
            txtInput.TextAlign = HorizontalAlignment.Center;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // tabInputs
            // 
            tabInputs.Appearance = TabAppearance.Buttons;
            tabInputs.Controls.Add(tabOneOne);
            tabInputs.Controls.Add(tabFullstr);
            tabInputs.Cursor = Cursors.Hand;
            tabInputs.Font = new Font("Harrington", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabInputs.Location = new Point(457, 13);
            tabInputs.Multiline = true;
            tabInputs.Name = "tabInputs";
            tabInputs.SelectedIndex = 0;
            tabInputs.Size = new Size(368, 317);
            tabInputs.TabIndex = 8;
            // 
            // tabOneOne
            // 
            tabOneOne.Controls.Add(lblContext4);
            tabOneOne.Controls.Add(lblcontext2);
            tabOneOne.Controls.Add(lblContext);
            tabOneOne.Controls.Add(txtInput);
            tabOneOne.Controls.Add(btnExecute);
            tabOneOne.Location = new Point(4, 31);
            tabOneOne.Name = "tabOneOne";
            tabOneOne.Padding = new Padding(3);
            tabOneOne.Size = new Size(360, 282);
            tabOneOne.TabIndex = 0;
            tabOneOne.Text = "One by one ";
            tabOneOne.UseVisualStyleBackColor = true;
            tabOneOne.Click += tabOneOne_Click;
            // 
            // lblContext4
            // 
            lblContext4.BackColor = Color.WhiteSmoke;
            lblContext4.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContext4.Location = new Point(38, 6);
            lblContext4.Multiline = true;
            lblContext4.Name = "lblContext4";
            lblContext4.ReadOnly = true;
            lblContext4.Size = new Size(299, 56);
            lblContext4.TabIndex = 10;
            lblContext4.Tag = "";
            lblContext4.Text = "Execute values one by one \r\nand see how the states change";
            lblContext4.TextAlign = HorizontalAlignment.Center;
            // 
            // lblcontext2
            // 
            lblcontext2.AutoSize = true;
            lblcontext2.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcontext2.Location = new Point(135, 257);
            lblcontext2.Name = "lblcontext2";
            lblcontext2.Size = new Size(104, 22);
            lblcontext2.TabIndex = 8;
            lblcontext2.Text = "Input List:";
            lblcontext2.Click += label1_Click;
            // 
            // lblContext
            // 
            lblContext.AutoSize = true;
            lblContext.Font = new Font("Harrington", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContext.Location = new Point(103, 72);
            lblContext.Name = "lblContext";
            lblContext.Size = new Size(182, 41);
            lblContext.TabIndex = 7;
            lblContext.Text = "Input here";
            lblContext.Click += lblContext_Click;
            // 
            // tabFullstr
            // 
            tabFullstr.Controls.Add(label2);
            tabFullstr.Controls.Add(label1);
            tabFullstr.Controls.Add(textBox1);
            tabFullstr.Controls.Add(lstAddings);
            tabFullstr.Controls.Add(btnAddall);
            tabFullstr.Controls.Add(txtInputAll);
            tabFullstr.Controls.Add(btnExecuteall);
            tabFullstr.Location = new Point(4, 31);
            tabFullstr.Name = "tabFullstr";
            tabFullstr.Padding = new Padding(3);
            tabFullstr.Size = new Size(360, 282);
            tabFullstr.TabIndex = 1;
            tabFullstr.Text = "All";
            tabFullstr.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(136, 248);
            label2.Name = "label2";
            label2.Size = new Size(104, 22);
            label2.TabIndex = 11;
            label2.Text = "Input List:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Harrington", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(113, 67);
            label1.Name = "label1";
            label1.Size = new Size(182, 41);
            label1.TabIndex = 11;
            label1.Text = "Input here";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.Font = new Font("Harrington", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(32, 6);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(299, 56);
            textBox1.TabIndex = 11;
            textBox1.Tag = "";
            textBox1.Text = "Execute all values at once by\r\nadding one by one into the list";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lstAddings
            // 
            lstAddings.FormattingEnabled = true;
            lstAddings.ItemHeight = 19;
            lstAddings.Location = new Point(20, 76);
            lstAddings.Name = "lstAddings";
            lstAddings.Size = new Size(71, 194);
            lstAddings.TabIndex = 9;
            // 
            // btnAddall
            // 
            btnAddall.BackColor = Color.Chartreuse;
            btnAddall.Font = new Font("Harrington", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddall.ForeColor = SystemColors.Desktop;
            btnAddall.Location = new Point(98, 173);
            btnAddall.Name = "btnAddall";
            btnAddall.Size = new Size(101, 56);
            btnAddall.TabIndex = 2;
            btnAddall.Text = "Add";
            btnAddall.UseVisualStyleBackColor = false;
            btnAddall.Click += btnAddall_Click;
            // 
            // txtInputAll
            // 
            txtInputAll.Cursor = Cursors.IBeam;
            txtInputAll.Font = new Font("Harrington", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInputAll.Location = new Point(159, 113);
            txtInputAll.Name = "txtInputAll";
            txtInputAll.Size = new Size(100, 49);
            txtInputAll.TabIndex = 1;
            txtInputAll.TextAlign = HorizontalAlignment.Center;
            // 
            // btnExecuteall
            // 
            btnExecuteall.BackColor = Color.DarkViolet;
            btnExecuteall.Font = new Font("Harrington", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExecuteall.ForeColor = SystemColors.Control;
            btnExecuteall.Location = new Point(204, 173);
            btnExecuteall.Name = "btnExecuteall";
            btnExecuteall.Size = new Size(153, 56);
            btnExecuteall.TabIndex = 0;
            btnExecuteall.Text = "Execute";
            btnExecuteall.UseVisualStyleBackColor = false;
            btnExecuteall.Click += btnExecuteall_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Harrington", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(457, 336);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(172, 119);
            richTextBox1.TabIndex = 11;
            richTextBox1.Text = "Success \t\t- 0\nFail \t\t\t- 1\nOut of range\t\t- 2\nPlayer attack left \t- 3\nPlayer attack right \t- 4\nPLayer attack up \t- 5\nPlayer stun\t\t- 6";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // richTextBox2
            // 
            richTextBox2.Font = new Font("Harrington", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox2.Location = new Point(635, 335);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(204, 119);
            richTextBox2.TabIndex = 12;
            richTextBox2.Text = resources.GetString("richTextBox2.Text");
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.Control;
            btnExit.Location = new Point(779, 6);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 32);
            btnExit.TabIndex = 13;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblPlayername
            // 
            lblPlayername.AutoSize = true;
            lblPlayername.Font = new Font("Harrington", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlayername.Location = new Point(146, 17);
            lblPlayername.Name = "lblPlayername";
            lblPlayername.Size = new Size(0, 34);
            lblPlayername.TabIndex = 14;
            // 
            // lblMarkash
            // 
            lblMarkash.AutoSize = true;
            lblMarkash.BackColor = SystemColors.ActiveCaptionText;
            lblMarkash.Font = new Font("Harrington", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMarkash.ForeColor = SystemColors.ControlLightLight;
            lblMarkash.Location = new Point(149, 106);
            lblMarkash.Name = "lblMarkash";
            lblMarkash.Size = new Size(130, 34);
            lblMarkash.TabIndex = 15;
            lblMarkash.Text = "Markash";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 491);
            Controls.Add(lblMarkash);
            Controls.Add(lblPlayername);
            Controls.Add(btnExit);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(tabInputs);
            Controls.Add(prbMarkashHealth);
            Controls.Add(prbPlayerHealth);
            Controls.Add(grbxScreen);
            Name = "Form2";
            Text = "Battle";
            Load += Form2_Load;
            grbxScreen.ResumeLayout(false);
            grbxScreen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)piboxActualState).EndInit();
            tabInputs.ResumeLayout(false);
            tabOneOne.ResumeLayout(false);
            tabOneOne.PerformLayout();
            tabFullstr.ResumeLayout(false);
            tabFullstr.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbxScreen;
        private Button btnExecute;
        private ProgressBar prbPlayerHealth;
        private ProgressBar prbMarkashHealth;
        private TextBox txtInput;
        private TextBox txtActualState;
        private TabControl tabInputs;
        private TabPage tabOneOne;
        private TabPage tabFullstr;
        private TextBox txtInputAll;
        private Button btnExecuteall;
        private Button btnAddall;
        private ListBox lstAddings;
        private Label lblContext;
        private Label lblcontext2;
        private TextBox lblContext4;
        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private PictureBox piboxActualState;
        private Label lblActualStateContext;
        private Button btnExit;
        private Label lblPlayername;
        private Label lblMarkash;
    }
}