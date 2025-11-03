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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form7 fm = new Form7();
            fm.Show(this);
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form5 fm = new Form5();
            fm.Show(this);
            this.Hide();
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


        private void LoadSellList()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from list";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataGridViewSell.DataSource = dt;
                this.dataGridViewSell.Refresh();
                this.dataGridViewSell.ClearSelection();
                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Form9_Load(object sender, EventArgs e)
        {
            this.LoadSellList();
        }

        private void DeleteSellList()
        {
            DialogResult result = MessageBox.Show("This action will permanently delete the data.\nDo you want to continue?",
    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "DELETE FROM List";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }
        private void txtCatDelete_Click(object sender, EventArgs e)
        {
            this.DeleteSellList();
            this.LoadSellList();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form3 fm = new Form3();
            fm.Show(this);
            this.Hide();
        }
    }
}
