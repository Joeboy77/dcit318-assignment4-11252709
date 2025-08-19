# Pharmacy Management System

A Windows Forms application built in C# that allows pharmacies to manage inventory and record sales using stored procedures in SQL Server.

## Features

- **Add New Medicines**: Add medicines with name, category, price, and quantity
- **Search Medicines**: Search medicines by name or category
- **Update Stock Levels**: Modify quantity of existing medicines
- **Record Sales**: Record sales transactions with automatic stock reduction
- **View All Medicines**: Display complete medicine inventory
- **Database Integration**: Full SQL Server integration using stored procedures

## Database Setup

1. Run the `DatabaseSetup.sql` script in SQL Server Management Studio to create:
   - PharmacyDB database
   - Medicines and Sales tables
   - All required stored procedures
   - Sample data
2. Update the connection string in `App.config` if needed

## Database Schema

### Tables
- **Medicines**: MedicineID, Name, Category, Price, Quantity
- **Sales**: SaleID, MedicineID, QuantitySold, SaleDate

### Stored Procedures
- **AddMedicine(@Name, @Category, @Price, @Quantity)**: Add new medicine
- **SearchMedicine(@SearchTerm)**: Search medicines by name or category
- **UpdateStock(@MedicineID, @Quantity)**: Update medicine quantity
- **RecordSale(@MedicineID, @QuantitySold)**: Record sale and update stock
- **GetAllMedicines()**: Retrieve all medicines

## ADO.NET Implementation

### Data Access Components Used
- **SqlConnection**: Database connectivity
- **SqlCommand**: Stored procedure execution with CommandType.StoredProcedure
- **SqlDataReader**: Data retrieval for binding to DataGridView
- **Parameter Management**: Proper parameter handling for stored procedures

### Key Features Implemented
- Stored procedure calls for all database operations
- Parameterized queries for security
- Exception handling with user-friendly messages
- Event-driven programming with proper event handlers
- Data validation before database operations
- Connection management with using statements

## Form Design

### Main Form Controls
- **Textboxes**: Medicine Name, Category, Price, Quantity, Search
- **Buttons**: Add Medicine, Search, Update Stock, Record Sale, View All, Clear
- **DataGridView**: Display medicine list with selection capability
- **GroupBoxes**: Organized sections for different functionalities

## Event Handlers

- **btnAddMedicine_Click**: Add new medicine using AddMedicine stored procedure
- **btnSearch_Click**: Search medicines using SearchMedicine stored procedure
- **btnUpdateStock_Click**: Update stock using UpdateStock stored procedure
- **btnRecordSale_Click**: Record sale using RecordSale stored procedure
- **btnViewAll_Click**: Load all medicines using GetAllMedicines stored procedure
- **txtSearch_TextChanged**: Auto-search functionality

## Stored Procedure Usage

### Command Execution Methods
- **ExecuteNonQuery()**: For Add/Update/Sale operations
- **ExecuteReader()**: For search and view operations
- **CommandType.StoredProcedure**: All commands use stored procedures

### Parameter Handling
- Proper parameter direction (Input by default)
- Parameter validation and type checking
- Transaction management in RecordSale procedure

## Running the Application

1. Ensure SQL Server is running
2. Execute the database setup script
3. Build and run the application
4. Use the interface to manage pharmacy operations

## Error Handling

- Try-catch blocks around all database operations
- User-friendly error messages using MessageBox.Show
- Input validation for all user inputs
- Stock validation before sales transactions 