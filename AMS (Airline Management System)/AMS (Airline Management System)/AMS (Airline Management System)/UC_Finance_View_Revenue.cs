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
    public partial class UC_Finance_View_Revenue: UserControl
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Finance_View_Revenue()
        {
            InitializeComponent();
        }
        private void LoadFlightsCombo()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT FlightID FROM Flights ORDER BY FlightID", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow row = dt.NewRow();
                row["FlightID"] = DBNull.Value; // For "All"
                dt.Rows.InsertAt(row, 0);

                cbFlight.DataSource = dt;
                cbFlight.DisplayMember = "FlightID";
                cbFlight.ValueMember = "FlightID";
                cbFlight.SelectedIndex = 0;
            }
        }
        private void LoadRevenueData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT 
            f.FlightID,
            f.FlightCode,
            CAST(f.DepartureTime AS DATE) AS FlightDate,
            f.PassengersCount,
            f.TicketPrice,
            fc.TicketsRevenue,
            fc.FuelExpense,
            fc.SalariesCost,
            fc.ProfitOrLoss
        FROM Flights f
        INNER JOIN Fuel_Cost fc ON f.FlightID = fc.FlightID
        WHERE 1 = 1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                // ✈️ Flight filter
                if (cbFlight.SelectedValue != null && cbFlight.SelectedValue != DBNull.Value)
                {
                    query += " AND f.FlightID = @flightID";
                    cmd.Parameters.AddWithValue("@flightID", cbFlight.SelectedValue);
                }

                // 📅 From date only
                if (dateTimePickerFrom.Checked && !dateTimePickerTo.Checked)
                {
                    query += " AND CAST(f.DepartureTime AS DATE) >= @from";
                    cmd.Parameters.AddWithValue("@from", dateTimePickerFrom.Value.Date);
                }

                // 📅 To date only
                if (!dateTimePickerFrom.Checked && dateTimePickerTo.Checked)
                {
                    query += " AND CAST(f.DepartureTime AS DATE) <= @to";
                    cmd.Parameters.AddWithValue("@to", dateTimePickerTo.Value.Date);
                }

                // 📅 From + To
                if (dateTimePickerFrom.Checked && dateTimePickerTo.Checked)
                {
                    query += " AND CAST(f.DepartureTime AS DATE) BETWEEN @from AND @to";
                    cmd.Parameters.AddWithValue("@from", dateTimePickerFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@to", dateTimePickerTo.Value.Date);
                }

                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
                CalculateSummary(dt);
            }
        }
        private void CalculateSummary(DataTable dt)
        {
            decimal totalRevenue = 0;
            decimal totalCost = 0;
            decimal netProfit = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalRevenue += Convert.ToDecimal(row["TicketsRevenue"]);
                totalCost += Convert.ToDecimal(row["FuelExpense"]) +
                             Convert.ToDecimal(row["SalariesCost"]);
                netProfit += Convert.ToDecimal(row["ProfitOrLoss"]);
            }

            lblTotalRevenue.Text = $"Total Revenue: {totalRevenue:N2}";
            lblTotalCost.Text = $"Total Cost: {totalCost:N2}";
            lblNetProfit.Text = $"Net Profit/Loss: {netProfit:N2}";
        }

        private void UC_Finance_View_Revenue_Load(object sender, EventArgs e)
        {
            LoadFlightsCombo();
            LoadRevenueData(); // Load ALL data by default
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            LoadRevenueData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cbFlight.SelectedIndex = 0;
            dateTimePickerFrom.Checked = false;
            dateTimePickerTo.Checked = false;
            LoadRevenueData();
        }
    }
}
