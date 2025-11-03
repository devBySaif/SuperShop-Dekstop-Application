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
    public partial class Form7 : Form
    {
        private int SelectedRowindex = -1;
        public Form7()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form6 fm = new Form6();
            fm.Show(this);
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form3 fm = new Form3();
            fm.Show(this);
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form5 fm = new Form5();
            fm.Show(this);
            this.Hide();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            this.RefreshData();
        }

        private void btnCatAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string id = this.txtCatId.Text;
                string name = this.txtCatName.Text;
                string description = this.txtCatDes.Text;


                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(description))

                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }
                ;


                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM Category WHERE CategoryName = '" + name + "' AND Description= '" + description + "'";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                int existing = (int)checkCmd.ExecuteScalar();

                if (existing > 0)
                {
                    MessageBox.Show("Category Already Exists.");
                    con.Close();
                    return;
                }
                string query = "insert into Category values('" + name + "','" + description + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("Added Succesfully");
                this.Refresh();

                this.txtCatId.Text = "Auto Generated";
                this.txtCatDes.Clear();
                this.txtCatName.Clear();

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
                string query = "select * from Category";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataCat.DataSource = dt;
                this.dataCat.Refresh();
                this.dataCat.ClearSelection();
                this.txtCatName.Clear();
                this.txtCatDes.Clear();
                this.txtCatId.Text = "Auto Generated";
                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtCatRefresh_Click(object sender, EventArgs e)
        {
            this.SelectedRowindex = -1;
            this.RefreshData();

        }

        private void dataCat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                this.dataCat.ClearSelection();
                return;
            }
            this.SelectedRowindex = e.RowIndex;
            var id = dataCat.Rows[SelectedRowindex].Cells["Id"].Value;
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from Category where id= " + id;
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
                this.txtCatId.Text = dt.Rows[0]["Id"].ToString();
                this.txtCatName.Text = dt.Rows[0]["CategoryName"].ToString();
                this.txtCatDes.Text = dt.Rows[0]["Description"].ToString();
                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtCatDelete_Click(object sender, EventArgs e)
        {
            if (this.SelectedRowindex < 0)
            {
                MessageBox.Show("Please Select a row first");
                return;
            }


            var id = dataCat.Rows[this.SelectedRowindex].Cells["Id"].Value;

            DialogResult result = MessageBox.Show("Do you want to delete this seller?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return; // User cancelled deletion
            }




            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "DELETE FROM Category WHERE id = " + id;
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

        private void txtCatUpdate_Click(object sender, EventArgs e)
        {
            if (SelectedRowindex < 0)
            {
                MessageBox.Show("Please Select a row for upadate");
                return;
            }

            string name = this.txtCatName.Text;
            string Description = this.txtCatDes.Text;


            var id = dataCat.Rows[this.SelectedRowindex].Cells["Id"].Value;


            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "Update Category Set CategoryName='" + name + "',Description='" + Description + "'  where Id=" + txtCatId.Text;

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

        private void label5_Click(object sender, EventArgs e)
        {
            Form9 fm = new Form9();
            fm.Show(this);
            this.Hide();
        }
    }
}
