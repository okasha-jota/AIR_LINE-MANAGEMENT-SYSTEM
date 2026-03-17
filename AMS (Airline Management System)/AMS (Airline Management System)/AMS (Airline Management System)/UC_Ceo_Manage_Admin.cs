using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace AMS__Airline_Management_System_
{
    public partial class UC_Ceo_Manage_Admin: UserControl
    {
        //Connection string with the database
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Ceo_Manage_Admin()
        {
            InitializeComponent();
        }
        private void LoadAdmins()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT UserID, Username, Email, LastLogin FROM Users WHERE RoleID = 2",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
        private void ClearFields()
        {
            tbUserID.Clear();
            tbUsername.Clear();
            tbPassword.Clear();
            tbEmail.Clear();
        }

        private void UC_Ceo_Manage_Admin_Load(object sender, EventArgs e)
        {
            LoadAdmins();
        }

        private void addUser_Click(object sender, EventArgs e)
        {
            string hash = HashPassword(tbPassword.Text);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, RoleID, Email) " +
                    "VALUES (@Username, @PasswordHash, 2, @Email)", con);

                cmd.Parameters.AddWithValue("@Username", tbUsername.Text);
                cmd.Parameters.AddWithValue("@PasswordHash", hash);
                cmd.Parameters.AddWithValue("@Email", tbEmail.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAdmins();
            ClearFields();
        }

        private void updateUser_Click(object sender, EventArgs e)
        {
            string hash = HashPassword(tbPassword.Text);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET Username=@Username, PasswordHash=@PasswordHash, Email=@Email " +
                    "WHERE UserID=@UserID AND RoleID=2", con);

                cmd.Parameters.AddWithValue("@UserID", tbUserID.Text);
                cmd.Parameters.AddWithValue("@Username", tbUsername.Text);
                cmd.Parameters.AddWithValue("@PasswordHash", hash);
                cmd.Parameters.AddWithValue("@Email", tbEmail.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAdmins();
            ClearFields();
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
        "Are you sure you want to delete this admin?",
        "Confirm",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Users WHERE UserID=@UserID AND RoleID=2", con);

                    cmd.Parameters.AddWithValue("@UserID", tbUserID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadAdmins();
                ClearFields();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tbUserID.Text = dataGridView1.Rows[e.RowIndex].Cells["UserID"].Value.ToString();
                tbUsername.Text = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                tbEmail.Text = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            }
        }
    }
}
