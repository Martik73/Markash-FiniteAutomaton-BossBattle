using System.Security.Cryptography;
using System.Windows.Forms;

namespace AFD_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtSetnameF1.Focus();
            piboxGuide.Image = Image.FromFile(Path.Combine(Application.StartupPath, "images", "udg.png"));
            piboxLogo.Image= Image.FromFile(Path.Combine(Application.StartupPath, "images", "guideboy.jpg"));
        }

        private void btnNameF1_Click(object sender, EventArgs e)
        {
            if (txtSetnameF1.Text == "")
            {
                MessageBox.Show("Write a valid name");
            }
            else
            {
                Form2 form = new Form2(txtSetnameF1.Text); //To share the player's name 
                form.FormClosed += F2_Form2closed;
                form.Show();
                this.Hide();
            }

        }

        private void F2_Form2closed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblNameF1_Click(object sender, EventArgs e)
        {

        }

        private void txtMName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtSetnameF1_TextChanged(object sender, EventArgs e)
        {

        }

        private void piboxGuide_Click(object sender, EventArgs e)
        {

        }
    }
}
