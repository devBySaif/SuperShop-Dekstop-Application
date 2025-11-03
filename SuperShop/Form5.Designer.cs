namespace SuperShop
{
    partial class Form5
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            panel1 = new Panel();
            btnProductRefresh = new Guna.UI2.WinForms.Guna2Button();
            comboBox2 = new ComboBox();
            btnProductDelete = new Guna.UI2.WinForms.Guna2Button();
            btnProductUpdate = new Guna.UI2.WinForms.Guna2Button();
            btnProductADD = new Guna.UI2.WinForms.Guna2Button();
            label11 = new Label();
            comboBox1 = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            txtProductPrice = new Guna.UI2.WinForms.Guna2TextBox();
            txtProductQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            txtProductName = new Guna.UI2.WinForms.Guna2TextBox();
            label7 = new Label();
            txtProductId = new Guna.UI2.WinForms.Guna2TextBox();
            label2 = new Label();
            dataProduct = new DataGridView();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            sqlCommand2 = new Microsoft.Data.SqlClient.SqlCommand();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 128, 255);
            panel1.Controls.Add(btnProductRefresh);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(btnProductDelete);
            panel1.Controls.Add(btnProductUpdate);
            panel1.Controls.Add(btnProductADD);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtProductPrice);
            panel1.Controls.Add(txtProductQuantity);
            panel1.Controls.Add(txtProductName);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtProductId);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dataProduct);
            panel1.Location = new Point(196, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(1047, 646);
            panel1.TabIndex = 0;
            // 
            // btnProductRefresh
            // 
            btnProductRefresh.BorderRadius = 1;
            btnProductRefresh.Cursor = Cursors.Hand;
            btnProductRefresh.CustomizableEdges = customizableEdges1;
            btnProductRefresh.DisabledState.BorderColor = Color.DarkGray;
            btnProductRefresh.DisabledState.CustomBorderColor = Color.DarkGray;
            btnProductRefresh.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnProductRefresh.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnProductRefresh.FillColor = Color.Black;
            btnProductRefresh.Font = new Font("Segoe UI", 9F);
            btnProductRefresh.ForeColor = Color.White;
            btnProductRefresh.Image = Properties.Resources.R;
            btnProductRefresh.Location = new Point(885, 140);
            btnProductRefresh.Name = "btnProductRefresh";
            btnProductRefresh.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnProductRefresh.Size = new Size(136, 45);
            btnProductRefresh.TabIndex = 19;
            btnProductRefresh.Text = "REFRESH";
            btnProductRefresh.Click += btnProductRefresh_Click;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 13F);
            comboBox2.ForeColor = SystemColors.HotTrack;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(645, 147);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(219, 38);
            comboBox2.TabIndex = 18;
            comboBox2.Text = "SEARCH PRODUCT";
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // btnProductDelete
            // 
            btnProductDelete.BorderRadius = 1;
            btnProductDelete.Cursor = Cursors.Hand;
            btnProductDelete.CustomizableEdges = customizableEdges3;
            btnProductDelete.DisabledState.BorderColor = Color.DarkGray;
            btnProductDelete.DisabledState.CustomBorderColor = Color.DarkGray;
            btnProductDelete.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnProductDelete.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnProductDelete.FillColor = Color.Red;
            btnProductDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProductDelete.ForeColor = Color.White;
            btnProductDelete.Location = new Point(304, 527);
            btnProductDelete.Name = "btnProductDelete";
            btnProductDelete.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnProductDelete.Size = new Size(141, 43);
            btnProductDelete.TabIndex = 17;
            btnProductDelete.Text = "DELETE";
            btnProductDelete.Click += btnProductDelete_Click;
            // 
            // btnProductUpdate
            // 
            btnProductUpdate.BorderRadius = 1;
            btnProductUpdate.Cursor = Cursors.Hand;
            btnProductUpdate.CustomizableEdges = customizableEdges5;
            btnProductUpdate.DisabledState.BorderColor = Color.DarkGray;
            btnProductUpdate.DisabledState.CustomBorderColor = Color.DarkGray;
            btnProductUpdate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnProductUpdate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnProductUpdate.FillColor = Color.Green;
            btnProductUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProductUpdate.ForeColor = Color.White;
            btnProductUpdate.Location = new Point(155, 527);
            btnProductUpdate.Name = "btnProductUpdate";
            btnProductUpdate.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnProductUpdate.Size = new Size(141, 43);
            btnProductUpdate.TabIndex = 16;
            btnProductUpdate.Text = "UPDATE";
            btnProductUpdate.Click += btnProductUpdate_Click;
            // 
            // btnProductADD
            // 
            btnProductADD.BorderRadius = 1;
            btnProductADD.Cursor = Cursors.Hand;
            btnProductADD.CustomizableEdges = customizableEdges7;
            btnProductADD.DisabledState.BorderColor = Color.DarkGray;
            btnProductADD.DisabledState.CustomBorderColor = Color.DarkGray;
            btnProductADD.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnProductADD.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnProductADD.FillColor = Color.Green;
            btnProductADD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProductADD.ForeColor = Color.White;
            btnProductADD.Location = new Point(8, 527);
            btnProductADD.Name = "btnProductADD";
            btnProductADD.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnProductADD.Size = new Size(141, 43);
            btnProductADD.TabIndex = 15;
            btnProductADD.Text = "ADD";
            btnProductADD.Click += btnProductADD_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(5, 435);
            label11.Name = "label11";
            label11.Size = new Size(124, 31);
            label11.TabIndex = 13;
            label11.Text = "CATEGORY";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 9F);
            comboBox1.ForeColor = SystemColors.HotTrack;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(131, 438);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(266, 28);
            comboBox1.TabIndex = 12;
            comboBox1.Text = "SELECT CATEGORY";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(50, 360);
            label10.Name = "label10";
            label10.Size = new Size(73, 31);
            label10.TabIndex = 11;
            label10.Text = "PRICE";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(8, 295);
            label9.Name = "label9";
            label9.Size = new Size(121, 31);
            label9.TabIndex = 10;
            label9.Text = "QUANTITY";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(50, 224);
            label8.Name = "label8";
            label8.Size = new Size(79, 31);
            label8.TabIndex = 9;
            label8.Text = "NAME";
            // 
            // txtProductPrice
            // 
            txtProductPrice.BorderRadius = 5;
            txtProductPrice.CustomizableEdges = customizableEdges9;
            txtProductPrice.DefaultText = "";
            txtProductPrice.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtProductPrice.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtProductPrice.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtProductPrice.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtProductPrice.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductPrice.Font = new Font("Segoe UI", 9F);
            txtProductPrice.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductPrice.Location = new Point(131, 360);
            txtProductPrice.Margin = new Padding(3, 4, 3, 4);
            txtProductPrice.Name = "txtProductPrice";
            txtProductPrice.PlaceholderText = "";
            txtProductPrice.SelectedText = "";
            txtProductPrice.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtProductPrice.Size = new Size(266, 38);
            txtProductPrice.TabIndex = 7;
            // 
            // txtProductQuantity
            // 
            txtProductQuantity.BorderRadius = 5;
            txtProductQuantity.CustomizableEdges = customizableEdges11;
            txtProductQuantity.DefaultText = "";
            txtProductQuantity.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtProductQuantity.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtProductQuantity.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtProductQuantity.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtProductQuantity.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductQuantity.Font = new Font("Segoe UI", 9F);
            txtProductQuantity.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductQuantity.Location = new Point(131, 288);
            txtProductQuantity.Margin = new Padding(3, 4, 3, 4);
            txtProductQuantity.Name = "txtProductQuantity";
            txtProductQuantity.PlaceholderText = "";
            txtProductQuantity.SelectedText = "";
            txtProductQuantity.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtProductQuantity.Size = new Size(266, 38);
            txtProductQuantity.TabIndex = 6;
            // 
            // txtProductName
            // 
            txtProductName.BorderRadius = 5;
            txtProductName.CustomizableEdges = customizableEdges13;
            txtProductName.DefaultText = "";
            txtProductName.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtProductName.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtProductName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtProductName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtProductName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductName.Font = new Font("Segoe UI", 9F);
            txtProductName.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductName.Location = new Point(131, 217);
            txtProductName.Margin = new Padding(3, 4, 3, 4);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "";
            txtProductName.SelectedText = "";
            txtProductName.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtProductName.Size = new Size(266, 38);
            txtProductName.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(69, 161);
            label7.Name = "label7";
            label7.Size = new Size(37, 31);
            label7.TabIndex = 4;
            label7.Text = "ID";
            // 
            // txtProductId
            // 
            txtProductId.BorderRadius = 5;
            txtProductId.CustomizableEdges = customizableEdges15;
            txtProductId.DefaultText = "";
            txtProductId.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtProductId.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtProductId.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtProductId.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtProductId.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductId.Font = new Font("Segoe UI", 9F);
            txtProductId.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtProductId.Location = new Point(131, 144);
            txtProductId.Margin = new Padding(3, 4, 3, 4);
            txtProductId.Name = "txtProductId";
            txtProductId.PlaceholderText = "Auto Generated";
            txtProductId.ReadOnly = true;
            txtProductId.SelectedText = "";
            txtProductId.ShadowDecoration.CustomizableEdges = customizableEdges16;
            txtProductId.Size = new Size(266, 38);
            txtProductId.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(388, 23);
            label2.Name = "label2";
            label2.Size = new Size(229, 31);
            label2.TabIndex = 2;
            label2.Text = "MANAGE PRODUCTS";
            // 
            // dataProduct
            // 
            dataProduct.AllowUserToAddRows = false;
            dataProduct.AllowUserToDeleteRows = false;
            dataProduct.AllowUserToResizeColumns = false;
            dataProduct.AllowUserToResizeRows = false;
            dataProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataProduct.BackgroundColor = SystemColors.ButtonFace;
            dataProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataProduct.Location = new Point(451, 196);
            dataProduct.Name = "dataProduct";
            dataProduct.ReadOnly = true;
            dataProduct.RowHeadersVisible = false;
            dataProduct.RowHeadersWidth = 51;
            dataProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataProduct.Size = new Size(593, 447);
            dataProduct.TabIndex = 0;
            dataProduct.CellClick += dataProduct_CellClick;
            dataProduct.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(449, 9);
            label1.Name = "label1";
            label1.Size = new Size(524, 46);
            label1.TabIndex = 1;
            label1.Text = "Supershop Management System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Cursor = Cursors.Hand;
            label3.Font = new Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(128, 128, 255);
            label3.Location = new Point(40, 227);
            label3.Name = "label3";
            label3.Size = new Size(107, 42);
            label3.TabIndex = 3;
            label3.Text = "Seller";
            label3.Click += label3_Click;
            label3.MouseLeave += label3_MouseLeave;
            label3.MouseHover += label3_MouseHover;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(128, 128, 255);
            label4.Location = new Point(12, 276);
            label4.Name = "label4";
            label4.Size = new Size(163, 42);
            label4.TabIndex = 4;
            label4.Text = "Category";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Times New Roman", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(128, 128, 255);
            label5.Location = new Point(31, 328);
            label5.Name = "label5";
            label5.Size = new Size(125, 42);
            label5.TabIndex = 5;
            label5.Text = "Selling";
            label5.Click += label5_Click;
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
            label6.TabIndex = 6;
            label6.Text = "Log Out";
            label6.Click += label6_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.admin_3d_illustration_icon_png_removebg_preview;
            pictureBox2.Location = new Point(39, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(112, 97);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = Properties.Resources.medicare_non_covered_icon_tcm9_201127;
            pictureBox3.Location = new Point(1185, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(43, 39);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 12;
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
            pictureBox1.TabIndex = 40;
            pictureBox1.TabStop = false;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // sqlCommand2
            // 
            sqlCommand2.CommandTimeout = 30;
            sqlCommand2.EnableOptimizedParameterBinding = false;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1240, 726);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "a";
            Load += Form5_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataProduct).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private DataGridView dataProduct;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Guna.UI2.WinForms.Guna2TextBox txtProductQuantity;
        private Guna.UI2.WinForms.Guna2TextBox txtProductName;
        private Label label7;
        private Guna.UI2.WinForms.Guna2TextBox txtProductId;
        private ComboBox comboBox1;
        private Label label10;
        private Label label9;
        private Label label8;
        private Guna.UI2.WinForms.Guna2TextBox txtProductPrice;
        private Label label11;
        private Guna.UI2.WinForms.Guna2Button btnProductADD;
        private Guna.UI2.WinForms.Guna2Button btnProductUpdate;
        private Guna.UI2.WinForms.Guna2Button btnProductDelete;
        private ComboBox comboBox2;
        private Guna.UI2.WinForms.Guna2Button btnProductRefresh;
        private PictureBox pictureBox1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand2;
    }
}