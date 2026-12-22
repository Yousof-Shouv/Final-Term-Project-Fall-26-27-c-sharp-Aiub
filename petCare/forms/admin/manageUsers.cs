using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms.admin
{
    public partial class manageUsers : Form
    {
        public manageUsers()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btndelete.Click += btndelete_Click;
            btnclear.Click += btnclear_Click;
            btnback.Click += btnback_Click;
            btnLogout.Click += btnLogout_Click;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                dataGridView1.DataSource = AdminDatabase.GetTable(
                    "SELECT UserId, Username, Role FROM dbo.Users ORDER BY Username;");
                dataGridView1.Columns["UserId"].Visible = false;
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = maskedTextBox1.Text.Trim();
            string password = maskedTextBox2.Text;
            string role;
            if (!ValidateUser(username, password, out role))
                return;

            try
            {
                AdminDatabase.Execute(
                    "INSERT INTO dbo.Users (Username, Password, Role) VALUES (@username, @password, @role);",
                    AdminDatabase.Parameter("@username", SqlDbType.VarChar, username, 50),
                    AdminDatabase.Parameter("@password", SqlDbType.VarChar, password, 100),
                    AdminDatabase.Parameter("@role", SqlDbType.VarChar, role, 20));
                LoadUsers();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int userId;
            string username = maskedTextBox1.Text.Trim();
            string role;
            if (!TryGetSelectedUserId(out userId))
            {
                MessageBox.Show("Select a user to update.", "Manage users",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateUser(username, null, out role))
                return;

            try
            {
                if (maskedTextBox2.Text.Length == 0)
                {
                    AdminDatabase.Execute(
                        "UPDATE dbo.Users SET Username = @username, Role = @role WHERE UserId = @userId;",
                        AdminDatabase.Parameter("@username", SqlDbType.VarChar, username, 50),
                        AdminDatabase.Parameter("@role", SqlDbType.VarChar, role, 20),
                        AdminDatabase.Parameter("@userId", SqlDbType.Int, userId));
                }
                else
                {
                    AdminDatabase.Execute(
                        "UPDATE dbo.Users SET Username = @username, Password = @password, Role = @role WHERE UserId = @userId;",
                        AdminDatabase.Parameter("@username", SqlDbType.VarChar, username, 50),
                        AdminDatabase.Parameter("@password", SqlDbType.VarChar, maskedTextBox2.Text, 100),
                        AdminDatabase.Parameter("@role", SqlDbType.VarChar, role, 20),
                        AdminDatabase.Parameter("@userId", SqlDbType.Int, userId));
                }

                LoadUsers();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int userId;
            if (!TryGetSelectedUserId(out userId))
            {
                MessageBox.Show("Select a user to delete.", "Manage users",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete the selected user?", "Confirm delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                AdminDatabase.Execute(
                    "DELETE FROM dbo.Users WHERE UserId = @userId;",
                    AdminDatabase.Parameter("@userId", SqlDbType.Int, userId));
                LoadUsers();
                ClearFields();
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private bool ValidateUser(string username, string password, out string role)
        {
            role = null;
            if (username.Length == 0)
            {
                MessageBox.Show("Enter a username.", "Manage users",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (username.Length > 50 || maskedTextBox2.Text.Length > 100)
            {
                MessageBox.Show("Username must be at most 50 characters and password at most 100.",
                    "Manage users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (password != null && password.Length == 0)
            {
                MessageBox.Show("Enter a password.", "Manage users",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string enteredRole = maskedTextBox3.Text.Trim();
            string[] roles = { "Admin", "Veterinarian", "Receptionist", "Groomer" };
            foreach (string validRole in roles)
            {
                if (string.Equals(enteredRole, validRole, StringComparison.OrdinalIgnoreCase))
                {
                    role = validRole;
                    return true;
                }
            }

            MessageBox.Show("Role must be Admin, Veterinarian, Receptionist, or Groomer.",
                "Manage users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool TryGetSelectedUserId(out int userId)
        {
            userId = 0;
            DataGridViewRow row = dataGridView1.SelectedRows.Count > 0
                ? dataGridView1.SelectedRows[0]
                : null;
            return row != null && row.Cells["UserId"].Value != null &&
                int.TryParse(row.Cells["UserId"].Value.ToString(), out userId);
        }

        private void ClearFields()
        {
            maskedTextBox1.Clear();
            maskedTextBox2.Clear();
            maskedTextBox3.Clear();
            dataGridView1.ClearSelection();
            maskedTextBox1.Focus();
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            maskedTextBox1.Text = Convert.ToString(row.Cells["Username"].Value);
            maskedTextBox3.Text = Convert.ToString(row.Cells["Role"].Value);
            maskedTextBox2.Clear();
        }
    }
}
