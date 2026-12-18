
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmQueue : Form
    {
        private int selectedQueueID = 0;

        public FrmQueue()
        {
            InitializeComponent();

            // Queue status options
            cmbQueueStatus.Items.Clear();
            cmbQueueStatus.Items.Add("Waiting");
            cmbQueueStatus.Items.Add("Called");
            cmbQueueStatus.Items.Add("In Service");
            cmbQueueStatus.Items.Add("Completed");
            cmbQueueStatus.Items.Add("Skipped");

            cmbQueueStatus.SelectedIndex = 0;

            // Connect buttons and events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            dgvQueue.CellClick += dgvQueue_CellClick;

            cmbAppointment.SelectedIndexChanged +=
                cmbAppointment_SelectedIndexChanged;

            // Load database records
            LoadAppointments();
            LoadQueue();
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
                            a.appointment_id,
                            CONCAT(
                                'Appointment #',
                                a.appointment_id,
                                ' - ',
                                c.full_name,
                                ' - ',
                                DATE_FORMAT(a.appointment_date, '%M %d, %Y')
                            ) AS appointment_details,
                            a.appointment_date
                        FROM appointments a
                        INNER JOIN customers c
                            ON a.customer_id = c.customer_id
                        WHERE a.status <> 'Cancelled'
                        ORDER BY a.appointment_date DESC,
                                 a.appointment_time ASC";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    cmbAppointment.DataSource = null;
                    cmbAppointment.DisplayMember =
                        "appointment_details";
                    cmbAppointment.ValueMember =
                        "appointment_id";
                    cmbAppointment.DataSource = dt;
                    cmbAppointment.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load appointments: " + ex.Message,
                        "Queue Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // SET QUEUE DATE FROM APPOINTMENT
        // =====================================
        private void cmbAppointment_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbAppointment.SelectedItem is DataRowView row)
            {
                if (row["appointment_date"] != DBNull.Value)
                {
                    dtpQueueDate.Value =
                        Convert.ToDateTime(row["appointment_date"]);
                }
            }
        }

        // =====================================
        // LOAD QUEUE RECORDS
        // =====================================
        private void LoadQueue()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            q.queue_id,
                            q.appointment_id,
                            q.queue_number,
                            c.full_name AS Customer,
                            b.full_name AS Barber,
                            s.service_name AS Service,
                            q.queue_date AS `Queue Date`,
                            q.status AS `Queue Status`
                        FROM queues q
                        INNER JOIN appointments a
                            ON q.appointment_id = a.appointment_id
                        INNER JOIN customers c
                            ON a.customer_id = c.customer_id
                        INNER JOIN barbers b
                            ON a.barber_id = b.barber_id
                        INNER JOIN services s
                            ON a.service_id = s.service_id
                        ORDER BY q.queue_date DESC,
                                 q.queue_number ASC";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvQueue.DataSource = dt;

                    if (dgvQueue.Columns["queue_id"] != null)
                    {
                        dgvQueue.Columns["queue_id"].Visible = false;
                    }

                    if (dgvQueue.Columns["appointment_id"] != null)
                    {
                        dgvQueue.Columns["appointment_id"].Visible = false;
                    }

                    dgvQueue.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load queue records: " + ex.Message,
                        "Queue Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // ADD TO QUEUE
        // =====================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbAppointment.SelectedValue == null ||
                cmbAppointment.SelectedValue is DataRowView)
            {
                MessageBox.Show(
                    "Please select an appointment.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbQueueStatus.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a queue status.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int appointmentID =
                Convert.ToInt32(cmbAppointment.SelectedValue);

            DateTime queueDate = dtpQueueDate.Value.Date;

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                using (MySqlTransaction transaction =
                    conn.BeginTransaction())
                {
                    try
                    {
                        // Check if appointment already has a queue
                        string checkQuery = @"
                            SELECT COUNT(*)
                            FROM queues
                            WHERE appointment_id = @appointmentID";

                        using (MySqlCommand checkCmd =
                            new MySqlCommand(checkQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue(
                                "@appointmentID", appointmentID);

                            int existingQueue =
                                Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (existingQueue > 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "This appointment already has a queue number.",
                                    "Duplicate Queue",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // Generate next queue number for selected date
                        string numberQuery = @"
                            SELECT COALESCE(MAX(queue_number), 0) + 1
                            FROM queues
                            WHERE queue_date = @queueDate";

                        int nextQueueNumber;

                        using (MySqlCommand numberCmd =
                            new MySqlCommand(numberQuery, conn, transaction))
                        {
                            numberCmd.Parameters.AddWithValue(
                                "@queueDate", queueDate);

                            nextQueueNumber =
                                Convert.ToInt32(numberCmd.ExecuteScalar());
                        }

                        // Insert queue record
                        string insertQuery = @"
                            INSERT INTO queues
                            (appointment_id, queue_date, queue_number, status)
                            VALUES
                            (@appointmentID, @queueDate,
                             @queueNumber, @status)";

                        using (MySqlCommand cmd =
                            new MySqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@appointmentID", appointmentID);

                            cmd.Parameters.AddWithValue(
                                "@queueDate", queueDate);

                            cmd.Parameters.AddWithValue(
                                "@queueNumber", nextQueueNumber);

                            cmd.Parameters.AddWithValue(
                                "@status", cmbQueueStatus.Text);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        txtQueueNumber.Text =
                            nextQueueNumber.ToString();

                        MessageBox.Show(
                            "Queue added successfully!\nQueue Number: "
                            + nextQueueNumber,
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        LoadQueue();
                        LoadAppointments();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Transaction may already be completed.
                        }

                        MessageBox.Show(
                            "Unable to add queue: " + ex.Message,
                            "Queue Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // =====================================
        // SELECT QUEUE RECORD
        // =====================================
        private void dgvQueue_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvQueue.Rows[e.RowIndex];

            selectedQueueID =
                Convert.ToInt32(row.Cells["queue_id"].Value);

            int appointmentID =
                Convert.ToInt32(row.Cells["appointment_id"].Value);

            txtQueueNumber.Text =
                row.Cells["queue_number"].Value.ToString();

            // Select matching appointment
            cmbAppointment.SelectedValue = appointmentID;

            dtpQueueDate.Value =
                Convert.ToDateTime(row.Cells["Queue Date"].Value);

            cmbQueueStatus.Text =
                row.Cells["Queue Status"].Value.ToString();
        }

        // =====================================
        // UPDATE QUEUE STATUS
        // =====================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedQueueID == 0)
            {
                MessageBox.Show(
                    "Please select a queue record first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbQueueStatus.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a queue status.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        UPDATE queues
                        SET status = @status
                        WHERE queue_id = @queueID";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbQueueStatus.Text);

                        cmd.Parameters.AddWithValue(
                            "@queueID", selectedQueueID);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Queue status updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadQueue();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update queue: " + ex.Message,
                        "Queue Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // DELETE QUEUE
        // =====================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedQueueID == 0)
            {
                MessageBox.Show(
                    "Please select a queue record first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this queue record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        DELETE FROM queues
                        WHERE queue_id = @queueID";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@queueID", selectedQueueID);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Queue record deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadQueue();
                    LoadAppointments();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to delete queue: " + ex.Message,
                        "Queue Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // CLEAR FIELDS
        // =====================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedQueueID = 0;

            cmbAppointment.SelectedIndex = -1;

            txtQueueNumber.Clear();

            dtpQueueDate.Value = DateTime.Today;

            cmbQueueStatus.SelectedIndex = 0;

            dgvQueue.ClearSelection();
        }
    }
}
