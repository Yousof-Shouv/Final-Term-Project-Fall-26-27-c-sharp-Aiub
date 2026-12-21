using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace petCare.forms.rec
{
    public partial class GenerateBills : Form
    {
        public GenerateBills()
        {
            InitializeComponent();
            ConfigureGrid();
            btnGenerateBills.Click += BtnGenerateBills_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnback.Click += BtnBack_Click;
            btnlogout.Click += BtnLogout_Click;
            LoadBills();
        }

        private void GenerateBills_Load(object sender, EventArgs e)
        {
        }

        private void ConfigureGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadBills()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT b.BillId, b.AppointmentId, p.Name AS Pet, o.Name AS Owner,
                             b.Amount, b.PaymentStatus, b.BillDate
                      FROM dbo.Bills AS b
                      INNER JOIN dbo.Appointments AS a ON a.AppointmentId = b.AppointmentId
                      INNER JOIN dbo.Pets AS p ON p.PetId = a.PetId
                      INNER JOIN dbo.Owners AS o ON o.OwnerId = p.OwnerId
                      ORDER BY b.BillId DESC", connection))
                {
                    DataTable bills = new DataTable();
                    adapter.Fill(bills);
                    dataGridView1.DataSource = bills;
                }

                dataGridView1.Columns["BillId"].HeaderText = "Bill ID";
                dataGridView1.Columns["AppointmentId"].HeaderText = "Appointment ID";
                dataGridView1.Columns["Pet"].HeaderText = "Pet";
                dataGridView1.Columns["Owner"].HeaderText = "Owner";
                dataGridView1.Columns["Amount"].DefaultCellStyle.Format = "N2";
                dataGridView1.Columns["PaymentStatus"].HeaderText = "Payment status";
                dataGridView1.Columns["BillDate"].HeaderText = "Bill date";
                dataGridView1.Columns["BillDate"].DefaultCellStyle.Format = "dd MMM yyyy hh:mm tt";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load bills from SQL Server.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerateBills_Click(object sender, EventArgs e)
        {
            int appointmentId;
            if (!int.TryParse(txtAppointment.Text.Trim(), out appointmentId) || appointmentId <= 0)
            {
                MessageBox.Show("Enter a valid appointment ID. You can find it in Manage Appointment.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount;
            if (!decimal.TryParse(TxtAmmoountBdt.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out amount) || amount <= 0 || amount > 99999999.99m)
            {
                MessageBox.Show("Enter a bill amount greater than 0 and no more than 99,999,999.99 BDT.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (SqlCommand check = new SqlCommand(
                            @"SELECT a.Status,
                                     (SELECT COUNT(*) FROM dbo.Bills AS b WITH (UPDLOCK, HOLDLOCK)
                                      WHERE b.AppointmentId = a.AppointmentId)
                              FROM dbo.Appointments AS a WITH (UPDLOCK, HOLDLOCK)
                              WHERE a.AppointmentId = @appointmentId", connection, transaction))
                        {
                            check.Parameters.Add("@appointmentId", SqlDbType.Int).Value = appointmentId;
                            using (SqlDataReader reader = check.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    MessageBox.Show("Appointment not found.", "Validation",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }

                                string status = Convert.ToString(reader.GetValue(0));
                                int existingBills = reader.GetInt32(1);
                                if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                                {
                                    MessageBox.Show("A bill cannot be generated for a cancelled appointment.",
                                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }

                                if (existingBills > 0)
                                {
                                    MessageBox.Show("A bill already exists for this appointment.",
                                        "Duplicate bill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        using (SqlCommand insert = new SqlCommand(
                            @"INSERT INTO dbo.Bills (AppointmentId, Amount, PaymentStatus, BillDate)
                              VALUES (@appointmentId, @amount, 'Unpaid', GETDATE())", connection, transaction))
                        {
                            insert.Parameters.Add("@appointmentId", SqlDbType.Int).Value = appointmentId;
                            insert.Parameters.Add("@amount", SqlDbType.Decimal).Value = amount;
                            insert.Parameters["@amount"].Precision = 10;
                            insert.Parameters["@amount"].Scale = 2;
                            insert.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Bill generated with Unpaid status.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAppointment.Clear();
                TxtAmmoountBdt.Clear();
                LoadBills();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not generate the bill.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadBills();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Program.LogoutRequested = true;
            Close();
        }
    }
}
