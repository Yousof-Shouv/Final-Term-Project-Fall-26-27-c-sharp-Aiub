using System;
using System.Windows.Forms;
using petCare.forms;
using petCare.forms.admin;
using petCare.forms.groomer;
using petCare.forms.rec;
using petCare.forms.vet;

namespace petCare
{
    internal static class Program
    {
        public const string ConnStr =
            "Pleae enter your connectionn string here";

        public static string CurrentUsername;
        public static string CurrentRole;
        public static bool LogoutRequested;

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                CurrentUsername = null;
                CurrentRole = null;
                LogoutRequested = false;

                Application.Run(new LoginForm());
                if (CurrentRole == null)
                    return;

                Form dashboard;
                switch (CurrentRole.Trim().ToLowerInvariant())
                {
                    case "admin":
                        dashboard = new AdminDaashboard();
                        break;
                    case "veterinarian":
                        dashboard = new VetDashboard();
                        break;
                    case "receptionist":
                        dashboard = new recDashboard();
                        break;
                    case "groomer":
                        dashboard = new GromerDashboard();
                        break;
                    default:
                        MessageBox.Show("No dashboard form is available for role: " + CurrentRole,
                            "Role not supported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                }

                Application.Run(dashboard);
                if (!LogoutRequested)
                    return;
            }
        }
    }
}
