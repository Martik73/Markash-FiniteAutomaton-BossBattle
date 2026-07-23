using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AFD_Project
{
    public partial class Form3 : Form
    {
        public Form3(int wich)
        {
            InitializeComponent();

            if (wich == 1)
            {
                lblMessage.Text = "!Congratulations, you have defeated the evil Markash!";
                lblMessage.BackColor = Color.Green;
                piboxF3.Image = Image.FromFile(Path.Combine(Application.StartupPath, "images", "treasure.jpg"));
            }
            else if (wich == 2)
            {
                lblMessage.Text = "¡You died, Markash defeated you!";
                lblMessage.BackColor = Color.Red;
                lblPicture.Text = "He destroyed the world!";
                piboxF3.Image = Image.FromFile(Path.Combine(Application.StartupPath, "images", "laugh.jpg"));
            }
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void piboxF3_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
