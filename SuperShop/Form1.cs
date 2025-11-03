namespace SuperShop
{
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Homepage_Load(object sender, EventArgs e)
        {

            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
            Form3 frm = new Form3();
            frm.Show(this);


        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

            Cursor = Cursors.Hand;
            Form4 sl = new Form4();
            sl.Show(this);
            this.Hide();
        }
    }
}
