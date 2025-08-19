# DCIT318 Assignment 4 - Windows Forms Applications with ADO.NET

This repository contains two complete Windows Forms applications built in C# that demonstrate ADO.NET integration with SQL Server databases.

## Projects Overview

### 1. Medical Appointment Booking System
A comprehensive medical appointment management system that allows patients to book, view, and manage appointments with doctors.

### 2. Pharmacy Management System  
A pharmacy inventory and sales management system that handles medicine inventory, sales recording, and stock management using stored procedures.

## Project Structure

```
ASSIGNMENT4/
├── MedicalAppointmentSystem/
│   ├── MedicalAppointmentSystem.csproj
│   ├── App.config
│   ├── DatabaseSetup.sql
│   ├── Program.cs
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   ├── DoctorListForm.cs
│   ├── DoctorListForm.Designer.cs
│   ├── AppointmentForm.cs
│   ├── AppointmentForm.Designer.cs
│   ├── ManageAppointmentsForm.cs
│   ├── ManageAppointmentsForm.Designer.cs
│   └── README.md
├── PharmacyManagementSystem/
│   ├── PharmacyManagementSystem.csproj
│   ├── App.config
│   ├── DatabaseSetup.sql
│   ├── Program.cs
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   └── README.md
└── README.md
```

## Prerequisites

- Visual Studio 2022 or later
- SQL Server (LocalDB, Express, or Developer Edition)
- .NET 6.0 SDK
- SQL Server Management Studio (SSMS) for database setup

## Setup Instructions

### Database Setup

1. **Medical Appointment System Database:**
   - Open SQL Server Management Studio
   - Connect to your SQL Server instance
   - Open and execute `MedicalAppointmentSystem/DatabaseSetup.sql`
   - This creates the MedicalDB database with tables and sample data

2. **Pharmacy Management System Database:**
   - Open SQL Server Management Studio
   - Connect to your SQL Server instance
   - Open and execute `PharmacyManagementSystem/DatabaseSetup.sql`
   - This creates the PharmacyDB database with tables, stored procedures, and sample data

### Connection String Configuration

Update the connection strings in both `App.config` files if needed:

```xml
<connectionStrings>
    <add name="MedicalDBConnection" 
         connectionString="Data Source=localhost;Initial Catalog=MedicalDB;Integrated Security=true;TrustServerCertificate=true;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Building and Running

1. Open each project in Visual Studio
2. Restore NuGet packages if prompted
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

## Technical Implementation

### ADO.NET Components Used

Both applications demonstrate comprehensive use of ADO.NET:

- **SqlConnection**: Database connectivity management
- **SqlCommand**: SQL command execution with parameters
- **SqlDataReader**: Data retrieval and binding to controls
- **SqlDataAdapter**: DataSet population and management
- **DataSet**: In-memory data storage and manipulation
- **Parameter Management**: Secure parameterized queries

### Key Features Implemented

#### Medical Appointment System
- Parameterized queries for security
- Event-driven programming with proper event handlers
- Data validation before database operations
- Connection management with using statements
- Exception handling with user-friendly messages
- Data binding to DataGridView and ComboBox controls

#### Pharmacy Management System
- Stored procedure calls for all database operations
- CommandType.StoredProcedure usage
- Transaction management in sales operations
- Input validation and error handling
- Auto-search functionality
- Stock management with validation

### Windows Forms Controls Used

- **TextBox**: Text input for various data fields
- **ComboBox**: Dropdown selections for doctors and patients
- **DateTimePicker**: Date and time selection for appointments
- **DataGridView**: Tabular data display with selection
- **Button**: Action triggers with event handlers
- **GroupBox**: Organized form sections
- **Label**: Descriptive text and titles

### Event Handling

Both applications implement proper event-driven programming:

- **Click Events**: Button actions for database operations
- **SelectedIndexChanged**: ComboBox selection changes
- **TextChanged**: Real-time search functionality
- **Form Events**: Proper form lifecycle management

## Database Design

### Medical Appointment System Database (MedicalDB)

**Tables:**
- `Doctors`: DoctorID, FullName, Specialty, Availability
- `Patients`: PatientID, FullName, Email
- `Appointments`: AppointmentID, DoctorID, PatientID, AppointmentDate, Notes

**Relationships:**
- Appointments.DoctorID → Doctors.DoctorID
- Appointments.PatientID → Patients.PatientID

### Pharmacy Management System Database (PharmacyDB)

**Tables:**
- `Medicines`: MedicineID, Name, Category, Price, Quantity
- `Sales`: SaleID, MedicineID, QuantitySold, SaleDate

**Stored Procedures:**
- `AddMedicine`: Add new medicine to inventory
- `SearchMedicine`: Search medicines by name or category
- `UpdateStock`: Update medicine quantity
- `RecordSale`: Record sale and update stock
- `GetAllMedicines`: Retrieve all medicines

**Relationships:**
- Sales.MedicineID → Medicines.MedicineID

## Error Handling

Both applications implement comprehensive error handling:

- Try-catch blocks around all database operations
- User-friendly error messages using MessageBox.Show
- Input validation before database operations
- Connection disposal in finally blocks
- Stock validation for sales transactions

## Security Features

- Parameterized queries to prevent SQL injection
- Input validation and sanitization
- Proper connection string management
- Transaction management for data integrity

## Testing the Applications

### Medical Appointment System
1. Run the application
2. Click "View Doctors" to see available doctors
3. Click "Book Appointment" to schedule an appointment
4. Click "Manage Appointments" to view, update, or delete appointments
5. Test search functionality in each form

### Pharmacy Management System
1. Run the application
2. Add new medicines using the form
3. Search for medicines by name or category
4. Update stock levels for existing medicines
5. Record sales transactions
6. View all medicines in the DataGridView

## Learning Outcomes

This assignment demonstrates:

1. **ADO.NET Mastery**: Comprehensive use of all major ADO.NET components
2. **Windows Forms Development**: Professional UI design and event handling
3. **Database Design**: Proper table relationships and stored procedure usage
4. **Security Best Practices**: Parameterized queries and input validation
5. **Error Handling**: Robust exception management and user feedback
6. **Code Organization**: Proper separation of concerns with partial classes

## Troubleshooting

### Common Issues

1. **Connection String Errors**: Ensure SQL Server is running and connection string is correct
2. **Database Not Found**: Execute the database setup scripts first
3. **Permission Errors**: Ensure the SQL Server user has appropriate permissions
4. **Build Errors**: Restore NuGet packages and ensure .NET 6.0 SDK is installed

### Support

For technical issues or questions about the implementation, refer to the individual project README files or the code comments within each file. 