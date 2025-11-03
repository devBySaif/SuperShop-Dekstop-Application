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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SuperShop
{
    public partial class Form5 : Form
    {
        private int SelectedRowindex = -1;
        public Form5()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form6 fm = new Form6();
            fm.Show(this);
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form3 fm = new Form3();
            fm.Show(this);
            this.Hide();
        }

        private void LoadCategoryNames()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "SELECT CategoryName FROM Category";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "CategoryName";
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void LoadCategoryNamesTwo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "SELECT CategoryName FROM Category";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "CategoryName";
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }




        private void label4_Click(object sender, EventArgs e)
        {
            Form7 fm = new Form7();
            fm.Show(this);
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            this.LoadCategoryNames();
            this.LoadCategoryNamesTwo();
            this.RefreshData();
            this.comboBox2.Text = "SEARCH PRODUCT";
        }

        private void btnProductADD_Click(object sender, EventArgs e)
        {
            try
            {
                string id = this.txtProductId.Text;
                string name = this.txtProductName.Text;
                string Quantity = this.txtProductQuantity.Text;
                string price = this.txtProductPrice.Text;
                string category = this.comboBox1.Text;


                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(Quantity) || string.IsNullOrEmpty(price) || category == "Select Category")

                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }
               ;

                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM Product WHERE Name = '" + name + "' AND Quantity = '" + Quantity + "' AND Price = '" + price + "' AND Category = '" + category + "'";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                int existing = (int)checkCmd.ExecuteScalar();

                if (existing > 0)
                {
                    MessageBox.Show("Product Already Exists.");
                    con.Close();
                    return;
                }

                string query = "insert into Product values('" + name + "','" + Quantity + "','" + price + "','" + category + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("Added Succesfully");
                this.Refresh();

                this.txtProductId.Text = "Auto Generated";
                this.txtProductName.Clear();
                this.txtProductPrice.Clear();
                this.txtProductQuantity.Clear();
                this.comboBox1.Text = "Select Category";

                this.RefreshData();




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
                string query = "select * from Product";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataProduct.DataSource = dt;
                this.dataProduct.Refresh();
                this.dataProduct.ClearSelection();

                this.txtProductId.Text = "Auto Generated";
                this.txtProductName.Clear();
                this.txtProductPrice.Clear();
                this.txtProductQuantity.Clear();
                this.comboBox1.Text = "Select Category";

                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnProductRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshData();
            this.SelectedRowindex = -1;
            this.comboBox2.Text = "SEARCH PRODUCT";

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string CateName = comboBox2.Text;
                if (CateName == "SEARCH PRODUCT")
                {
                    return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM Product WHERE Category = @Category";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Category", CateName);

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    dataProduct.DataSource = dt;
                    dataProduct.Refresh();
                    dataProduct.ClearSelection();

                    txtProductId.Text = "Auto Generated";
                    txtProductName.Clear();
                    txtProductPrice.Clear();
                    txtProductQuantity.Clear();
                    comboBox1.Text = "Select Category";
                }




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void dataProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                this.dataProduct.ClearSelection();
                return;
            }
            this.SelectedRowindex = e.RowIndex;
            var id = dataProduct.Rows[SelectedRowindex].Cells["Id"].Value;
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from Product where Id= " + id;
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows.Count > 1)
                {
                    MessageBox.Show("Invalid Id");
                    return;
                }
                this.txtProductId.Text = dt.Rows[0]["Id"].ToString();
                this.txtProductName.Text = dt.Rows[0]["Name"].ToString();
                this.txtProductPrice.Text = dt.Rows[0]["Price"].ToString();
                this.txtProductQuantity.Text = dt.Rows[0]["Quantity"].ToString();
                this.comboBox1.Text = dt.Rows[0]["Category"].ToString();
                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnProductUpdate_Click(object sender, EventArgs e)
        {
            if (SelectedRowindex < 0)
            {
                MessageBox.Show("Please Select a row for upadate");
                return;
            }

            string name = this.txtProductName.Text;
            string price = this.txtProductPrice.Text;
            string quantity = this.txtProductQuantity.Text;



            var id = dataProduct.Rows[this.SelectedRowindex].Cells["Id"].Value;

            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "Update Product Set Name='" + name + "',Price='" + price + "',Quantity='" + quantity + "' where Id=" + txtProductId.Text;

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

        private void btnProductDelete_Click(object sender, EventArgs e)
        {
            if (SelectedRowindex < 0)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            DialogResult result = MessageBox.Show("Do you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            var id = dataProduct.Rows[this.SelectedRowindex].Cells["Id"].Value;

            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();

                string query = "DELETE FROM Product WHERE Id = " + id;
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
        private void label3_MouseLeave(object sender, EventArgs e)
        {

        }

        private void label3_MouseHover(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form9 fm = new Form9();
            fm.Show(this);
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
           
                MessageBox.Show("Chyon");

               

           
        }
    }

}
