using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms.admin
{
    public partial class managePets : Form
    {
        public managePets()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btndelete.Click += btndelete_Click;
            btnclear.Click += btnclear_Click;
            btnback.Click += btnback_Click;
            btnLogout.Click += btnLogout_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void managePets_Load(object sender, EventArgs e)
        {
            LoadPets();
        }

        private void LoadPets()
        {
            try
            {
                dataGridView1.DataSource = AdminDatabase.GetTable(
                    "SELECT p.PetId, p.OwnerId, o.Name AS Owner, p.Name, p.Species, p.Age " +
                    "FROM dbo.Pets AS p INNER JOIN dbo.Owners AS o ON o.OwnerId = p.OwnerId " +
                    "ORDER BY p.Name;");
                dataGridView1.Columns["PetId"].Visible = false;
                dataGridView1.Columns["OwnerId"].Visible = false;
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int? age;
            if (!ValidatePet(out age))
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        int ownerId = FindOrCreateOwner(connection, transaction, txtOwner.Text.Trim());
                        using (SqlCommand command = new SqlCommand(
                            "INSERT INTO dbo.Pets (OwnerId, Name, Species, Age) " +
                            "VALUES (@ownerId, @name, @species, @age);",
                            connection, transaction))
                        {
                            AddPetParameters(command, ownerId, age);
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }

                LoadPets();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int petId;
            int? age;
            if (!TryGetSelectedPetId(out petId))
            {
                MessageBox.Show("Select a pet to update.", "Manage pets",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidatePet(out age))
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        int ownerId = FindOrCreateOwner(connection, transaction, txtOwner.Text.Trim());
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Pets SET OwnerId = @ownerId, Name = @name, " +
                            "Species = @species, Age = @age WHERE PetId = @petId;",
                            connection, transaction))
                        {
                            AddPetParameters(command, ownerId, age);
                            command.Parameters.Add("@petId", SqlDbType.Int).Value = petId;
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }

                LoadPets();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int petId;
            if (!TryGetSelectedPetId(out petId))
            {
                MessageBox.Show("Select a pet to delete.", "Manage pets",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete the selected pet?", "Confirm delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                AdminDatabase.Execute(
                    "DELETE FROM dbo.Pets WHERE PetId = @petId;",
                    AdminDatabase.Parameter("@petId", SqlDbType.Int, petId));
                LoadPets();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private int FindOrCreateOwner(SqlConnection connection, SqlTransaction transaction, string ownerName)
        {
            using (SqlCommand findCommand = new SqlCommand(
                "SELECT TOP (1) OwnerId FROM dbo.Owners WHERE Name = @ownerName ORDER BY OwnerId;",
                connection, transaction))
            {
                findCommand.Parameters.Add("@ownerName", SqlDbType.VarChar, 100).Value = ownerName;
                object existingId = findCommand.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                    return Convert.ToInt32(existingId);
            }

            using (SqlCommand insertCommand = new SqlCommand(
                "INSERT INTO dbo.Owners (Name) OUTPUT INSERTED.OwnerId VALUES (@ownerName);",
                connection, transaction))
            {
                insertCommand.Parameters.Add("@ownerName", SqlDbType.VarChar, 100).Value = ownerName;
                return Convert.ToInt32(insertCommand.ExecuteScalar());
            }
        }

        private void AddPetParameters(SqlCommand command, int ownerId, int? age)
        {
            command.Parameters.Add("@ownerId", SqlDbType.Int).Value = ownerId;
            command.Parameters.Add("@name", SqlDbType.VarChar, 100).Value = txtpetname.Text.Trim();
            command.Parameters.Add("@species", SqlDbType.VarChar, 50).Value =
                txtspecies.Text.Trim().Length == 0 ? (object)DBNull.Value : txtspecies.Text.Trim();
            command.Parameters.Add("@age", SqlDbType.Int).Value = age.HasValue
                ? (object)age.Value
                : DBNull.Value;
        }

        private bool ValidatePet(out int? age)
        {
            age = null;
            if (txtOwner.Text.Trim().Length == 0 || txtpetname.Text.Trim().Length == 0)
            {
                MessageBox.Show("Enter both the owner and pet name.", "Manage pets",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtOwner.Text.Trim().Length > 100 || txtpetname.Text.Trim().Length > 100 ||
                txtspecies.Text.Trim().Length > 50)
            {
                MessageBox.Show("Owner and pet names must be at most 100 characters; species must be at most 50.",
                    "Manage pets", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string ageText = txtage.Text.Trim();
            if (ageText.Length > 0)
            {
                int parsedAge;
                if (!int.TryParse(ageText, out parsedAge) || parsedAge < 0)
                {
                    MessageBox.Show("Age must be a non-negative whole number.", "Manage pets",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                age = parsedAge;
            }

            return true;
        }

        private bool TryGetSelectedPetId(out int petId)
        {
            petId = 0;
            DataGridViewRow row = dataGridView1.SelectedRows.Count > 0
                ? dataGridView1.SelectedRows[0]
                : null;
            return row != null && row.Cells["PetId"].Value != null &&
                int.TryParse(row.Cells["PetId"].Value.ToString(), out petId);
        }

        private void ClearFields()
        {
            txtOwner.Clear();
            txtpetname.Clear();
            txtspecies.Clear();
            txtage.Clear();
            dataGridView1.ClearSelection();
            txtOwner.Focus();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            AdminNavigation.GoBack(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AdminNavigation.Logout();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtOwner.Text = Convert.ToString(row.Cells["Owner"].Value);
            txtpetname.Text = Convert.ToString(row.Cells["Name"].Value);
            txtspecies.Text = Convert.ToString(row.Cells["Species"].Value);
            txtage.Text = Convert.ToString(row.Cells["Age"].Value);
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
