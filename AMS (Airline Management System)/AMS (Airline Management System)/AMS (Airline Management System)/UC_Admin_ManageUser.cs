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

namespace AMS__Airline_Management_System_
{
    public partial class UC_Admin_ManageUser: UserControl
    {
        int selectedUserID;
        //Connection string with the database
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        private void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT U.UserID, U.Username, U.Email, R.RoleName FROM Users U INNER JOIN Roles R ON U.RoleID = R.RoleID WHERE R.RoleName IN ('Manager', 'Finance')";


                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private int GetRoleIDFromDB(string roleName)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT RoleID FROM Roles WHERE RoleName = @RoleName";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RoleName", roleName);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        private int GetRoleID()
        {
            if (rbManager.Checked)
                return GetRoleIDFromDB("Manager");

            if (rbFinance.Checked)
                return GetRoleIDFromDB("Finance");

            return 0;
        }
        private void ClearFields()
        {
            tbUsername.Clear();
            tbPassword.Clear();
            tbEmail.Clear();
            rbManager.Checked = false;
            rbFinance.Checked = false;
            selectedUserID = 0;
        }
        public UC_Admin_ManageUser()
        {
            InitializeComponent();
        }

        private void UC_Admin_ManageUser_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void addUser_Click(object sender, EventArgs e)
        {

            if (GetRoleID() == 0)
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        INSERT INTO Users (Username, PasswordHash, RoleID, Email)
        VALUES (@Username, @Password, @RoleID, @Email)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", tbUsername.Text);
                cmd.Parameters.AddWithValue("@Password", tbPassword.Text); // hash later
                cmd.Parameters.AddWithValue("@RoleID", GetRoleID());
                cmd.Parameters.AddWithValue("@Email", tbEmail.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadUsers();
            ClearFields();
            MessageBox.Show("User added successfully");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);
                tbUsername.Text = row.Cells["Username"].Value.ToString();
                tbEmail.Text = row.Cells["Email"].Value.ToString();

                string role = row.Cells["RoleName"].Value.ToString();
                rbManager.Checked = role == "Manager";
                rbFinance.Checked = role == "Finance";
            }
        }

        private void updateUser_Click(object sender, EventArgs e)
        {
            if (selectedUserID == 0) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        UPDATE Users
        SET Username=@Username,
            PasswordHash=@Password,
            RoleID=@RoleID,
            Email=@Email
        WHERE UserID=@UserID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", tbUsername.Text);
                cmd.Parameters.AddWithValue("@Password", tbPassword.Text);
                cmd.Parameters.AddWithValue("@RoleID", GetRoleID());
                cmd.Parameters.AddWithValue("@Email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@UserID", selectedUserID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadUsers();
            ClearFields();
            MessageBox.Show("User updated successfully");
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            if (selectedUserID == 0) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Users WHERE UserID=@UserID", con);

                cmd.Parameters.AddWithValue("@UserID", selectedUserID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadUsers();
            ClearFields();
            MessageBox.Show("User deleted successfully");
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
            ClearFields();
        }
    }
}
