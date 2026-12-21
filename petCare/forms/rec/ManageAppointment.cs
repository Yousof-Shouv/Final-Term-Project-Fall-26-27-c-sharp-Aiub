using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms.rec
{
    public partial class ManageAppointment : Form
    {
        private int selectedAppointmentId;

        public ManageAppointment()
        {
            InitializeComponent();
            ConfigureGrid();
            btnAdd.Click += BtnAdd_Click;
            btnupdate.Click += BtnUpdate_Click;
            btndelete.Click += BtnDelete_Click;
            btnclear.Click += BtnClear_Click;
            btnback.Click += BtnBack_Click;
            btnlogout.Click += BtnLogout_Click;
            dataGridView.CellClick += DataGridView_CellClick;
            txtstatus.Text = "Scheduled";
            LoadAppointments();
        }

        private void ConfigureGrid()
        {
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.MultiSelect = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            txtpet.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtpet.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void LoadAppointments()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT a.AppointmentId, a.PetId, p.Name AS Pet, o.Name AS Owner,
                             a.AppointmentDate, a.Reason, a.Status
                      FROM dbo.Appointments AS a
                      INNER JOIN dbo.Pets AS p ON p.PetId = a.PetId
                      INNER JOIN dbo.Owners AS o ON o.OwnerId = p.OwnerId
                      ORDER BY a.AppointmentDate DESC", connection))
                {
                    DataTable appointments = new DataTable();
                    adapter.Fill(appointments);
                    dataGridView.DataSource = appointments;
                }

                dataGridView.Columns["PetId"].Visible = false;
                dataGridView.Columns["AppointmentId"].HeaderText = "Appointment ID";
                dataGridView.Columns["AppointmentDate"].HeaderText = "Date and time";
                dataGridView.Columns["AppointmentDate"].DefaultCellStyle.Format = "dd MMM yyyy hh:mm tt";
                dataGridView.Columns["Pet"].HeaderText = "Pet";
                dataGridView.Columns["Owner"].HeaderText = "Owner";
                LoadPetSuggestions();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load appointments from SQL Server.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPetSuggestions()
        {
            using (SqlConnection connection = new SqlConnection(Program.ConnStr))
            using (SqlCommand command = new SqlCommand(
                "SELECT Name FROM dbo.Pets ORDER BY Name", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    AutoCompleteStringCollection names = new AutoCompleteStringCollection();
                    while (reader.Read())
                        names.Add(reader.GetString(0));
                    txtpet.AutoCompleteCustomSource = names;
                }
            }
        }

        private bool TryGetPetId(string petName, out int petId)
        {
            petId = 0;
            if (string.IsNullOrWhiteSpace(petName))
            {
                MessageBox.Show("Enter a pet name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(
                    "SELECT MIN(PetId), COUNT(*) FROM dbo.Pets WHERE Name = @name", connection))
                {
                    command.Parameters.Add("@name", SqlDbType.VarChar, 100).Value = petName;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        reader.Read();
                        int matches = reader.GetInt32(1);
                        if (matches == 0)
                        {
                            MessageBox.Show("No pet with that name was found. Check the pet list and try again.",
                                "Pet not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        if (matches > 1)
                        {
                            MessageBox.Show("More than one pet has that name. Rename one of the pets or choose a unique name.",
                                "Ambiguous pet name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        petId = reader.GetInt32(0);
                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not find the pet in SQL Server.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool TryReadAppointment(out int petId, out string reason, out string status)
        {
            petId = 0;
            reason = txtreason.Text.Trim();
            status = txtstatus.Text.Trim();

            if (reason.Length == 0 || reason.Length > 255)
            {
                MessageBox.Show("Enter a reason of 1 to 255 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.Equals(status, "Scheduled", StringComparison.OrdinalIgnoreCase))
                status = "Scheduled";
            else if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
                status = "Completed";
            else if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                status = "Cancelled";
            else
            {
                MessageBox.Show("Status must be Scheduled, Completed, or Cancelled.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return TryGetPetId(txtpet.Text.Trim(), out petId);
        }

        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];
            selectedAppointmentId = Convert.ToInt32(row.Cells["AppointmentId"].Value);
            txtpet.Text = Convert.ToString(row.Cells["Pet"].Value);
            dateTimePicker.Value = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
            txtreason.Text = Convert.ToString(row.Cells["Reason"].Value);
            txtstatus.Text = Convert.ToString(row.Cells["Status"].Value);
        }

        private void ClearFields()
        {
            selectedAppointmentId = 0;
            txtpet.Clear();
            txtreason.Clear();
            txtstatus.Text = "Scheduled";
            dateTimePicker.Value = DateTime.Now;
            dataGridView.ClearSelection();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            int petId;
            string reason;
            string status;
            if (!TryReadAppointment(out petId, out reason, out status))
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Appointments (PetId, AppointmentDate, Reason, Status)
                      VALUES (@petId, @date, @reason, @status)", connection))
                {
                    command.Parameters.Add("@petId", SqlDbType.Int).Value = petId;
                    command.Parameters.Add("@date", SqlDbType.DateTime).Value = dateTimePicker.Value;
                    command.Parameters.Add("@reason", SqlDbType.VarChar, 255).Value = reason;
                    command.Parameters.Add("@status", SqlDbType.VarChar, 30).Value = status;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Appointment added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not add the appointment.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageBox.Show("Select an appointment from the list first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int petId;
            string reason;
            string status;
            if (!TryReadAppointment(out petId, out reason, out status))
                return;

            try
            {
                int rows;
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE dbo.Appointments
                      SET PetId = @petId, AppointmentDate = @date, Reason = @reason, Status = @status
                      WHERE AppointmentId = @id", connection))
                {
                    command.Parameters.Add("@petId", SqlDbType.Int).Value = petId;
                    command.Parameters.Add("@date", SqlDbType.DateTime).Value = dateTimePicker.Value;
                    command.Parameters.Add("@reason", SqlDbType.VarChar, 255).Value = reason;
                    command.Parameters.Add("@status", SqlDbType.VarChar, 30).Value = status;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = selectedAppointmentId;
                    connection.Open();
                    rows = command.ExecuteNonQuery();
                }

                if (rows == 0)
                {
                    MessageBox.Show("That appointment no longer exists.", "Not found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadAppointments();
                    ClearFields();
                    return;
                }

                MessageBox.Show("Appointment updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not update the appointment.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageBox.Show("Select an appointment from the list first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete the selected appointment?", "Confirm deletion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                {
                    connection.Open();
                    using (SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Bills WHERE AppointmentId = @id", connection))
                    {
                        check.Parameters.Add("@id", SqlDbType.Int).Value = selectedAppointmentId;
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("This appointment has a bill and cannot be deleted.",
                                "Delete blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM dbo.Appointments WHERE AppointmentId = @id", connection))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = selectedAppointmentId;
                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("That appointment no longer exists.", "Not found",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MessageBox.Show("Appointment deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not delete the appointment.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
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
