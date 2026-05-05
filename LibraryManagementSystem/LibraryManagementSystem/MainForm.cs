using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MainForm : Form
    {
        int selectedID = 0;
        string userRole;


        public MainForm()
        {
            InitializeComponent();
        }


        public MainForm(string role)
        {
            InitializeComponent();

            userRole = role;

            ApplyRolePermissions();

            LoadBooks();
        }


        private void ApplyRolePermissions()
        {
            if (userRole == "User")
            {

                btnUpdate.Visible = false;
                btnDelete.Visible = false;
            }
        }


        public void LoadBooks()

        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM books";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBooks.DataSource = dt;
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "INSERT INTO books(title,author,category) VALUES(@title,@author,@category)";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@category", cbCategory.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Added");
            LoadBooks();
            ClearFields();
        }


        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedID = Convert.ToInt32(dgvBooks.Rows[e.RowIndex].Cells[0].Value);
                txtTitle.Text = dgvBooks.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtAuthor.Text = dgvBooks.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbCategory.Text = dgvBooks.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "UPDATE books SET title=@title, author=@author, category=@category WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@category", cbCategory.Text);
                cmd.Parameters.AddWithValue("@id", selectedID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Updated");
            LoadBooks();
            ClearFields();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM books WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", selectedID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Deleted");
            LoadBooks();
            ClearFields();
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM books WHERE title LIKE @search OR author LIKE @search OR category LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBooks.DataSource = dt;
            }
        }


        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            cbCategory.SelectedIndex = -1;
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            HomePage home = new HomePage();
            home.ShowDialog();
            this.Close();

        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            Books home = new Books();
            home.ShowDialog();
            this.Close();
        }

        private void btnBarrow_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Pumili muna ng book");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                // check status
                string checkQuery = "SELECT status FROM books WHERE id=@id";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@id", selectedID);

                string status = checkCmd.ExecuteScalar()?.ToString();

                if (status == "Borrowed")
                {
                    MessageBox.Show("Hindi available ang book (Already Borrowed)");
                    return;
                }

                // update to borrowed
                string query = "UPDATE books SET status='Borrowed' WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedID);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Borrowed Successfully");
            LoadBooks();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Pumili muna ng book");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "UPDATE books SET status='Available' WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Returned Successfully");
            LoadBooks();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "INSERT INTO books(title,author,category) VALUES(@title,@author,@category)";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@category", cbCategory.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Added");
            LoadBooks();
            ClearFields();
        }
    }
}