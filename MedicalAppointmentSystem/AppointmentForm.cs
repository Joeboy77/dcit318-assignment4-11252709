using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentForm : Form
    {
        private string connectionString;

        public AppointmentForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MedicalDBConnection"].ConnectionString;
            LoadDoctors();
            LoadPatients();
        }

        private void LoadDoctors()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Using SqlCommand with CommandType.Text to fetch available doctors
                    string query = "SELECT DoctorID, FullName, Specialty FROM Doctors WHERE Availability = 1 ORDER BY FullName";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            cboDoctors.DataSource = dataTable;
                            cboDoctors.DisplayMember = "FullName";
                            cboDoctors.ValueMember = "DoctorID";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPatients()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Using SqlCommand with CommandType.Text to fetch patients
                    string query = "SELECT PatientID, FullName, Email FROM Patients ORDER BY FullName";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            cboPatients.DataSource = dataTable;
                            cboPatients.DisplayMember = "FullName";
                            cboPatients.ValueMember = "PatientID";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                BookAppointment();
            }
        }

        private bool ValidateForm()
        {
            if (cboDoctors.SelectedItem == null)
            {
                MessageBox.Show("Please select a doctor.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboPatients.SelectedItem == null)
            {
                MessageBox.Show("Please select a patient.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpAppointmentDate.Value < DateTime.Now)
            {
                MessageBox.Show("Appointment date cannot be in the past.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BookAppointment()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Using SqlCommand with parameters and ExecuteNonQuery to insert appointment
                    string query = "INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) " +
                                 "VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        
                        // Setting SqlParameter.Direction to Input (default)
                        command.Parameters.AddWithValue("@DoctorID", cboDoctors.SelectedValue);
                        command.Parameters.AddWithValue("@PatientID", cboPatients.SelectedValue);
                        command.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value);
                        command.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());
                        
                        int result = command.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            MessageBox.Show("Appointment booked successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking appointment: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            cboDoctors.SelectedIndex = -1;
            cboPatients.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Now;
            txtNotes.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboDoctors_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Event handler for doctor selection change
            if (cboDoctors.SelectedItem != null)
            {
                DataRowView row = cboDoctors.SelectedItem as DataRowView;
                if (row != null)
                {
                    lblDoctorSpecialty.Text = $"Specialty: {row["Specialty"]}";
                }
            }
        }
    }
} 