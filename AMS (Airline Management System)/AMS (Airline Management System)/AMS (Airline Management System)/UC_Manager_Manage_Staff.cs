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
    public partial class UC_Manager_Manage_Staff: UserControl
    {
        int selectedCrewID = 0;
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Manager_Manage_Staff()
        {
            InitializeComponent();
        }
        private void ClearFields()
        {
            tbFullName.Clear();
            tbPhone.Clear();
            tbEmail.Clear();
            cbRole.SelectedIndex = -1;
            cbExperience.SelectedIndex = -1;
            rbActive.Checked = false;
            rbOnLeave.Checked = false;
            selectedCrewID = 0;
        }
        private void LoadRoles()
        {
            cbRole.Items.Clear();
            cbRole.Items.Add("Pilot");
            cbRole.Items.Add("Co-Pilot");
            cbRole.Items.Add("Cabin Crew");
            cbRole.Items.Add("Engineer");
        }

        private void LoadExperienceLevels()
        {
            cbExperience.Items.Clear();
            cbExperience.Items.Add("Senior");
            cbExperience.Items.Add("Intermediate");
            cbExperience.Items.Add("Junior");
        }
        private void LoadStaffGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                CrewID,
                FullName,
                Role,
                ExperienceLevel,
                PhoneNo,
                Email,
                Status
            FROM Crew";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void UC_Manager_Manage_Staff_Load(object sender, EventArgs e)
        {
            LoadRoles();
            LoadExperienceLevels();
            LoadStaffGrid();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (cbRole.SelectedIndex == -1 ||
        cbExperience.SelectedIndex == -1 ||
        (!rbActive.Checked && !rbOnLeave.Checked))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            string status = rbActive.Checked ? "Active" : "On Leave";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO Crew
            (FullName, Role, ExperienceLevel, PhoneNo, Email, Status)
            VALUES
            (@name, @role, @exp, @phone, @email, @status)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", tbFullName.Text);
                cmd.Parameters.AddWithValue("@role", cbRole.Text);
                cmd.Parameters.AddWithValue("@exp", cbExperience.Text);
                cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@status", status);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadStaffGrid();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCrewID == 0)
                return;

            string status = rbActive.Checked ? "Active" : "On Leave";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Crew
            SET FullName=@name,
                Role=@role,
                ExperienceLevel=@exp,
                PhoneNo=@phone,
                Email=@email,
                Status=@status
            WHERE CrewID=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", tbFullName.Text);
                cmd.Parameters.AddWithValue("@role", cbRole.Text);
                cmd.Parameters.AddWithValue("@exp", cbExperience.Text);
                cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", selectedCrewID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadStaffGrid();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCrewID == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Delete selected staff?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Crew WHERE CrewID=@id", con);

                cmd.Parameters.AddWithValue("@id", selectedCrewID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadStaffGrid();
            ClearFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStaffGrid();
            ClearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedCrewID = Convert.ToInt32(row.Cells["CrewID"].Value);
                tbFullName.Text = row.Cells["FullName"].Value.ToString();
                tbPhone.Text = row.Cells["PhoneNo"].Value.ToString();
                tbEmail.Text = row.Cells["Email"].Value.ToString();
                cbRole.Text = row.Cells["Role"].Value.ToString();
                cbExperience.Text = row.Cells["ExperienceLevel"].Value.ToString();

                string status = row.Cells["Status"].Value.ToString();
                rbActive.Checked = status == "Active";
                rbOnLeave.Checked = status == "On Leave";
            }
        }
    }
}
