using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_project
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void hide_Click(object sender, EventArgs e)
        {
            if (txtBox2.PasswordChar == '*')
            {
                nohide.BringToFront();
                txtBox2.PasswordChar = '\0';
            }
        }

        private void nohide_Click(object sender, EventArgs e)
        {
            if (txtBox2.PasswordChar == '\0')
            {
                hide.BringToFront();
                txtBox2.PasswordChar = '*';
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBox1.Clear();
            txtBox2.Clear();
        }

        private const string AdminUsername = "Admin";
        private const string AdminPassword = "Skills@123";

        private void button2_Click(object sender, EventArgs e)
        {
            string username = txtBox1.Text;
            string password = txtBox2.Text;

            if (username == AdminUsername && password == AdminPassword)
            {
                MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form3 form3 = new Form3();
                form3.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid login credentials. Please check your username and password and try again.", "Invalid Login Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure, Do you really want to Exit...?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
