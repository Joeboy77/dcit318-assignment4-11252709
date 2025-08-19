using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace MedicalAppointmentSystem
{
    public partial class ManageAppointmentsForm : Form
    {
        private string connectionString;
        private DataSet appointmentsDataSet;
        private SqlDataAdapter dataAdapter;

        public ManageAppointmentsForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MedicalDBConnection"].ConnectionString;
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Using SqlDataAdapter and DataSet to populate and display appointments
                    string query = @"SELECT a.AppointmentID, d.FullName AS DoctorName, p.FullName AS PatientName, 
                                   a.AppointmentDate, a.Notes 
                                   FROM Appointments a 
                                   INNER JOIN Doctors d ON a.DoctorID = d.DoctorID 
                                   INNER JOIN Patients p ON a.PatientID = p.PatientID 
                                   ORDER BY a.AppointmentDate DESC";
                    
                    dataAdapter = new SqlDataAdapter(query, connection);
                    appointmentsDataSet = new DataSet();
                    dataAdapter.Fill(appointmentsDataSet, "Appointments");
                    
                    dgvAppointments.DataSource = appointmentsDataSet.Tables["Appointments"];
                    
                    // Configure DataGridView
                    dgvAppointments.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    dgvAppointments.Columns["AppointmentID"].HeaderText = "Appointment ID";
                    dgvAppointments.Columns["DoctorName"].HeaderText = "Doctor";
                    dgvAppointments.Columns["PatientName"].HeaderText = "Patient";
                    dgvAppointments.Columns["AppointmentDate"].HeaderText = "Date & Time";
                    dgvAppointments.Columns["Notes"].HeaderText = "Notes";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointments: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                UpdateAppointment();
            }
            else
            {
                MessageBox.Show("Please select an appointment to update.", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateAppointment()
        {
            try
            {
                DataGridViewRow selectedRow = dgvAppointments.SelectedRows[0];
                int appointmentId = Convert.ToInt32(selectedRow.Cells["AppointmentID"].Value);
                DateTime currentDate = Convert.ToDateTime(selectedRow.Cells["AppointmentDate"].Value);
                
                // Show a simple update dialog
                using (Form updateForm = new Form())
                {
                    updateForm.Text = "Update Appointment";
                    updateForm.Size = new System.Drawing.Size(400, 200);
                    updateForm.StartPosition = FormStartPosition.CenterParent;
                    
                    DateTimePicker dtpNewDate = new DateTimePicker();
                    dtpNewDate.Value = currentDate;
                    dtpNewDate.Location = new System.Drawing.Point(20, 50);
                    dtpNewDate.Size = new System.Drawing.Size(200, 23);
                    
                    Label lblDate = new Label();
                    lblDate.Text = "New Date & Time:";
                    lblDate.Location = new System.Drawing.Point(20, 30);
                    
                    Button btnSave = new Button();
                    btnSave.Text = "Save";
                    btnSave.Location = new System.Drawing.Point(20, 100);
                    btnSave.Click += (s, e) =>
                    {
                        try
                        {
                            using (SqlConnection connection = new SqlConnection(connectionString))
                            {
                                connection.Open();
                                
                                // Implement update using UPDATE command and ExecuteNonQuery
                                string updateQuery = "UPDATE Appointments SET AppointmentDate = @AppointmentDate WHERE AppointmentID = @AppointmentID";
                                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                                {
                                    command.CommandType = CommandType.Text;
                                    command.Parameters.AddWithValue("@AppointmentDate", dtpNewDate.Value);
                                    command.Parameters.AddWithValue("@AppointmentID", appointmentId);
                                    
                                    int result = command.ExecuteNonQuery();
                                    
                                    if (result > 0)
                                    {
                                        MessageBox.Show("Appointment updated successfully!", "Success", 
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        LoadAppointments(); // Refresh the grid
                                        updateForm.Close();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error updating appointment: {ex.Message}", "Error", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    };
                    
                    Button btnCancel = new Button();
                    btnCancel.Text = "Cancel";
                    btnCancel.Location = new System.Drawing.Point(100, 100);
                    btnCancel.Click += (s, e) => updateForm.Close();
                    
                    updateForm.Controls.AddRange(new Control[] { lblDate, dtpNewDate, btnSave, btnCancel });
                    updateForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating appointment: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DeleteAppointment();
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment to delete.", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteAppointment()
        {
            try
            {
                DataGridViewRow selectedRow = dgvAppointments.SelectedRows[0];
                int appointmentId = Convert.ToInt32(selectedRow.Cells["AppointmentID"].Value);
                
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Implement delete using DELETE command
                    string deleteQuery = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";
                    using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.Parameters.AddWithValue("@AppointmentID", appointmentId);
                        
                        int result = command.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            MessageBox.Show("Appointment deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAppointments(); // Refresh the grid
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting appointment: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim().ToLower();
                
                if (appointmentsDataSet != null && appointmentsDataSet.Tables["Appointments"] != null)
                {
                    DataTable dt = appointmentsDataSet.Tables["Appointments"];
                    DataView dv = dt.DefaultView;
                    
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        dv.RowFilter = $"DoctorName LIKE '%{searchTerm}%' OR PatientName LIKE '%{searchTerm}%' OR Notes LIKE '%{searchTerm}%'";
                    }
                    else
                    {
                        dv.RowFilter = "";
                    }
                    
                    dgvAppointments.DataSource = dv;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching appointments: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
} 