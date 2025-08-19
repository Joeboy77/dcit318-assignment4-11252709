using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace MedicalAppointmentSystem
{
    public partial class DoctorListForm : Form
    {
        private string connectionString;

        public DoctorListForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MedicalDBConnection"].ConnectionString;
            LoadDoctors();
        }

        private void LoadDoctors()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Using SqlCommand with CommandType.Text to fetch doctors
                    string query = "SELECT DoctorID, FullName, Specialty, Availability FROM Doctors ORDER BY FullName";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        
                        // Using SqlDataReader to bind data to DataGridView
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dgvDoctors.DataSource = dataTable;
                        }
                    }
                }

                // Configure DataGridView
                dgvDoctors.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dgvDoctors.Columns["DoctorID"].HeaderText = "Doctor ID";
                dgvDoctors.Columns["FullName"].HeaderText = "Doctor Name";
                dgvDoctors.Columns["Specialty"].HeaderText = "Specialty";
                dgvDoctors.Columns["Availability"].HeaderText = "Available";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string searchTerm = txtSearch.Text.Trim();
                    string query = "SELECT DoctorID, FullName, Specialty, Availability FROM Doctors " +
                                 "WHERE FullName LIKE @SearchTerm OR Specialty LIKE @SearchTerm " +
                                 "ORDER BY FullName";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dgvDoctors.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching doctors: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
} 