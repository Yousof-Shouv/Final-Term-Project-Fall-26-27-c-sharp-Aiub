using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms.vet
{
    public partial class VetDashboard : Form
    {
        private bool showingMedicalRecords;

        public VetDashboard()
        {
            InitializeComponent();
            ConfigureGrid();
            btnMedicalrecords.Click += BtnMedicalrecords_Click;
            btnBack.Click += BtnBack_Click;
            btnLogout.Click += BtnLogout_Click;
            LoadAppointments();
        }

        private void ConfigureGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadAppointments()
        {
            const string query = @"
                SELECT a.AppointmentId, p.PetId, p.Name AS Pet, p.Species, p.Age,
                       o.Name AS Owner, o.Phone AS OwnerPhone,
                       a.AppointmentDate, a.Reason, a.Status
                FROM dbo.Appointments AS a
                INNER JOIN dbo.Pets AS p ON p.PetId = a.PetId
                INNER JOIN dbo.Owners AS o ON o.OwnerId = p.OwnerId
                ORDER BY a.AppointmentDate DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable appointments = new DataTable();
                    adapter.Fill(appointments);
                    dataGridView1.DataSource = appointments;
                }

                dataGridView1.Columns["AppointmentId"].HeaderText = "Appointment ID";
                dataGridView1.Columns["AppointmentDate"].HeaderText = "Date and time";
                dataGridView1.Columns["AppointmentDate"].DefaultCellStyle.Format = "dd MMM yyyy hh:mm tt";
                dataGridView1.Columns["OwnerPhone"].HeaderText = "Owner phone";
                dataGridView1.Columns["PetId"].Visible = false;
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("Could not load appointments.", ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowDatabaseError("Could not load appointments. Check the SQL Server connection string.", ex);
            }
            catch (ArgumentException ex)
            {
                ShowDatabaseError("The SQL Server connection string is invalid.", ex);
            }
        }

        private void BtnMedicalrecords_Click(object sender, EventArgs e)
        {
            if (showingMedicalRecords)
            {
                LoadAppointments();
                showingMedicalRecords = false;
                return;
            }

            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.DataBoundItem == null ||
                !dataGridView1.Columns.Contains("PetId"))
            {
                MessageBox.Show("Select an appointment first to view that pet's medical records.",
                    "Select an appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int petId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PetId"].Value);
            showingMedicalRecords = LoadMedicalRecords(petId);
        }

        private bool LoadMedicalRecords(int petId)
        {
            const string query = @"
                SELECT RecordId, Diagnosis, Prescription, RecordDate
                FROM dbo.MedicalRecords
                WHERE PetId = @PetId
                ORDER BY RecordDate DESC, RecordId DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@PetId", SqlDbType.Int).Value = petId;
                    DataTable records = new DataTable();
                    adapter.Fill(records);
                    dataGridView1.DataSource = records;
                }

                dataGridView1.Columns["RecordId"].HeaderText = "Record ID";
                dataGridView1.Columns["RecordDate"].HeaderText = "Record date";
                dataGridView1.Columns["RecordDate"].DefaultCellStyle.Format = "dd MMM yyyy hh:mm tt";

                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No medical records were found for this pet.",
                        "Medical records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return true;
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("Could not load medical records.", ex);
                return false;
            }
            catch (InvalidOperationException ex)
            {
                ShowDatabaseError("Could not load medical records. Check the SQL Server connection string.", ex);
                return false;
            }
            catch (ArgumentException ex)
            {
                ShowDatabaseError("The SQL Server connection string is invalid.", ex);
                return false;
            }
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

        private static void ShowDatabaseError(string message, Exception exception)
        {
            MessageBox.Show(message + "\n\n" + exception.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
