
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Connect button events
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
        }

        // LOGIN BUTTON
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text == "")
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT full_name, role
                        FROM users
                        WHERE username = @username
                        AND password_hash = SHA2(@password, 256)
                        LIMIT 1";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@username",
                            txtUsername.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@password",
                            txtPassword.Text
                        );

                        using (MySqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName =
                                    reader["full_name"].ToString();

                                string role =
                                    reader["role"].ToString();

                                MessageBox.Show(
                                    "Welcome, " + fullName +
                                    "!\nRole: " + role,
                                    "Login Successful",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );

                                FrmDashboard dashboard = new FrmDashboard();

                                dashboard.Show();

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Invalid username or password.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                txtPassword.Clear();
                                txtPassword.Focus();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Database Error: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // EXIT BUTTON
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
