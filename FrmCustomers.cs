
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class FrmCustomers : Form
    {
        // Stores the selected customer's ID
        private int selectedCustomerID = 0;

        public FrmCustomers()
        {
            InitializeComponent();

            // Load customer records
            LoadCustomers();

            // Connect button and table events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
        }

        // =====================================
        // LOAD CUSTOMER RECORDS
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
                        SELECT
                            customer_id AS 'Customer ID',
                            full_name AS 'Full Name',
                            phone_number AS 'Phone Number',
                            email AS 'Email Address',
                            created_at AS 'Date Registered'
                        FROM customers
                        ORDER BY customer_id DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvCustomers.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to load customer records: " + ex.Message,
                        "Customer Management Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // ADD CUSTOMER
        // =====================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the customer's full name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFullName.Focus();
                return;
            }

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO customers
                        (full_name, phone_number, email)
                        VALUES
                        (@name, @phone, @email)";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtFullName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@phone", txtPhone.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@email", txtEmail.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Customer added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearFields();
                    LoadCustomers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to add customer: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // SELECT CUSTOMER FROM DATAGRIDVIEW
        // =====================================
        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvCustomers.Rows[e.RowIndex];

                selectedCustomerID = Convert.ToInt32(
                    row.Cells["Customer ID"].Value);

                txtFullName.Text =
                    row.Cells["Full Name"].Value.ToString();

                txtPhone.Text =
                    row.Cells["Phone Number"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Phone Number"].Value.ToString();

                txtEmail.Text =
                    row.Cells["Email Address"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Email Address"].Value.ToString();
            }
        }

        // =====================================
        // UPDATE CUSTOMER
        // =====================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == 0)
            {
                MessageBox.Show(
                    "Please select a customer from the table first.",
                    "No Customer Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the customer's full name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFullName.Focus();
                return;
            }

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        UPDATE customers
                        SET
                            full_name = @name,
                            phone_number = @phone,
                            email = @email
                        WHERE customer_id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtFullName.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@phone", txtPhone.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@email", txtEmail.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@id", selectedCustomerID);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Customer updated successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearFields();
                            LoadCustomers();
                        }
                        else
                        {
                            MessageBox.Show(
                                "No customer record was updated.",
                                "Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update customer: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // DELETE CUSTOMER
        // =====================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == 0)
            {
                MessageBox.Show(
                    "Please select a customer from the table first.",
                    "No Customer Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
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
                            DELETE FROM customers
                            WHERE customer_id = @id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@id", selectedCustomerID);

                            int deleted = cmd.ExecuteNonQuery();

                            if (deleted > 0)
                            {
                                MessageBox.Show(
                                    "Customer deleted successfully!",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                ClearFields();
                                LoadCustomers();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Customer record was not found.",
                                    "Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(
                            "Unable to delete customer. This customer may have existing appointments.\n\n"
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
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            selectedCustomerID = 0;

            txtFullName.Focus();
        }
    }
}
