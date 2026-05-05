namespace LibraryManagementSystem
{
    partial class BookHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookHistory));
            panel1 = new Panel();
            btnPublish = new Button();
            btnBooks = new Button();
            btnHome = new Button();
            label1 = new Label();
            btnSearch = new Button();
            txtSearch = new TextBox();
            dgvHistory = new DataGridView();
            btnRefresh = new Button();
            button3 = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(btnPublish);
            panel1.Controls.Add(btnBooks);
            panel1.Controls.Add(btnHome);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1092, 84);
            panel1.TabIndex = 0;
            // 
            // btnPublish
            // 
            btnPublish.BackColor = Color.FromArgb(116, 198, 157);
            btnPublish.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnPublish.ForeColor = Color.FromArgb(15, 255, 255, 255);
            btnPublish.Location = new Point(689, 21);
            btnPublish.Name = "btnPublish";
            btnPublish.Size = new Size(111, 44);
            btnPublish.TabIndex = 3;
            btnPublish.Text = "Publish";
            btnPublish.UseVisualStyleBackColor = false;
            btnPublish.Click += btnPublish_Click;
            // 
            // btnBooks
            // 
            btnBooks.BackColor = Color.FromArgb(116, 198, 157);
            btnBooks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnBooks.ForeColor = Color.White;
            btnBooks.Location = new Point(524, 21);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(111, 44);
            btnBooks.TabIndex = 2;
            btnBooks.Text = "Books";
            btnBooks.UseVisualStyleBackColor = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(116, 198, 157);
            btnHome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(367, 21);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(111, 44);
            btnHome.TabIndex = 1;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(24, 21);
            label1.Name = "label1";
            label1.Size = new Size(313, 50);
            label1.TabIndex = 2;
            label1.Text = "BOOKS HISTORY";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkGreen;
            btnSearch.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(26, 106);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(111, 42);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(143, 106);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(472, 42);
            txtSearch.TabIndex = 11;
            // 
            // dgvHistory
            // 
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(34, 156);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.Size = new Size(583, 277);
            dgvHistory.TabIndex = 12;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkGreen;
            btnRefresh.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(47, 439);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(111, 42);
            btnRefresh.TabIndex = 14;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 192, 0);
            button3.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(491, 439);
            button3.Name = "button3";
            button3.Size = new Size(111, 42);
            button3.TabIndex = 15;
            button3.Text = "Close";
            button3.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(634, 106);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(445, 404);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // BookHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 41, 55);
            ClientSize = new Size(1091, 522);
            Controls.Add(pictureBox1);
            Controls.Add(button3);
            Controls.Add(btnRefresh);
            Controls.Add(dgvHistory);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlLight;
            Name = "BookHistory";
            Text = "BookHistory";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnHome;
        private Button btnBooks;
        private Button btnPublish;
        private Button btnSearch;
        private TextBox txtSearch;
        private DataGridView dgvHistory;
        private Button btnRefresh;
        private Button button3;
        private PictureBox pictureBox1;
    }
}