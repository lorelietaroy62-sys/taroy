
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmAppointments : Form
    {
        private int selectedAppointmentID = 0;

        public FrmAppointments()
        {
            InitializeComponent();

            // Populate appointment statuses
            cmbAppointmentStatus.Items.Clear();
            cmbAppointmentStatus.Items.Add("Pending");
            cmbAppointmentStatus.Items.Add("Confirmed");
            cmbAppointmentStatus.Items.Add("Cancelled");
            cmbAppointmentStatus.Items.Add("Completed");
            cmbAppointmentStatus.Items.Add("No Show");
            cmbAppointmentStatus.SelectedIndex = 0;

            // Load dropdown information
            LoadCustomers();
            LoadBarbers();
            LoadServices();

            // Load appointment records
            LoadAppointments();

            // Connect buttons and DataGridView
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
        }

        // =====================================
        // LOAD CUSTOMERS
        // =====================================
        private void LoadCustomers()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT customer_id, full_name
                        FROM customers
                        ORDER BY full_name ASC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbCustomer.DataSource = table;
                        cmbCustomer.DisplayMember = "full_name";
                        cmbCustomer.ValueMember = "customer_id";
                        cmbCustomer.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load customers: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // LOAD ACTIVE BARBERS
        // =====================================
        private void LoadBarbers()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT barber_id, full_name
                        FROM barbers
                        WHERE status = 'Active'
                        ORDER BY full_name ASC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbBarber.DataSource = table;
                        cmbBarber.DisplayMember = "full_name";
                        cmbBarber.ValueMember = "barber_id";
                        cmbBarber.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load barbers: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // LOAD ACTIVE SERVICES
        // =====================================
        private void LoadServices()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT service_id, service_name
                        FROM services
                        WHERE status = 'Active'
                        ORDER BY service_name ASC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbService.DataSource = table;
                        cmbService.DisplayMember = "service_name";
                        cmbService.ValueMember = "service_id";
                        cmbService.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load services: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // LOAD APPOINTMENTS
        // =====================================
        private void LoadAppointments()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            a.appointment_id AS 'Appointment ID',
                            c.full_name AS 'Customer',
                            b.full_name AS 'Barber',
                            s.service_name AS 'Service',
                            a.appointment_date AS 'Appointment Date',
                            a.appointment_time AS 'Appointment Time',
                            a.status AS 'Status'
                        FROM appointments a
                        INNER JOIN customers c
                            ON a.customer_id = c.customer_id
                        INNER JOIN barbers b
                            ON a.barber_id = b.barber_id
                        INNER JOIN services s
                            ON a.service_id = s.service_id
                        ORDER BY
                            a.appointment_date DESC,
                            a.appointment_time DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvAppointments.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load appointments: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // VALIDATE INPUTS
        // =====================================
        private bool ValidateInputs()
        {
            if (cmbCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a customer.");
                cmbCustomer.Focus();
                return false;
            }

            if (cmbBarber.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a barber.");
                cmbBarber.Focus();
                return false;
            }

            if (cmbService.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a service.");
                cmbService.Focus();
                return false;
            }

            if (cmbAppointmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an appointment status.");
                cmbAppointmentStatus.Focus();
                return false;
            }

            DateTime appointmentDateTime =
                dtpAppointmentDate.Value.Date +
                dtpAppointmentTime.Value.TimeOfDay;

            if (appointmentDateTime < DateTime.Now &&
                cmbAppointmentStatus.Text != "Completed" &&
                cmbAppointmentStatus.Text != "Cancelled" &&
                cmbAppointmentStatus.Text != "No Show")
            {
                MessageBox.Show(
                    "Please select a future appointment date and time.",
                    "Invalid Appointment Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // =====================================
        // CHECK BARBER SCHEDULE CONFLICT
        // =====================================
        private bool HasScheduleConflict(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int barberID,
            int serviceID,
            DateTime startTime,
            int appointmentID)
        {
            string durationQuery = @"
                SELECT duration_minutes
                FROM services
                WHERE service_id = @serviceID";

            int duration;

            using (MySqlCommand durationCmd =
                new MySqlCommand(durationQuery, conn, transaction))
            {
                durationCmd.Parameters.AddWithValue(
                    "@serviceID", serviceID);

                object value = durationCmd.ExecuteScalar();

                if (value == null || value == DBNull.Value)
                    throw new Exception("Selected service was not found.");

                duration = Convert.ToInt32(value);
            }

            DateTime newEnd = startTime.AddMinutes(duration);

            string query = @"
                SELECT COUNT(*)
                FROM appointments a
                INNER JOIN services s
                    ON a.service_id = s.service_id
                WHERE a.barber_id = @barberID
                AND a.status NOT IN
                    ('Cancelled', 'Completed', 'No Show')
                AND TIMESTAMP(
                    a.appointment_date,
                    a.appointment_time
                ) < @newEnd
                AND DATE_ADD(
                    TIMESTAMP(
                        a.appointment_date,
                        a.appointment_time
                    ),
                    INTERVAL s.duration_minutes MINUTE
                ) > @newStart
                AND a.appointment_id <> @appointmentID";

            using (MySqlCommand cmd =
                new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@barberID", barberID);
                cmd.Parameters.AddWithValue("@newStart", startTime);
                cmd.Parameters.AddWithValue("@newEnd", newEnd);
                cmd.Parameters.AddWithValue(
                    "@appointmentID", appointmentID);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }

        // =====================================
        // ADD APPOINTMENT
        // =====================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            int customerID = Convert.ToInt32(
                cmbCustomer.SelectedValue);

            int barberID = Convert.ToInt32(
                cmbBarber.SelectedValue);

            int serviceID = Convert.ToInt32(
                cmbService.SelectedValue);

            DateTime appointmentDate =
                dtpAppointmentDate.Value.Date;

            TimeSpan appointmentTime =
                dtpAppointmentTime.Value.TimeOfDay;

            DateTime startTime =
                appointmentDate.Add(appointmentTime);

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction transaction =
                        conn.BeginTransaction())
                    {
                        if (cmbAppointmentStatus.Text != "Cancelled" &&
                            cmbAppointmentStatus.Text != "Completed" &&
                            cmbAppointmentStatus.Text != "No Show" &&
                            HasScheduleConflict(
                                conn, transaction, barberID,
                                serviceID, startTime, 0))
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "This barber already has an appointment "
                                + "during the selected time period.",
                                "Schedule Conflict",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        string query = @"
                            INSERT INTO appointments
                            (
                                customer_id,
                                barber_id,
                                service_id,
                                appointment_date,
                                appointment_time,
                                status
                            )
                            VALUES
                            (
                                @customerID,
                                @barberID,
                                @serviceID,
                                @appointmentDate,
                                @appointmentTime,
                                @status
                            )";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@customerID", customerID);

                            cmd.Parameters.AddWithValue(
                                "@barberID", barberID);

                            cmd.Parameters.AddWithValue(
                                "@serviceID", serviceID);

                            cmd.Parameters.AddWithValue(
                                "@appointmentDate", appointmentDate);

                            cmd.Parameters.AddWithValue(
                                "@appointmentTime", appointmentTime);

                            cmd.Parameters.AddWithValue(
                                "@status", cmbAppointmentStatus.Text);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                    MessageBox.Show(
                        "Appointment added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearFields();
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to add appointment: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // SELECT APPOINTMENT FROM TABLE
        // =====================================
        private void dgvAppointments_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvAppointments.Rows[e.RowIndex];

                selectedAppointmentID = Convert.ToInt32(
                    row.Cells["Appointment ID"].Value);

                SelectComboBoxItem(
                    cmbCustomer,
                    row.Cells["Customer"].Value.ToString());

                SelectComboBoxItem(
                    cmbBarber,
                    row.Cells["Barber"].Value.ToString());

                SelectComboBoxItem(
                    cmbService,
                    row.Cells["Service"].Value.ToString());

                dtpAppointmentDate.Value = Convert.ToDateTime(
                    row.Cells["Appointment Date"].Value);

                dtpAppointmentTime.Value = DateTime.Today.Add(
                    TimeSpan.Parse(
                        row.Cells["Appointment Time"].Value.ToString()));

                cmbAppointmentStatus.Text =
                    row.Cells["Status"].Value.ToString();
            }
        }

        // SELECT DROPDOWN ITEM
        private void SelectComboBoxItem(
            ComboBox comboBox, string name)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                DataRowView item =
                    comboBox.Items[i] as DataRowView;

                if (item != null &&
                    item[comboBox.DisplayMember].ToString() == name)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }

            comboBox.SelectedIndex = -1;
        }

        // =====================================
        // UPDATE APPOINTMENT
        // =====================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentID == 0)
            {
                MessageBox.Show(
                    "Please select an appointment from the table first.");

                return;
            }

            if (!ValidateInputs())
                return;

            int customerID = Convert.ToInt32(
                cmbCustomer.SelectedValue);

            int barberID = Convert.ToInt32(
                cmbBarber.SelectedValue);

            int serviceID = Convert.ToInt32(
                cmbService.SelectedValue);

            DateTime appointmentDate =
                dtpAppointmentDate.Value.Date;

            TimeSpan appointmentTime =
                dtpAppointmentTime.Value.TimeOfDay;

            DateTime startTime =
                appointmentDate.Add(appointmentTime);

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction transaction =
                        conn.BeginTransaction())
                    {
                        if (cmbAppointmentStatus.Text != "Cancelled" &&
                            cmbAppointmentStatus.Text != "Completed" &&
                            cmbAppointmentStatus.Text != "No Show" &&
                            HasScheduleConflict(
                                conn, transaction, barberID,
                                serviceID, startTime,
                                selectedAppointmentID))
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "This barber already has an appointment "
                                + "during the selected time period.",
                                "Schedule Conflict",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        string query = @"
                            UPDATE appointments
                            SET
                                customer_id = @customerID,
                                barber_id = @barberID,
                                service_id = @serviceID,
                                appointment_date = @appointmentDate,
                                appointment_time = @appointmentTime,
                                status = @status
                            WHERE appointment_id = @id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@customerID", customerID);

                            cmd.Parameters.AddWithValue(
                                "@barberID", barberID);

                            cmd.Parameters.AddWithValue(
                                "@serviceID", serviceID);

                            cmd.Parameters.AddWithValue(
                                "@appointmentDate", appointmentDate);

                            cmd.Parameters.AddWithValue(
                                "@appointmentTime", appointmentTime);

                            cmd.Parameters.AddWithValue(
                                "@status", cmbAppointmentStatus.Text);

                            cmd.Parameters.AddWithValue(
                                "@id", selectedAppointmentID);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                    MessageBox.Show(
                        "Appointment updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearFields();
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update appointment: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // DELETE APPOINTMENT
        // =====================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentID == 0)
            {
                MessageBox.Show(
                    "Please select an appointment from the table first.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DatabaseConnection db = new DatabaseConnection();

                using (MySqlConnection conn = db.GetConnection())
                {
                    try
                    {
                        conn.Open();

                        string query = @"
                            DELETE FROM appointments
                            WHERE appointment_id = @id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@id", selectedAppointmentID);

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show(
                            "Appointment deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ClearFields();
                        LoadAppointments();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(
                            "Unable to delete this appointment. "
                            + "It may already have a queue record.\n\n"
                            + ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // =====================================
        // CLEAR FIELDS
        // =====================================
        private void ClearFields()
        {
            cmbCustomer.SelectedIndex = -1;
            cmbBarber.SelectedIndex = -1;
            cmbService.SelectedIndex = -1;

            dtpAppointmentDate.Value = DateTime.Now.Date;
            dtpAppointmentTime.Value = DateTime.Now;

            cmbAppointmentStatus.SelectedIndex = 0;

            selectedAppointmentID = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // =====================================
        // YOUR ORIGINAL LABEL EVENTS
        // =====================================
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
