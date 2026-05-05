namespace LibraryManagementSystem
{
    partial class borrow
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
            panel1 = new Panel();
            panel2 = new Panel();
            txtCategory = new TextBox();
            txtAuthor = new TextBox();
            txtTittle = new TextBox();
            btnReturn = new Button();
            txtLogout = new Button();
            btnRefresh = new Button();
            btnBorrow = new Button();
            panel3 = new Panel();
            button1 = new Button();
            txtSearch = new TextBox();
            dgvBorrowBooks = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowBooks).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 73);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(txtCategory);
            panel2.Controls.Add(txtAuthor);
            panel2.Controls.Add(txtTittle);
            panel2.Controls.Add(btnReturn);
            panel2.Controls.Add(txtLogout);
            panel2.Controls.Add(btnRefresh);
            panel2.Controls.Add(btnBorrow);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 73);
            panel2.Name = "panel2";
            panel2.Size = new Size(177, 377);
            panel2.TabIndex = 2;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(12, 153);
            txtCategory.Name = "txtCategory";
            txtCategory.ReadOnly = true;
            txtCategory.Size = new Size(151, 23);
            txtCategory.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(12, 124);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(151, 23);
            txtAuthor.TabIndex = 6;
            // 
            // txtTittle
            // 
            txtTittle.Location = new Point(12, 95);
            txtTittle.Name = "txtTittle";
            txtTittle.ReadOnly = true;
            txtTittle.Size = new Size(151, 23);
            txtTittle.TabIndex = 5;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.Teal;
            btnReturn.Location = new Point(25, 235);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(118, 37);
            btnReturn.TabIndex = 3;
            btnReturn.Text = "RETURN";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // txtLogout
            // 
            txtLogout.BackColor = Color.Teal;
            txtLogout.Location = new Point(96, 328);
            txtLogout.Name = "txtLogout";
            txtLogout.Size = new Size(75, 37);
            txtLogout.TabIndex = 2;
            txtLogout.Text = "LOGOUT";
            txtLogout.UseVisualStyleBackColor = false;
            txtLogout.Click += txtLogout_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Teal;
            btnRefresh.Location = new Point(12, 328);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(76, 37);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.Teal;
            btnBorrow.Location = new Point(25, 196);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(118, 33);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "BORROW";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 47, 47);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(dgvBorrowBooks);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(177, 73);
            panel3.Name = "panel3";
            panel3.Size = new Size(623, 377);
            panel3.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Location = new Point(26, 17);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "SEARCH";
            button1.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(133, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(478, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // dgvBorrowBooks
            // 
            dgvBorrowBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowBooks.Location = new Point(0, 55);
            dgvBorrowBooks.Name = "dgvBorrowBooks";
            dgvBorrowBooks.Size = new Size(623, 298);
            dgvBorrowBooks.TabIndex = 0;
            dgvBorrowBooks.CellContentClick += dgvBorrowBooks_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell", 17F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(234, 29);
            label1.TabIndex = 0;
            label1.Text = "BORROW /RETURN";
            // 
            // borrow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "borrow";
            Text = "borrow";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dgvBorrowBooks;
        private Button button1;
        private TextBox txtSearch;
        private Button btnReturn;
        private Button txtLogout;
        private Button btnRefresh;
        private Button btnBorrow;
        private TextBox txtCategory;
        private TextBox txtAuthor;
        private TextBox txtTittle;
        private Label label1;
    }
}