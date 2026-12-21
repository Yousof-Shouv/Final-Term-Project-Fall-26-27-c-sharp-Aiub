using System;
using System.Windows.Forms;

namespace petCare.forms.rec
{
    public partial class recDashboard : Form
    {
        public recDashboard()
        {
            InitializeComponent();
            UserName.Text = Program.CurrentUsername;
            btnGenerateBills.Click += BtnGenerateBills_Click;
            btnPayment.Click += BtnPayment_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.LogoutRequested = true;
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ManageAppointment());
        }

        private void BtnGenerateBills_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GenerateBills());
        }

        private void BtnPayment_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ProcessPayment());
        }

        private void OpenChildForm(Form child)
        {
            Hide();
            using (child)
                child.ShowDialog(this);

            if (Program.LogoutRequested)
                Close();
            else
                Show();
        }
    }
}
