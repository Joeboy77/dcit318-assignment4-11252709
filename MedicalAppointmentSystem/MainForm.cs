using System;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnViewDoctors_Click(object sender, EventArgs e)
        {
            try
            {
                DoctorListForm doctorForm = new DoctorListForm();
                doctorForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening doctor list: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                AppointmentForm appointmentForm = new AppointmentForm();
                appointmentForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening appointment form: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageAppointments_Click(object sender, EventArgs e)
        {
            try
            {
                ManageAppointmentsForm manageForm = new ManageAppointmentsForm();
                manageForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening appointment management: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
} 