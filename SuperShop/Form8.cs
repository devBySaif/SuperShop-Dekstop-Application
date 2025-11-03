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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SuperShop
{
    public partial class Form8 : Form
    {
        private int SelectedRowindex = -1;
        int grandtotal = 0;
        public Form8(string name)
        {
            InitializeComponent();
            SellerName = name;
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
                    string query = "select CategoryName from Category";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBoxSeller.DataSource = dt;
                    comboBoxSeller.DisplayMember = "CategoryName";
                }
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
                string query = "select Id,name,Quantity from Product";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataSellerProduct.DataSource = dt;
                this.dataSellerProduct.Refresh();
                this.dataSellerProduct.ClearSelection();
                this.txtBillName.Clear();
                this.txtBillPrice.Clear();
                this.txtBillQuantity.Clear();
                this.comboBoxSeller.Text = "Select Category";

                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RefreshDataSellerList()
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
                this.dataSellList.DataSource = dt;
                this.dataSellList.Refresh();
                this.dataSellList.ClearSelection();
                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DeleteAllSellers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "DELETE FROM Bill";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void DeleteSellList()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "Delete From List";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();


                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public string SellerName { get; set; }
        private void Form8_Load(object sender, EventArgs e)
        {

            label11.Text = DateTime.Now.ToLongTimeString();
            label10.Text = "Welcome, " + SellerName;
            this.DeleteAllSellers();
            this.RefreshDataSellerList();
            this.LoadCategoryNames();
            this.RefreshData();

        }
        private void LoadCart()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from Bill";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.DataSellerTable.DataSource = dt;
                this.DataSellerTable.Refresh();
                this.DataSellerTable.ClearSelection();
                this.lblGrandTotal.Text = "";
                con.Close();


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowSellList()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from List";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.dataSellList.DataSource = dt;
                this.dataSellList.Refresh();
                this.dataSellList.ClearSelection();
                this.lblGrandTotal.Text = "";
                con.Close();


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtBillRefresh_Click(object sender, EventArgs e)
        {

            this.DeleteAllSellers();
            this.LoadCategoryNames();
            this.LoadCart();
            this.ShowSellList();
            this.RefreshData();
            this.txtSearchBox.Text = "";
            grandtotal = 0;




        }

        private void comboBoxSeller_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string CateName = comboBoxSeller.Text;
                if (CateName == "SEARCH PRODUCT")
                {
                    return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string query = "SELECT Id,Name, Quantity FROM Product WHERE Category = @Category";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Category", CateName);

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    dataSellerProduct.DataSource = dt;
                    dataSellerProduct.Refresh();
                    dataSellerProduct.ClearSelection();
                    con.Close();


                }




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void dataSellerProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataSellerProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {


            if (e.RowIndex < 0)
            {
                this.dataSellerProduct.ClearSelection();
                return;
            }
            this.SelectedRowindex = e.RowIndex;
            var id = dataSellerProduct.Rows[SelectedRowindex].Cells["Id"].Value;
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

                this.txtBillName.Text = dt.Rows[0]["Name"].ToString();
                this.txtBillPrice.Text = dt.Rows[0]["Price"].ToString();

                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void RefreshDataSeller()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from Bill";
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                this.DataSellerTable.DataSource = dt;
                this.DataSellerTable.Refresh();
                this.DataSellerTable.ClearSelection();
                this.txtBillName.Clear();
                this.txtBillPrice.Clear();
                this.txtBillQuantity.Clear();

                con.Close();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnADDProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string name = this.txtBillName.Text;
                string price = this.txtBillPrice.Text;
                string quantity = this.txtBillQuantity.Text;

                if (string.IsNullOrEmpty(quantity) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(price))
                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }

                int Price = Convert.ToInt32(this.txtBillPrice.Text);
                int Quantity = Convert.ToInt32(this.txtBillQuantity.Text);
                int total = Price * Quantity;

                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();


                string checkQuery = "SELECT Quantity FROM Product WHERE Name = @Name";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Name", name);
                object result = checkCmd.ExecuteScalar();



                int currentStock = Convert.ToInt32(result);

                if (currentStock < Quantity)
                {
                    MessageBox.Show("Product out of stock or insufficient quantity.");
                    con.Close();
                    return;
                }


                string updateQuery = "UPDATE Product SET Quantity = Quantity - @Quantity WHERE Name = @Name";
                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@Quantity", Quantity);
                updateCmd.Parameters.AddWithValue("@Name", name);
                updateCmd.ExecuteNonQuery();
                string query = "insert into Bill values('" + name + "','" + Quantity + "','" + price + "','" + total + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                grandtotal += total;
                lblGrandTotal.Text = grandtotal.ToString();

                con.Close();

                this.Refresh();
                this.RefreshData();

                this.txtBillName.Clear();
                this.txtBillPrice.Clear();
                this.txtBillQuantity.Clear();
                this.RefreshDataSeller();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnSellerSign_Click(object sender, EventArgs e)
        {
            try
            {


                string date = DateTime.Now.ToString();
                string total = this.grandtotal.ToString();

                if (grandtotal == 0)
                {
                    MessageBox.Show("Cart is empty! Please add products before selling.");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                string query = "insert into List values('" + SellerName + "','" + date + "','" + total + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();
                this.Refresh();
                MessageBox.Show("Confirmed");

                this.RefreshDataSellerList();



            }
            catch (Exception ex) { MessageBox.Show("Error", ex.Message); }



        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label11.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("VALLEY VIEW SUPERMART", new Font("Century Gothic", 25, FontStyle.Bold), Brushes.Red, new Point(180, 0));

            int y = 60;
            Font font = new Font("Century Gothic", 12, FontStyle.Regular);

            e.Graphics.DrawString("Products:", new Font("Century Gothic", 14, FontStyle.Bold), Brushes.Black, new Point(50, y));
            y += 30;

            foreach (DataGridViewRow row in DataSellerTable.Rows)
            {
                if (row.IsNewRow) continue;

                string name = row.Cells["Product Name"].Value?.ToString() ?? "";
                string quantity = row.Cells["Quantity"].Value?.ToString() ?? "";
                string price = row.Cells["Price"].Value?.ToString() ?? "";

                e.Graphics.DrawString("Name: " + name, font, Brushes.Black, new Point(50, y));
                y += 25;
                e.Graphics.DrawString("Quantity: " + quantity, font, Brushes.Black, new Point(50, y));
                y += 30;
                e.Graphics.DrawString("Price: " + price, font, Brushes.Black, new Point(50, y));
                y += 35;
            }

            y += 20;

            e.Graphics.DrawString("Sell Summary:", new Font("Century Gothic", 14, FontStyle.Bold), Brushes.Black, new Point(50, y));
            y += 30;

            DataGridViewRow lastRow = null;
            for (int i = dataSellList.Rows.Count - 1; i >= 0; i--)
            {
                if (!dataSellList.Rows[i].IsNewRow)
                {
                    lastRow = dataSellList.Rows[i];
                    break;
                }
            }

            if (lastRow != null)
            {
                string id = lastRow.Cells["Id"].Value?.ToString() ?? "";
                string sellerName = lastRow.Cells["Name"].Value?.ToString() ?? "";
                string time = lastRow.Cells["Date"].Value?.ToString() ?? "";
                string total = lastRow.Cells["Total"].Value?.ToString() ?? "";

                e.Graphics.DrawString("ID: " + id, font, Brushes.Black, new Point(50, y));
                y += 25;
                e.Graphics.DrawString("Seller Name: " + sellerName, font, Brushes.Black, new Point(50, y));
                y += 25;
                e.Graphics.DrawString("Time: " + time, font, Brushes.Black, new Point(50, y));
                y += 25;
                e.Graphics.DrawString("Total: " + total + " Tk", font, Brushes.Black, new Point(50, y));
                y += 30;
            }


            string thankYouText = "Thank you for shopping!";
            Font thankFont = new Font("Century Gothic", 14, FontStyle.Italic);
            SizeF textSize = e.Graphics.MeasureString(thankYouText, thankFont);
            float centerX = e.MarginBounds.Left + (e.MarginBounds.Width - textSize.Width) / 2;
            float bottomY = e.MarginBounds.Bottom - textSize.Height - 10;
            e.Graphics.DrawString(thankYouText, thankFont, Brushes.DarkGreen, new PointF(centerX, bottomY));
        }



        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void txtBillPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string name = this.txtSearchBox.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Search box is empty.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=FinalProject;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    string query = "SELECT Id, Name, Quantity FROM Product WHERE Name LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);


                    dataSellerProduct.DataSource = dt;
                    dataSellerProduct.Refresh();
                    dataSellerProduct.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
