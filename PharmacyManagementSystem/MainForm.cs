using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace PharmacyManagementSystem
{
    public partial class MainForm : Form
    {
        private string connectionString;

        public MainForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["PharmacyDBConnection"].ConnectionString;
            LoadAllMedicines();
        }

        private void LoadAllMedicines()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Use SqlCommand with CommandType set to StoredProcedure
                    using (SqlCommand command = new SqlCommand("GetAllMedicines", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Use SqlDataReader to load medicine data into the DataGridView
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dgvMedicines.DataSource = dataTable;
                        }
                    }
                }

                // Configure DataGridView
                dgvMedicines.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dgvMedicines.Columns["MedicineID"].HeaderText = "Medicine ID";
                dgvMedicines.Columns["Name"].HeaderText = "Medicine Name";
                dgvMedicines.Columns["Category"].HeaderText = "Category";
                dgvMedicines.Columns["Price"].HeaderText = "Price";
                dgvMedicines.Columns["Quantity"].HeaderText = "Stock Quantity";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading medicines: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            if (ValidateAddMedicineForm())
            {
                AddMedicine();
            }
        }

        private bool ValidateAddMedicineForm()
        {
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text))
            {
                MessageBox.Show("Please enter medicine name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Please enter category.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void AddMedicine()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Use SqlCommand with CommandType set to StoredProcedure for AddMedicine
                    using (SqlCommand command = new SqlCommand("AddMedicine", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Add parameters
                        command.Parameters.AddWithValue("@Name", txtMedicineName.Text.Trim());
                        command.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                        command.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                        command.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                        
                        // Use ExecuteNonQuery() for Add operation
                        int result = command.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            MessageBox.Show("Medicine added successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearAddMedicineForm();
                            LoadAllMedicines(); // Refresh the grid
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding medicine: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchMedicines();
        }

        private void SearchMedicines()
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                
                if (string.IsNullOrEmpty(searchTerm))
                {
                    LoadAllMedicines();
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Use SqlCommand with CommandType set to StoredProcedure for SearchMedicine
                    using (SqlCommand command = new SqlCommand("SearchMedicine", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@SearchTerm", searchTerm);
                        
                        // Use SqlDataReader to load search results
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dgvMedicines.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching medicines: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count > 0)
            {
                UpdateStock();
            }
            else
            {
                MessageBox.Show("Please select a medicine to update stock.", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateStock()
        {
            try
            {
                DataGridViewRow selectedRow = dgvMedicines.SelectedRows[0];
                int medicineId = Convert.ToInt32(selectedRow.Cells["MedicineID"].Value);
                string medicineName = selectedRow.Cells["Name"].Value.ToString();
                
                // Show input dialog for new quantity
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Enter new quantity for {medicineName}:", 
                    "Update Stock", 
                    selectedRow.Cells["Quantity"].Value.ToString());
                
                if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int newQuantity))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        
                        // Use SqlCommand with CommandType set to StoredProcedure for UpdateStock
                        using (SqlCommand command = new SqlCommand("UpdateStock", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@MedicineID", medicineId);
                            command.Parameters.AddWithValue("@Quantity", newQuantity);
                            
                            // Use ExecuteNonQuery() for Update operation
                            int result = command.ExecuteNonQuery();
                            
                            if (result > 0)
                            {
                                MessageBox.Show("Stock updated successfully!", "Success", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAllMedicines(); // Refresh the grid
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stock: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count > 0)
            {
                RecordSale();
            }
            else
            {
                MessageBox.Show("Please select a medicine to record sale.", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RecordSale()
        {
            try
            {
                DataGridViewRow selectedRow = dgvMedicines.SelectedRows[0];
                int medicineId = Convert.ToInt32(selectedRow.Cells["MedicineID"].Value);
                string medicineName = selectedRow.Cells["Name"].Value.ToString();
                int currentStock = Convert.ToInt32(selectedRow.Cells["Quantity"].Value);
                
                if (currentStock <= 0)
                {
                    MessageBox.Show("This medicine is out of stock.", "Warning", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Show input dialog for quantity sold
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Enter quantity sold for {medicineName} (Max: {currentStock}):", 
                    "Record Sale", 
                    "1");
                
                if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int quantitySold))
                {
                    if (quantitySold <= 0)
                    {
                        MessageBox.Show("Quantity sold must be greater than 0.", "Validation Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    if (quantitySold > currentStock)
                    {
                        MessageBox.Show($"Cannot sell more than available stock ({currentStock}).", "Validation Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        
                        // Use SqlCommand with CommandType set to StoredProcedure for RecordSale
                        using (SqlCommand command = new SqlCommand("RecordSale", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@MedicineID", medicineId);
                            command.Parameters.AddWithValue("@QuantitySold", quantitySold);
                            
                            // Use ExecuteNonQuery() for Sale operation
                            int result = command.ExecuteNonQuery();
                            
                            if (result > 0)
                            {
                                MessageBox.Show("Sale recorded successfully!", "Success", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAllMedicines(); // Refresh the grid
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording sale: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllMedicines();
            txtSearch.Clear();
        }

        private void ClearAddMedicineForm()
        {
            txtMedicineName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAddMedicineForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Auto-search as user types
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                SearchMedicines();
            }
        }
    }
} 