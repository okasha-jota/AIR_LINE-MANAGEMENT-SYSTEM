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
    public partial class UC_Admin_Generate_Report: UserControl
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Airline_MS;Integrated Security=True";
        public UC_Admin_Generate_Report()
        {
            InitializeComponent();
            LoadAircraftRegistrations();
        }
        private void LoadAircraftRegistrations()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT AircraftID, RegistrationNo FROM Aircraft";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbAircraft.DataSource = dt;
                cbAircraft.DisplayMember = "RegistrationNo"; // shown to admin
                cbAircraft.ValueMember = "AircraftID";       // used internally
                cbAircraft.SelectedIndex = -1;
            }
        }
        private void UC_Admin_Generate_Report_Load(object sender, EventArgs e)
        {
            LoadAircraftRegistrations();
        }

        private void btnFlightsCountByDate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT
            COUNT(*) OVER() AS FlightCount,
            A.RegistrationNo,
            DA.Name AS DepartureAirport,
            AA.Name AS ArrivalAirport,
            F.DepartureTime,
            F.ArrivalTime,
            CAST(ISNULL(FC.TicketsRevenue, 0) / NULLIF(F.TicketPrice, 0) AS INT) AS PassengersOnBoard
        FROM Flights F
        INNER JOIN Aircraft A ON F.AircraftID = A.AircraftID
        INNER JOIN Airport DA ON F.DepartureAirportID = DA.AirportID
        INNER JOIN Airport AA ON F.ArrivalAirportID = AA.AirportID
        LEFT JOIN Fuel_Cost FC ON F.FlightID = FC.FlightID
        WHERE 1 = 1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                // Aircraft filter (Registration Number)
                if (cbAircraft.SelectedIndex != -1)
                {
                    query += " AND F.AircraftID = @AircraftID";
                    cmd.Parameters.AddWithValue("@AircraftID", cbAircraft.SelectedValue);
                }

                // Date filter
                if (dtpStart.Checked || dtpEnd.Checked)
                {
                    query += @" AND CAST(F.DepartureTime AS DATE)
                BETWEEN @FromDate AND @ToDate";

                    cmd.Parameters.AddWithValue("@FromDate", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtpEnd.Value.Date);
                }


                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewReport.DataSource = dt;
            }
        }

        

        private void btnProfitLossByDate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT
            A.RegistrationNo,
            F.FlightCode,
            FC.FuelExpense,
            FC.SalariesCost,
            FC.TicketsRevenue,
            FC.ProfitOrLoss
        FROM Fuel_Cost FC
        INNER JOIN Flights F ON FC.FlightID = F.FlightID
        INNER JOIN Aircraft A ON F.AircraftID = A.AircraftID
        WHERE 1 = 1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                // Aircraft filter
                if (cbAircraft.SelectedIndex != -1)
                {
                    query += " AND F.AircraftID = @AircraftID";
                    cmd.Parameters.AddWithValue("@AircraftID", cbAircraft.SelectedValue);
                }

                // Date filter
                if (dtpStart.Checked || dtpEnd.Checked)
                {
                    query += @" AND CAST(F.DepartureTime AS DATE)
                BETWEEN @FromDate AND @ToDate";

                    cmd.Parameters.AddWithValue("@FromDate", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtpEnd.Value.Date);
                }


                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewReport.DataSource = dt;
            }
        }

        

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridViewReport.DataSource = null;
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
            cbAircraft.SelectedIndex = -1;
        }
    }
}
