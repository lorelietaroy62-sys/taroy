
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();

            // Display current date
            lblDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");

            // Load dashboard statistics
            LoadDashboardStatistics();

            // Connect dashboard buttons
            btnCustomers.Click += btnCustomers_Click;
            btnBarbers.Click += btnBarbers_Click;
            btnServices.Click += btnServices_Click;
            btnAppointments.Click += btnAppointments_Click;
            btnQueue.Click += btnQueue_Click;
            btnLogout.Click += btnLogout_Click;
        }

        // =====================================
        // LOAD DASHBOARD STATISTICS
        // =====================================
        private void LoadDashboardStatistics()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    // TOTAL CUSTOMERS
                    string customerQuery =
                        "SELECT COUNT(*) FROM customers";

                    using (MySqlCommand cmd =
                        new MySqlCommand(customerQuery, conn))
                    {
                        lblTotalCustomers.Text =
                            cmd.ExecuteScalar().ToString();
                    }

                    // TOTAL BARBERS
                    string barberQuery =
                        "SELECT COUNT(*) FROM barbers";

                    using (MySqlCommand cmd =
                        new MySqlCommand(barberQuery, conn))
                    {
                        lblTotalBarbers.Text =
                            cmd.ExecuteScalar().ToString();
                    }

                    // TODAY'S APPOINTMENTS
                    string appointmentQuery = @"
                        SELECT COUNT(*)
                        FROM appointments
                        WHERE appointment_date = CURDATE()
                        AND status <> 'Cancelled'";

                    using (MySqlCommand cmd =
                        new MySqlCommand(appointmentQuery, conn))
                    {
                        lblTodayAppointments.Text =
                            cmd.ExecuteScalar().ToString();
                    }

                    // WAITING QUEUE
                    string queueQuery = @"
                        SELECT COUNT(*)
                        FROM queues
                        WHERE queue_date = CURDATE()
                        AND status = 'Waiting'";

                    using (MySqlCommand cmd =
                        new MySqlCommand(queueQuery, conn))
                    {
                        lblWaitingQueue.Text =
                            cmd.ExecuteScalar().ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load dashboard statistics: "
                        + ex.Message,
                        "Dashboard Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // CUSTOMER MANAGEMENT
        // =====================================
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            FrmCustomers customers = new FrmCustomers();

            customers.ShowDialog();

            LoadDashboardStatistics();
        }

        // =====================================
        // BARBER MANAGEMENT
        // =====================================
        private void btnBarbers_Click(object sender, EventArgs e)
        {
            FrmBarbers barbers = new FrmBarbers();

            barbers.ShowDialog();

            LoadDashboardStatistics();
        }

        // =====================================
        // SERVICE MANAGEMENT
        // =====================================
        private void btnServices_Click(object sender, EventArgs e)
        {
            FrmServices services = new FrmServices();

            services.ShowDialog();

            LoadDashboardStatistics();
        }

        // =====================================
        // APPOINTMENT MANAGEMENT
        // =====================================
        private void btnAppointments_Click(object sender, EventArgs e)
        {
            FrmAppointments appointments = new FrmAppointments();

            appointments.ShowDialog();

            LoadDashboardStatistics();
        }

        // =====================================
        // QUEUE MANAGEMENT
        // =====================================
        private void btnQueue_Click(object sender, EventArgs e)
        {
            FrmQueue queue = new FrmQueue();

            queue.ShowDialog();

            LoadDashboardStatistics();
        }

        // =====================================
        // LOGOUT
        // =====================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();

                login.Show();

                this.Close();
            }
        }
    }
}
