using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace petCare.forms.admin
{
    public partial class AdminDaashboard : Form
    {
        public AdminDaashboard()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            button3.Click += button3_Click;
            button5.Click += button5_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChild(new managePets());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChild(new manageUsers());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChild(new View_Reports());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminNavigation.Logout();
        }

        private void OpenChild(Form child)
        {
            using (child)
            {
                child.ShowDialog(this);
            }
        }
    }

    internal static class AdminDatabase
    {
        internal static DataTable GetTable(string query, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = new SqlConnection(Program.ConnStr))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                adapter.Fill(table);
            }

            return table;
        }

        internal static int Execute(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(Program.ConnStr))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        internal static SqlParameter Parameter(string name, SqlDbType type, object value, int size = 0)
        {
            SqlParameter parameter = size > 0
                ? new SqlParameter(name, type, size)
                : new SqlParameter(name, type);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        internal static void ShowError(Exception exception)
        {
            MessageBox.Show(
                "The database operation could not be completed. Check the MSSQL connection string and database, then try again.\n\n" + exception.Message,
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    internal static class AdminNavigation
    {
        internal static void GoBack(Form form)
        {
            form.Close();
        }

        internal static void Logout()
        {
            Program.LogoutRequested = true;
            Form[] openForms = Application.OpenForms.Cast<Form>().ToArray();
            foreach (Form form in openForms)
                form.Close();
        }
    }
}
