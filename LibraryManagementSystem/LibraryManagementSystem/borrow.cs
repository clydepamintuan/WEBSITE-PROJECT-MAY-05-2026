using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class borrow : Form
    {
        int selectedID = 0;
        public borrow()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT id, title, author, category, status, borrower FROM books";

                MySqlDataAdapter da = new MySqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBorrowBooks.DataSource = dt;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
        SELECT id, title, author, category, status, borrower 
        FROM books 
        WHERE title LIKE @search 
        OR author LIKE @search 
        OR category LIKE @search 
        OR status LIKE @search 
        OR borrower LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBorrowBooks.DataSource = dt;
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Please select a book");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string check = "SELECT status FROM books WHERE id=@id";
                MySqlCommand checkCmd = new MySqlCommand(check, con);
                checkCmd.Parameters.AddWithValue("@id", selectedID);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Book not found");
                    return;
                }

                if (result.ToString() == "Borrowed")
                {
                    MessageBox.Show("Already borrowed");
                    return;
                }

                string query = @"
        UPDATE books 
        SET status='Borrowed', borrower=@borrower 
        WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedID);

                // ✅ THIS IS THE IMPORTANT PART
                cmd.Parameters.AddWithValue("@borrower", Login.currentUser);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Borrowed Successfully");

            LoadBooks();
            ClearFields();

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Please select a book from the list");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
        UPDATE books 
        SET status='Available', borrower=NULL 
        WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Returned Successfully!");

            LoadBooks();
            ClearFields();
        }

        private void ClearFields()
        {
            txtTittle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtSearch.Clear();
            selectedID = 0;
        }



        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
            ClearFields();
        }

        private void txtSearch1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvBorrowBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedID = Convert.ToInt32(dgvBorrowBooks.Rows[e.RowIndex].Cells[0].Value);

                txtTittle.Text = dgvBorrowBooks.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtAuthor.Text = dgvBorrowBooks.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtCategory.Text = dgvBorrowBooks.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void txtLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Are you sure you want to logout?",
       "Logout",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }
    }
}

