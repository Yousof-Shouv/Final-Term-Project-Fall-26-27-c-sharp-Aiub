using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms.rec
{
    public partial class ProcessPayment : Form
    {
        private int selectedBillId;

        public ProcessPayment()
        {
            InitializeComponent();
            ConfigureGrid();
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox1.SelectedIndex < 0)
                comboBox1.SelectedIndex = 0;

            btnRefresh.Click += BtnRefresh_Click;
            btnMArkasPAid.Click += BtnMarkAsPaid_Click;
            btnLogout.Click += BtnLogout_Click;
            btnBAck.Click += BtnBack_Click;
            dataGridView1.CellClick += DataGridView1_CellClick;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            LoadBills();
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
            string filter = Convert.ToString(comboBox1.SelectedItem);
            if (filter != "Unpaid" && filter != "Paid" && filter != "All")
                filter = "Unpaid";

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
                      WHERE (@status = 'All' OR b.PaymentStatus = @status)
                      ORDER BY b.BillId DESC", connection))
                {
                    adapter.SelectCommand.Parameters.Add("@status", SqlDbType.VarChar, 20).Value = filter;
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
                selectedBillId = 0;
                dataGridView1.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load bills from SQL Server.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedBillId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["BillId"].Value);
        }

        private void BtnMarkAsPaid_Click(object sender, EventArgs e)
        {
            if (selectedBillId == 0)
            {
                MessageBox.Show("Select a bill from the list first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Mark bill #" + selectedBillId + " as Paid?", "Confirm payment",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int rows;
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE dbo.Bills
                      SET PaymentStatus = 'Paid'
                      WHERE BillId = @id AND PaymentStatus = 'Unpaid'", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = selectedBillId;
                    connection.Open();
                    rows = command.ExecuteNonQuery();
                }

                if (rows == 0)
                    MessageBox.Show("This bill is already paid or no longer exists.", "No change",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Payment processed successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadBills();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not process the payment.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBills();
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
