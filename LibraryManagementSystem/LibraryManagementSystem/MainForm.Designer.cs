namespace LibraryManagementSystem
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnLogout = new Button();
            lblTitle = new Label();
            lblCategory = new Label();
            lblAuthor = new Label();
            dgvBooks = new DataGridView();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            cbCategory = new ComboBox();
            panel2 = new Panel();
            panel3 = new Panel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitle.Location = new Point(12, 187);
            txtTitle.Multiline = true;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(232, 44);
            txtTitle.TabIndex = 0;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAuthor.Location = new Point(12, 292);
            txtAuthor.Multiline = true;
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(232, 42);
            txtAuthor.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Teal;
            btnUpdate.Font = new Font("Segoe UI", 12F);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(193, 42);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(170, 58);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Teal;
            btnDelete.Font = new Font("Segoe UI", 12F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(530, 42);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(170, 58);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Teal;
            btnLoad.Font = new Font("Segoe UI", 12F);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(369, 42);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(155, 58);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "LOAD";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(358, 123);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(472, 42);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Teal;
            btnSearch.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(836, 123);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(111, 42);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 0, 0);
            btnLogout.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 604);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(232, 40);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "LOG OUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 152);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(60, 32);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "Title";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(12, 348);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(110, 32);
            lblCategory.TabIndex = 12;
            lblCategory.Text = "Category";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAuthor.Location = new Point(12, 247);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(87, 32);
            lblAuthor.TabIndex = 13;
            lblAuthor.Text = "Author";
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToOrderColumns = true;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(272, 171);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.Size = new Size(719, 297);
            dgvBooks.TabIndex = 7;
            dgvBooks.CellClick += dgvBooks_CellClick;
            dgvBooks.CellContentClick += dgvBooks_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(cbCategory);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(lblCategory);
            panel1.Controls.Add(lblAuthor);
            panel1.Controls.Add(txtAuthor);
            panel1.Location = new Point(0, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(275, 667);
            panel1.TabIndex = 15;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(57, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // cbCategory
            // 
            cbCategory.Font = new Font("Segoe UI", 20F);
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { " 📖 Fiction", "🔬 Science & Technology", "📜 History", "📘 Education / Reference", "💼 Business & Economics" });
            cbCategory.Location = new Point(12, 393);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(232, 45);
            cbCategory.TabIndex = 14;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(button1);
            panel2.Controls.Add(btnLoad);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnUpdate);
            panel2.Location = new Point(272, 529);
            panel2.Name = "panel2";
            panel2.Size = new Size(719, 133);
            panel2.TabIndex = 16;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSteelBlue;
            panel3.Location = new Point(272, -2);
            panel3.Name = "panel3";
            panel3.Size = new Size(719, 105);
            panel3.TabIndex = 17;
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Font = new Font("Segoe UI", 12F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(17, 42);
            button1.Name = "button1";
            button1.Size = new Size(170, 58);
            button1.TabIndex = 7;
            button1.Text = "ADD";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 661);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvBooks);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnLogout;
        private Label lblTitle;
        private Label lblCategory;
        private Label lblAuthor;
        private DataGridView dgvBooks;
        private Panel panel1;
        private ComboBox cbCategory;
        private Panel panel2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Button button1;
    }
}