using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShop
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
           
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2CheckBox1.Checked)
            {
                txtPass.UseSystemPasswordChar = false;

            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //Homepage hm = new Homepage();
            //hm.Show();
            //this.Close();
            Application.Exit();

        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            string username = txtName.Text;
            string password = txtPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM Users WHERE Name = @username AND Password = @password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userType = Convert.ToInt32(reader["UserTypeID"]);

                        MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (userType == 1)
                        {
                            Form6 adminPanel = new Form6();
                            adminPanel.Show(this);
                            this.Hide();
                        }
                        else if (userType == 2)
                        {
                            string SellerName = this.txtName.Text;
                            Form8 sellerPanel = new Form8(SellerName); 
                            sellerPanel.Show(this);
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("User type not recognized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void txtName_TextChanged(object sender, EventArgs e)
        {
            txtName.Focus();
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
