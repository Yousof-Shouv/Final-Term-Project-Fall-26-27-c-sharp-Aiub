using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petCare.forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
            AcceptButton = btnsubmit;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtname.Text.Trim();
            string password = textBox2.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Enter both username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnsubmit.Enabled = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(Program.ConnStr))
                using (SqlCommand command = new SqlCommand(
                    "SELECT Username, Role FROM dbo.Users WHERE Username = @username AND Password = @password",
                    connection))
                {
                    command.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
                    command.Parameters.Add("@password", SqlDbType.VarChar, 100).Value = password;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Username or password is incorrect.",
                                "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox2.Clear();
                            textBox2.Focus();
                            return;
                        }

                        string role = Convert.ToString(reader["Role"]);
                        Program.CurrentUsername = Convert.ToString(reader["Username"]);
                        Program.CurrentRole = role;
                        Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not connect to SQL Server. Check the server, database, and connection string.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btnsubmit.Enabled = true;
            }
        }
    }
}
