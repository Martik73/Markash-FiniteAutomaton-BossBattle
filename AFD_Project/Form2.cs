using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace AFD_Project
{
    public partial class Form2 : Form
    {
        List<int> list = new List<int>();
        Player player = new Player();
        Markash markash = new Markash();



        public Form2(string playerName)
        {
            InitializeComponent();
            player.Chname = playerName;
            lblPlayername.Text = player.Chname;
            string strActualState = markash.ActualState.ToString();
            txtActualState.Text = strActualState + " - " + markash.getMeaning(strActualState);
            piboxActualState.Image = Image.FromFile(markash.getImage(strActualState));
            txtInput.Focus();
        }
        private void btnExecute_Click(object sender, EventArgs e)
        {
            
            if  ( txtInput.Text == "" || !int.TryParse(txtInput.Text, out _) || int.Parse(txtInput.Text) > 13 || int.Parse(txtInput.Text) < 0 )
            {
                MessageBox.Show("Write a valid input");
                txtInput.Text = "";
            }

            else if (markash.Health == 0 && txtInput.Text != "12")
            {
                MessageBox.Show("Markash is dead, you have to input - 12 - ");
                txtInput.Text = "";
            }
            else if ( player.Health == 0 &&  txtInput.Text != "13")
            {
                MessageBox.Show( player.Chname + " is dead, you have to input - 13 - ");
                txtInput.Text = "";
            }

            else
            {
                int tempInput = int.Parse(txtInput.Text);
                execution(tempInput);
                txtInput.Text = "";
            }
        }
        private void btnAddall_Click(object sender, EventArgs e)
        {

            
            if (txtInputAll.Text == "" || !int.TryParse(txtInputAll.Text, out _) || int.Parse(txtInputAll.Text) > 13 || int.Parse(txtInputAll.Text) < 0)
            {
                MessageBox.Show("Write a valid input");
                txtInputAll.Text = "";
            }
            else if(markash.Health == 0 && txtInputAll.Text != "12")
            {
                MessageBox.Show("Markash is dead, you have to input - 12 - ");
                txtInputAll.Text = "";
            }
            else if (player.Health == 0 && txtInputAll.Text != "13")
            {
                MessageBox.Show(player.Chname + " is dead, you have to input - 13 - ");
                txtInputAll.Text = "";
            }
            else
            {
                int tempInput = int.Parse(txtInputAll.Text);
                list.Add(tempInput);
                lstAddings.Items.Add(tempInput);
                txtInputAll.Text = "";
            }
            
        }

        private async void btnExecuteall_Click(object sender, EventArgs e)
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Añada elementos a la lista");
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    int tempInput = list[i];
                    execution(tempInput);
                    await Task.Delay(2000);
                    if(markash.Health == 0 || player.Health == 0)
                    {
                        break;
                    }
                }
            }
            list.Clear();
            lstAddings.Items.Clear();
        }

        private void execution(int tempImputProvi)
        {
            markash.readInput(tempImputProvi);
            string strActualState = markash.ActualState.ToString();
            if (strActualState == "14")
            {
                player.getDamage(1);
                prbPlayerHealth.Value = player.Health;
            }
            if (strActualState == "7")
            {
                markash.getDamage(1);
                prbMarkashHealth.Value = markash.Health;
            }
            if (strActualState == "8")
            {
                if(markash.Health < 10)
                {
                    markash.heal(1);
                    prbMarkashHealth.Value = markash.Health;
                }
            }
            txtActualState.Text = strActualState + " - " + markash.getMeaning(strActualState);
            piboxActualState.Image = Image.FromFile(markash.getImage(strActualState));
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            txtInput.Focus();
        }

        private async void txtActualState_TextChanged(object sender, EventArgs e)
        {
            if(markash.ActualState == 15 || markash.ActualState == 16)
            {
                btnExecute.Enabled = false;
                btnExecuteall.Enabled = false;
                btnAddall.Enabled = false;
                await Task.Delay(7000);
                if (markash.ActualState == 15)
                {
                    Form3 form3 = new Form3(1);
                    form3.Show();
                    this.Hide();
                }
                if (markash.ActualState == 16)
                {
                    Form3 form3 = new Form3(2);
                    form3.Show();
                    this.Hide();
                }
            }
        }

        private void txtPName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMName_TextChanged(object sender, EventArgs e)
        {

        }

      

        private void tabOneOne_Click(object sender, EventArgs e)
        {

        }

        private void lblContext_Click(object sender, EventArgs e)
        {

        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
