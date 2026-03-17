using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMS__Airline_Management_System_
{
    public partial class LoginForm: Form
    {
        //Connection string with the database
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (userName.Text.Trim() == "" || userPass.Text.Trim() == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string query = @"
                    SELECT U.RoleID, R.RoleName
                    FROM Users U
                    INNER JOIN Roles R ON U.RoleID = R.RoleID
                    WHERE U.Username = @username
                    AND U.PasswordHash = @password";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@username", userName.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", userPass.Text.Trim());

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        int roleId = Convert.ToInt32(dr["RoleID"]);
                        dr.Close();

                        // Update Last Login
                        SqlCommand updateCmd = new SqlCommand(
                            "UPDATE Users SET LastLogin = GETDATE() WHERE Username = @username", con);
                        updateCmd.Parameters.AddWithValue("@username", userName.Text.Trim());
                        updateCmd.ExecuteNonQuery();

                        this.Hide();

                        switch (roleId)
                        {
                            case 1:
                                new CEOform().Show();
                                break;
                            case 2:
                                new Adminform().Show();
                                break;
                            case 3:
                                new Managerform().Show();
                                break;
                            case 4:
                                new Financeform().Show();
                                break;
                            default:
                                MessageBox.Show("Role not recognized");
                                this.Show();
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Login Error: " + ex.Message);
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            userPass.PasswordChar = '*';
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit the application?",
        "Exit Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
