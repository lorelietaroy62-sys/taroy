
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmServices : Form
    {
        private int selectedServiceID = 0;

        public FrmServices()
        {
            InitializeComponent();

            // Populate the status ComboBox
            cmbServiceStatus.Items.Clear();
            cmbServiceStatus.Items.Add("Active");
            cmbServiceStatus.Items.Add("Inactive");
            cmbServiceStatus.SelectedIndex = 0;

            // Load existing services
            LoadServices();

            // Connect button and table events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvServices.CellClick += dgvServices_CellClick;
        }

        // DISPLAY SERVICES
        private void LoadServices()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            service_id AS 'Service ID',
                            service_name AS 'Service Name',
                            description AS 'Description',
                            price AS 'Price',
                            duration_minutes AS 'Duration (Minutes)',
                            status AS 'Status'
                        FROM services
                        ORDER BY service_id DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvServices.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load services: " + ex.Message,
                        "Service Management Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // VALIDATE INPUT
        private bool ValidateInputs()
        {
            if (txtServiceName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the service name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtServiceName.Focus();
                return false;
            }

            decimal price;

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price) || price < 0)
            {
                MessageBox.Show(
                    "Please enter a valid price (zero or greater).",
                    "Invalid Price",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrice.Focus();
                return false;
            }

            int duration;

            if (!int.TryParse(txtDuration.Text.Trim(), out duration)
                || duration <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid duration in minutes.",
                    "Invalid Duration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDuration.Focus();
                return false;
            }

            if (cmbServiceStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a service status.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbServiceStatus.Focus();
                return false;
            }

            return true;
        }

        // ADD SERVICE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO services
                        (
                            service_name,
                            description,
                            price,
                            duration_minutes,
                            status
                        )
                        VALUES
                        (
                            @name,
                            @description,
                            @price,
                            @duration,
                            @status
                        )";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtServiceName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@description", txtDescription.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@price", decimal.Parse(
                                txtPrice.Text.Trim(),
                                CultureInfo.CurrentCulture));

                        cmd.Parameters.AddWithValue(
                            "@duration",
                            int.Parse(txtDuration.Text.Trim()));

                        cmd.Parameters.AddWithValue(
                            "@status", cmbServiceStatus.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Service added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearFields();
                    LoadServices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to add service: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // SELECT SERVICE FROM TABLE
        private void dgvServices_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvServices.Rows[e.RowIndex];

                selectedServiceID = Convert.ToInt32(
                    row.Cells["Service ID"].Value);

                txtServiceName.Text =
                    row.Cells["Service Name"].Value.ToString();

                txtDescription.Text =
                    row.Cells["Description"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Description"].Value.ToString();

                txtPrice.Text =
                    row.Cells["Price"].Value.ToString();

                txtDuration.Text =
                    row.Cells["Duration (Minutes)"].Value.ToString();

                cmbServiceStatus.Text =
                    row.Cells["Status"].Value.ToString();
            }
        }

        // UPDATE SERVICE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedServiceID == 0)
            {
                MessageBox.Show(
                    "Please select a service from the table first.",
                    "No Service Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInputs())
                return;

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        UPDATE services
                        SET
                            service_name = @name,
                            description = @description,
                            price = @price,
                            duration_minutes = @duration,
                            status = @status
                        WHERE service_id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtServiceName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@description", txtDescription.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@price", decimal.Parse(
                                txtPrice.Text.Trim(),
                                CultureInfo.CurrentCulture));

                        cmd.Parameters.AddWithValue(
                            "@duration",
                            int.Parse(txtDuration.Text.Trim()));

                        cmd.Parameters.AddWithValue(
                            "@status", cmbServiceStatus.Text);

                        cmd.Parameters.AddWithValue(
                            "@id", selectedServiceID);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Service updated successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearFields();
                            LoadServices();
                        }
                        else
                        {
                            MessageBox.Show(
                                "No service record was updated.",
                                "Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update service: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // DELETE SERVICE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedServiceID == 0)
            {
                MessageBox.Show(
                    "Please select a service from the table first.",
                    "No Service Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this service?",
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
                            DELETE FROM services
                            WHERE service_id = @id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@id", selectedServiceID);

                            int deleted = cmd.ExecuteNonQuery();

                            if (deleted > 0)
                            {
                                MessageBox.Show(
                                    "Service deleted successfully!",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                ClearFields();
                                LoadServices();
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(
                            "Unable to delete this service. It may already "
                            + "be associated with existing appointments.\n\n"
                            + ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            txtServiceName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtDuration.Clear();

            cmbServiceStatus.SelectedIndex = 0;

            selectedServiceID = 0;

            txtServiceName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
