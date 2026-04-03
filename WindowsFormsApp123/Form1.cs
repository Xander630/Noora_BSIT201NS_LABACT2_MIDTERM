using System;
using System.Windows.Forms;

namespace WindowsFormsApp123
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void OpenPatientForm(object sender, EventArgs e)
        {
            var patientForm = new PatientForm
            {
                MdiParent = this
            };
            patientForm.Show();
        }

        private void OpenDoctorForm(object sender, EventArgs e)
        {
            var doctorForm = new DoctorForm
            {
                MdiParent = this
            };
            doctorForm.Show();
        }

        private void OpenBillingForm(object sender, EventArgs e)
        {
            var billingForm = new BillingForm
            {
                MdiParent = this
            };
            billingForm.Show();
        }

        private void ArrangeCascade(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void ArrangeTileHorizontal(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeTileVertical(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void ToggleToolStrip(object sender, EventArgs e)
        {
            mainToolStrip.Visible = !mainToolStrip.Visible;
        }

        private void CloseAllWindows(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
        }

        private void ExitApplication(object sender, EventArgs e)
        {
            Close();
        }
    }
}
