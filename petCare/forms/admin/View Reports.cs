using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace petCare.forms.admin
{
    public partial class View_Reports : Form
    {
        private readonly Dictionary<string, string> reportQueries =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "Pets",
                    "SELECT p.PetId, o.Name AS Owner, p.Name AS Pet, p.Species, p.Age " +
                    "FROM dbo.Pets AS p INNER JOIN dbo.Owners AS o ON o.OwnerId = p.OwnerId " +
                    "ORDER BY p.Name;"
                },
                {
                    "Users",
                    "SELECT UserId, Username, Role FROM dbo.Users ORDER BY Username;"
                },
                {
                    "Bills",
                    "SELECT b.BillId, b.AppointmentId, p.Name AS Pet, b.Amount, " +
                    "b.PaymentStatus, b.BillDate FROM dbo.Bills AS b " +
                    "INNER JOIN dbo.Appointments AS a ON a.AppointmentId = b.AppointmentId " +
                    "INNER JOIN dbo.Pets AS p ON p.PetId = a.PetId ORDER BY b.BillDate DESC;"
                },
                {
                    "Appointments",
                    "SELECT a.AppointmentId, p.Name AS Pet, a.AppointmentDate, a.Reason, a.Status " +
                    "FROM dbo.Appointments AS a INNER JOIN dbo.Pets AS p ON p.PetId = a.PetId " +
                    "ORDER BY a.AppointmentDate DESC;"
                },
                {
                    "Medical Records",
                    "SELECT r.RecordId, p.Name AS Pet, r.Diagnosis, r.Prescription, r.RecordDate " +
                    "FROM dbo.MedicalRecords AS r INNER JOIN dbo.Pets AS p ON p.PetId = r.PetId " +
                    "ORDER BY r.RecordDate DESC;"
                }
            };

        public View_Reports()
        {
            InitializeComponent();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            btnback.Click += btnback_Click;
            btnLogout.Click += btnLogout_Click;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string reportName = Convert.ToString(comboBox1.SelectedItem);
            string query;
            if (string.IsNullOrEmpty(reportName) || !reportQueries.TryGetValue(reportName, out query))
                return;

            try
            {
                dataGridView1.DataSource = AdminDatabase.GetTable(query);
            }
            catch (Exception exception)
            {
                AdminDatabase.ShowError(exception);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            AdminNavigation.GoBack(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AdminNavigation.Logout();
        }
    }
}
