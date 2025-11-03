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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        int startpoint = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            startpoint += 1; 
            progressBar1.Value = Math.Min(startpoint, 100); 
            label3.Text = progressBar1.Value.ToString() + "%";

            if (progressBar1.Value >= 100)
            {
                timer1.Stop();
                Form3 fm = new Form3();
                fm.Show(this);
                this.Hide();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            timer1.Interval = 15; 
            timer1.Start();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
