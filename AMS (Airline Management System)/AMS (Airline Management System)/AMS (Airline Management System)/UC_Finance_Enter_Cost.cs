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
    public partial class UC_Finance_Enter_Cost: UserControl
    {

        int selectedFlightID = 0;
        decimal calculatedRevenue = 0;
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Finance_Enter_Cost()
        {
            InitializeComponent();
        }
        private bool TryGetCosts(out decimal fuel, out decimal salary)
        {
            fuel = 0;
            salary = 0;

            if (!decimal.TryParse(tbFuelExpense.Text, out fuel))
            {
                MessageBox.Show("Enter valid Fuel Expense");
                return false;
            }

            if (!decimal.TryParse(tbSalariesCost.Text, out salary))
            {
                MessageBox.Show("Enter valid Salaries Cost");
                return false;
            }

            return true;
        }

        private void LoadFlightsGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                F.FlightID,
                F.FlightCode,
                F.PassengersCount,
                F.TicketPrice,
                FC.FuelExpense,
                FC.SalariesCost,
                FC.TicketsRevenue,
                FC.ProfitOrLoss
            FROM Flights F
            LEFT JOIN Fuel_Cost FC ON F.FlightID = FC.FlightID";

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
        private void LoadFlightIDs()
        {
            cbFlightID.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT FlightID FROM Flights";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbFlightID.Items.Add(dr["FlightID"].ToString());
                }
            }
        }
        private void ClearFields()
        {
            cbFlightID.SelectedIndex = -1;
            tbFuelExpense.Clear();
            tbSalariesCost.Clear();
            lblTicketRevenue.Text = "0.00";
            selectedFlightID = 0;
        }

        private void UC_Finance_Enter_Cost_Load(object sender, EventArgs e)
        {
            LoadFlightsGrid();
            LoadFlightIDs();

            lblTicketRevenue.Text = "0.00";
        }

        private void cbFlightID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFlightID.SelectedItem == null)
                return;

            if (!int.TryParse(cbFlightID.SelectedItem.ToString(), out selectedFlightID))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT PassengersCount, TicketPrice
        FROM Flights
        WHERE FlightID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedFlightID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int passengers = Convert.ToInt32(dr["PassengersCount"]);
                    decimal ticketPrice = Convert.ToDecimal(dr["TicketPrice"]);

                    calculatedRevenue = passengers * ticketPrice;
                    lblTicketRevenue.Text = calculatedRevenue.ToString("0.00");
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cbFlightID.Text = row.Cells["FlightID"].Value.ToString();

                tbFuelExpense.Text = row.Cells["FuelExpense"].Value?.ToString();
                tbSalariesCost.Text = row.Cells["SalariesCost"].Value?.ToString();
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (selectedFlightID == 0)
            {
                MessageBox.Show("Select a flight first.");
                return;
            }

            if (!TryGetCosts(out decimal fuel, out decimal salary))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string checkQuery = "SELECT COUNT(*) FROM Fuel_Cost WHERE FlightID=@id";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@id", selectedFlightID);

                con.Open();
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Cost already exists for this flight. Use Update.");
                    return;
                }

                string insertQuery = @"
        INSERT INTO Fuel_Cost
        (FlightID, FuelExpense, SalariesCost, TicketsRevenue)
        VALUES
        (@id, @fuel, @salary, @revenue)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@id", selectedFlightID);
                cmd.Parameters.AddWithValue("@fuel", fuel);
                cmd.Parameters.AddWithValue("@salary", salary);
                cmd.Parameters.AddWithValue("@revenue", calculatedRevenue);

                cmd.ExecuteNonQuery();
            }

            LoadFlightsGrid();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedFlightID == 0)
            {
                MessageBox.Show("Select a flight first.");
                return;
            }

            if (!TryGetCosts(out decimal fuel, out decimal salary))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        UPDATE Fuel_Cost
        SET FuelExpense = @fuel,
            SalariesCost = @salary,
            TicketsRevenue = @revenue
        WHERE FlightID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@fuel", fuel);
                cmd.Parameters.AddWithValue("@salary", salary);
                cmd.Parameters.AddWithValue("@revenue", calculatedRevenue);
                cmd.Parameters.AddWithValue("@id", selectedFlightID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadFlightsGrid();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFlightID == 0)
            {
                MessageBox.Show("Select a flight first.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Fuel_Cost WHERE FlightID=@id", con);

                cmd.Parameters.AddWithValue("@id", selectedFlightID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadFlightsGrid();
            ClearFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFlightsGrid();
            ClearFields();
        }
    }
}
