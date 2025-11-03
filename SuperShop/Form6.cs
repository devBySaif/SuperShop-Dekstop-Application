using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShop
{
    public partial class Form6 : Form
    {
        private int SelectedRowindex = -1;
        public Form6()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form5 fm = new Form5();
            fm.Show(this);
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form7 fm = new Form7();
            fm.Show(this);
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form3 fm = new Form3();
            fm.Show(this);
            this.Hide();
        }

        private void btnSellerAdd_Click(object sender, EventArgs e)
        {

            try
            {
                string id = this.txtSellerId.Text;
                string name = this.txtSellerName.Text;
                string age = this.txtSellerAge.Text;
                string phone = this.txtSellerPhone.Text;
                string pass = this.txtSellerPass.Text;
                string userid=this.txtUserId.Text;


                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(age) ||
                    string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pass)||string.IsNullOrEmpty(userid))
                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }
                ;

                if (!phone.All(char.IsDigit) || phone.Length != 11)
                {
                    MessageBox.Show("Please Enter a valid phone number");
                    return;
                }

                if (!userid.All(char.IsDigit) || (userid != "1" && userid != "2"))
                {
                    MessageBox.Show("Please enter a valid user ID (1 for Admin, 2 for Seller)");
                    return;
                }


                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM users WHERE Name = '" + name + "' AND Age = '" + age + "' AND Phone = '" + phone + "'  AND Password = '" + pass +"'AND UserTypeID='"+userid+ "'";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                int existing = (int)checkCmd.ExecuteScalar();

                if (existing > 0)
                {
                    MessageBox.Show("User Already Exists.");
                    con.Close();
                    return;
                }
                string query = "insert into users values('" + name + "','" + age + "','" + phone + "','" + pass + "','"+userid+"')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("Added Succesfully");
                this.Refresh();
                this.RefreshData();

                this.txtSellerName.Clear();
                this.txtSellerAge.Clear();
                this.txtSellerPhone.Clear();
                this.txtSellerPass.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }
        private void RefreshData()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from users";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataSeller.DataSource = dt;
                this.dataSeller.Refresh();
                this.dataSeller.ClearSelection();
                this.txtSellerName.Clear();
                this.txtSellerAge.Clear();
                this.txtSellerPhone.Clear();
                this.txtSellerPass.Clear();
                this.txtSellerId.Text = "Auto Generated";
                this.txtUserId.Clear();
                con.Close();


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.SelectedRowindex = -1;
            this.RefreshData();
        }

        private void txtSellerPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from users";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataSeller.DataSource = dt;
                this.dataSeller.Refresh();
                this.dataSeller.ClearSelection();
                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataSeller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                this.dataSeller.ClearSelection();
                return;
            }
            this.SelectedRowindex = e.RowIndex;
            var id = dataSeller.Rows[SelectedRowindex].Cells["Id"].Value;
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from users where id= " + id;
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows.Count > 1)
                {
                    MessageBox.Show("Invalid id");
                    return;
                }
                this.txtSellerId.Text = dt.Rows[0]["Id"].ToString();
                this.txtSellerName.Text = dt.Rows[0]["Name"].ToString();
                this.txtSellerAge.Text = dt.Rows[0]["Age"].ToString();
                this.txtSellerPhone.Text = dt.Rows[0]["Phone"].ToString();
                this.txtSellerPass.Text = dt.Rows[0]["Password"].ToString();
                this.txtUserId.Text = dt.Rows[0]["UserTypeID"].ToString();
                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void btnSellerDelete_Click(object sender, EventArgs e)
        {
            if (SelectedRowindex < 0)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            DialogResult result = MessageBox.Show("Do you want to delete this seller?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            var id = dataSeller.Rows[this.SelectedRowindex].Cells["Id"].Value;

            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();

                string query = "DELETE FROM users WHERE Id = " + id;
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Deleted successfully.");
                this.RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataSeller_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSellerUpdate_Click(object sender, EventArgs e)
        {



            if (SelectedRowindex < 0)
            {
                MessageBox.Show("Please Select a row for upadate");
                return;
            }

            string name = this.txtSellerName.Text;
            string age = this.txtSellerAge.Text;
            string phone = this.txtSellerPhone.Text;
            string pass = this.txtSellerPass.Text;
            string userid = this.txtUserId.Text;


            var id = dataSeller.Rows[this.SelectedRowindex].Cells["Id"].Value;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(age) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please Fill all the Information");
            }


            try
            {

                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "Update users Set Name='" + name + "',Age='" + age + "',Phone='" + phone + "',Password='" + pass + "' ,UserTypeID='" + userid + "' where Id=" + txtSellerId.Text;

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated successfully.");
                con.Close();

                this.RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void label3_MouseEnter(object sender, EventArgs e)
        {

        }

        private void label3_MouseHover(object sender, EventArgs e)
        {

        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form9 fm = new Form9();
            fm.Show(this);
            this.Hide();
        }

        private void UserId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
