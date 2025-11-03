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
using System.Xml.Linq;

namespace SuperShop
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void btnSellerBack_Click(object sender, EventArgs e)
        {
            Homepage hm = new Homepage();
            hm.Show(this);
            this.Hide();
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (guna2CheckBox1.Checked)
            {
                txtSellerPass.UseSystemPasswordChar = false;

            }
            else
            {
                txtSellerPass.UseSystemPasswordChar = true;
            }
        }

        private void btnSellerSign_Click(object sender, EventArgs e)
        {
            try
            {
                string name = this.txtSellerName.Text;
                string pass = this.txtSellerPass.Text;

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Please enter both name and password");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();

                string query = "SELECT COUNT(*) FROM Seller WHERE Name = @name AND Password = @pass";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@pass", pass);

                int count = (int)cmd.ExecuteScalar();
                con.Close();

                if (count > 0)
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    //Form8 fm = new Form8();
                   // fm.SellerName = name;
                    //fm.Show(this);
                    //this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid name or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void txtSellerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }
    }
}
