using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_project
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            LoadRegistrationNumbers();
        }

        private void LoadRegistrationNumbers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-2G9D9GO;Initial Catalog=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string selectQuery = "SELECT regno FROM Registration";
                    SqlCommand cmd = new SqlCommand(selectQuery, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmdRegNo.Items.Clear();
                    while (reader.Read())
                    {
                        cmdRegNo.Items.Add(reader["regno"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading registration numbers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
         
            if (!Regex.IsMatch(txtMobile.Text, @"^\d{10}$"))
            {
                MessageBox.Show("Please enter a valid mobile phone number (10 digits).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            if (!Regex.IsMatch(txthome.Text, @"^\d{10}$"))
            {
                MessageBox.Show("Please enter a valid mobile phone number (10 digits).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(txtContact.Text, @"^\d{10}$"))
            {
                MessageBox.Show("Please enter a valid mobile phone number (10 digits).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (string.IsNullOrWhiteSpace(cmdRegNo.Text) ||
                string.IsNullOrWhiteSpace(txtFirstname.Text) ||
                string.IsNullOrWhiteSpace(txtlastname.Text) ||
                string.IsNullOrWhiteSpace(txtAddrees.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtMobile.Text) ||
                string.IsNullOrWhiteSpace(txthome.Text) ||
                string.IsNullOrWhiteSpace(txtparent.Text) ||
                string.IsNullOrWhiteSpace(txtNic.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text) ||
                (!radioButton1.Checked && !radioButton2.Checked))
            {
                MessageBox.Show("One or more fields are empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-2G9D9GO;Initial Catalog=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string insertQuery = "INSERT INTO Registration (regno, firstname, lastname, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo) " +
                                         "VALUES (@regno, @firstname, @lastname, @dateOfBirth, @gender, @address, @email, @mobilePhone, @homePhone, @parentName, @nic, @contactNo)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@regno", cmdRegNo.Text);
                    cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtlastname.Text);
                    cmd.Parameters.AddWithValue("@dateOfBirth", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@gender", radioButton1.Checked ? "Male" : "Female");
                    cmd.Parameters.AddWithValue("@address", txtAddrees.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@mobilePhone", txtMobile.Text);
                    cmd.Parameters.AddWithValue("@homePhone", txthome.Text);
                    cmd.Parameters.AddWithValue("@parentName", txtparent.Text);
                    cmd.Parameters.AddWithValue("@nic", txtNic.Text);
                    cmd.Parameters.AddWithValue("@contactNo", txtContact.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Added Successfully", "Register Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRegistrationNumbers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during registration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void cmdRegNo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadUserDetails(cmdRegNo.Text);
        }

        private void LoadUserDetails(string regno)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-2G9D9GO;Initial Catalog=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string selectQuery = "SELECT * FROM Registration WHERE regno = @regno";
                    SqlCommand cmd = new SqlCommand(selectQuery, con);
                    cmd.Parameters.AddWithValue("@regno", regno);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {

                        txtFirstname.Text = reader["firstname"].ToString();
                        txtlastname.Text = reader["lastname"].ToString();
                        dateTimePicker1.Value = Convert.ToDateTime(reader["dateOfBirth"]);
                        string gender = reader["gender"].ToString();
                        radioButton1.Checked = gender == "Male";
                        radioButton2.Checked = gender == "Female";
                        txtAddrees.Text = reader["address"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                        txtMobile.Text = reader["mobilePhone"].ToString();
                        txthome.Text = reader["homePhone"].ToString();
                        txtparent.Text = reader["parentName"].ToString();
                        txtNic.Text = reader["nic"].ToString();
                        txtContact.Text = reader["contactNo"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No record found with the given registration number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading user details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

   

        private void btnclear_Click(object sender, EventArgs e)
        {
            cmdRegNo.Text = string.Empty;
            txtFirstname.Clear();
            txtlastname.Clear();
            dateTimePicker1.ResetText();
            txtAddrees.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txthome.Clear();
            txtparent.Clear();
            txtNic.Clear();
            txtContact.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void btndelet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmdRegNo.Text))
            {
                MessageBox.Show("Please provide a registration number to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Delete this Record...?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-2G9D9GO;Initial Catalog=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM Registration WHERE regno=@regno";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@regno", cmdRegNo.Text);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Record deleted successfully", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadRegistrationNumbers();
                            }
                            else
                            {
                                MessageBox.Show("No record found with the given registration number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cmdRegNo.Text))
            {
                MessageBox.Show("Please provide a registration number to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-2G9D9GO;Initial Catalog=Student;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string updateQuery = "UPDATE Registration SET firstname=@firstname, lastname=@lastname, dateOfBirth=@dateOfBirth, gender=@gender, " +
                                         "address=@address, email=@email, mobilePhone=@mobilePhone, homePhone=@homePhone, parentName=@parentName, " +
                                         "nic=@nic, contactNo=@contactNo WHERE regno=@regno";

                    SqlCommand cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@regno", cmdRegNo.Text);
                    cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtlastname.Text);
                    cmd.Parameters.AddWithValue("@dateOfBirth", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@gender", radioButton1.Checked ? "Male" : "Female");
                    cmd.Parameters.AddWithValue("@address", txtAddrees.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@mobilePhone", txtMobile.Text);
                    cmd.Parameters.AddWithValue("@homePhone", txthome.Text);
                    cmd.Parameters.AddWithValue("@parentName", txtparent.Text);
                    cmd.Parameters.AddWithValue("@nic", txtNic.Text);
                    cmd.Parameters.AddWithValue("@contactNo", txtContact.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record updated successfully", "Updated Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No record found with the given registration number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during the update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
