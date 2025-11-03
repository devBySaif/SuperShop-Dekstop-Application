namespace SuperShop
{
    partial class Form9
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            panel1 = new Panel();
            txtCatDelete = new Guna.UI2.WinForms.Guna2Button();
            label2 = new Label();
            dataGridViewSell = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSell).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(449, 9);
            label1.Name = "label1";
            label1.Size = new Size(524, 46);
            label1.TabIndex = 31;
            label1.Text = "Supershop Management System";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 128, 255);
            panel1.Controls.Add(txtCatDelete);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dataGridViewSell);
            panel1.Location = new Point(196, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(1046, 647);
            panel1.TabIndex = 32;
            // 
            // txtCatDelete
            // 
            txtCatDelete.BorderRadius = 2;
            txtCatDelete.Cursor = Cursors.Hand;
            txtCatDelete.CustomizableEdges = customizableEdges5;
            txtCatDelete.DisabledState.BorderColor = Color.DarkGray;
            txtCatDelete.DisabledState.CustomBorderColor = Color.DarkGray;
            txtCatDelete.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            txtCatDelete.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            txtCatDelete.FillColor = Color.Red;
            txtCatDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtCatDelete.ForeColor = Color.White;
            txtCatDelete.HoverState.ForeColor = Color.Silver;
            txtCatDelete.Image = (Image)resources.GetObject("txtCatDelete.Image");
            txtCatDelete.ImageSize = new Size(30, 25);
            txtCatDelete.Location = new Point(746, 29);
            txtCatDelete.Name = "txtCatDelete";
            txtCatDelete.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtCatDelete.Size = new Size(120, 43);
            txtCatDelete.TabIndex = 18;
            txtCatDelete.Text = "CLEAR";
            txtCatDelete.Click += txtCatDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(388, 23);
            label2.Name = "label2";
            label2.Size = new Size(186, 37);
            label2.TabIndex = 3;
            label2.Text = "SELL HISTORY";
            // 
            // dataGridViewSell
            // 
            dataGridViewSell.AllowUserToAddRows = false;
            dataGridViewSell.AllowUserToDeleteRows = false;
            dataGridViewSell.AllowUserToResizeColumns = false;
            dataGridViewSell.AllowUserToResizeRows = false;
            dataGridViewSell.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSell.BackgroundColor = Color.FromArgb(255, 224, 192);
            dataGridViewSell.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSell.Location = new Point(128, 78);
            dataGridViewSell.Name = "dataGridViewSell";
            dataGridViewSell.ReadOnly = true;
            dataGridViewSell.RowHeadersVisible = false;
            dataGridViewSell.RowHeadersWidth = 51;
            dataGridViewSell.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSell.Size = new Size(738, 525);
            dataGridViewSell.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Cursor = Cursors.Hand;
            label3.Font = new Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(128, 128, 255);
            label3.Location = new Point(37, 276);
            label3.Name = "label3";
            label3.Size = new Size(107, 42);
            label3.TabIndex = 33;
            label3.Text = "Seller";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(128, 128, 255);
            label4.Location = new Point(12, 328);
            label4.Name = "label4";
            label4.Size = new Size(163, 42);
            label4.TabIndex = 34;
            label4.Text = "Category";
            label4.Click += label4_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.admin_3d_illustration_icon_png_removebg_preview;
            pictureBox2.Location = new Point(39, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(112, 97);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 36;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(128, 128, 255);
            label5.Location = new Point(8, 225);
            label5.Name = "label5";
            label5.Size = new Size(182, 35);
            label5.TabIndex = 35;
            label5.Text = "PRODUCTS";
            label5.Click += label5_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = Properties.Resources.medicare_non_covered_icon_tcm9_201127;
            pictureBox3.Location = new Point(1185, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(43, 39);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 37;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(113, 675);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(38, 24);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Cursor = Cursors.Hand;
            label6.Font = new Font("Candara", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(128, 128, 255);
            label6.Location = new Point(39, 675);
            label6.Name = "label6";
            label6.Size = new Size(78, 24);
            label6.TabIndex = 41;
            label6.Text = "Log Out";
            label6.Click += label6_Click;
            // 
            // Form9
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 726);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(pictureBox3);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(pictureBox2);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form9";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form9";
            Load += Form9_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSell).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private DataGridView dataGridViewSell;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox2;
        private Label label5;
        private PictureBox pictureBox3;
        private Guna.UI2.WinForms.Guna2Button txtCatDelete;
        private PictureBox pictureBox1;
        private Label label6;
    }
}