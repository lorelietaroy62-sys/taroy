
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmBarbers : Form
    {
        private int selectedBarberID = 0;

        public FrmBarbers()
        {
            InitializeComponent();

            // Populate status options
            cmbBarberStatus.Items.Clear();
            cmbBarberStatus.Items.Add("Active");
            cmbBarberStatus.Items.Add("Inactive");
            cmbBarberStatus.SelectedIndex = 0;

            // Load barber records
            LoadBarbers();

            // Connect button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            // Connect table event
            dgvBarbers.CellClick += dgvBarbers_CellClick;
        }

        // =====================================
        // LOAD BARBER RECORDS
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
                        SELECT
                            barber_id AS 'Barber ID',
                            full_name AS 'Full Name',
                            phone_number AS 'Phone Number',
                            status AS 'Status'
                        FROM barbers
                        ORDER BY barber_id DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvBarbers.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load barber records: " + ex.Message,
                        "Barber Management Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // ADD BARBER
        // =====================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtBarberName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the barber's full name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBarberName.Focus();
                return;
            }

            if (cmbBarberStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a barber status.",
                    "Required Field",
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
                        INSERT INTO barbers
                        (full_name, phone_number, status)
                        VALUES
                        (@name, @phone, @status)";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtBarberName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@phone", txtBarberPhone.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@status", cmbBarberStatus.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Barber added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearFields();
                    LoadBarbers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to add barber: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // SELECT BARBER FROM DATAGRIDVIEW
        // =====================================
        private void dgvBarbers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBarbers.Rows[e.RowIndex];

                selectedBarberID = Convert.ToInt32(
                    row.Cells["Barber ID"].Value);

                txtBarberName.Text =
                    row.Cells["Full Name"].Value.ToString();

                txtBarberPhone.Text =
                    row.Cells["Phone Number"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Phone Number"].Value.ToString();

                cmbBarberStatus.Text =
                    row.Cells["Status"].Value.ToString();
            }
        }

        // =====================================
        // UPDATE BARBER
        // =====================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBarberID == 0)
            {
                MessageBox.Show(
                    "Please select a barber from the table first.",
                    "No Barber Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (txtBarberName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the barber's full name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBarberName.Focus();
                return;
            }

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        UPDATE barbers
                        SET
                            full_name = @name,
                            phone_number = @phone,
                            status = @status
                        WHERE barber_id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtBarberName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@phone", txtBarberPhone.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@status", cmbBarberStatus.Text);

                        cmd.Parameters.AddWithValue(
                            "@id", selectedBarberID);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Barber updated successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearFields();
                            LoadBarbers();
                        }
                        else
                        {
                            MessageBox.Show(
                                "No barber record was updated.",
                                "Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update barber: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // DELETE BARBER
        // =====================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBarberID == 0)
            {
                MessageBox.Show(
                    "Please select a barber from the table first.",
                    "No Barber Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this barber?",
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
                            DELETE FROM barbers
                            WHERE barber_id = @id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@id", selectedBarberID);

                            int deleted = cmd.ExecuteNonQuery();

                            if (deleted > 0)
                            {
                                MessageBox.Show(
                                    "Barber deleted successfully!",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                ClearFields();
                                LoadBarbers();
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(
                            "Unable to delete this barber. The barber may have existing schedules or appointments.\n\n"
                            + ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // =====================================
        // CLEAR INPUT FIELDS
        // =====================================
        private void ClearFields()
        {
            txtBarberName.Clear();
            txtBarberPhone.Clear();

            cmbBarberStatus.SelectedIndex = 0;

            selectedBarberID = 0;

            txtBarberName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
