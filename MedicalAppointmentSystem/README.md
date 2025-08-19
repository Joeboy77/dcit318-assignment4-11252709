# Medical Appointment Booking System

A Windows Forms application built in C# that allows patients to book, view, and manage medical appointments using ADO.NET and SQL Server.

## Features

- **Book Appointments**: Schedule appointments with available doctors
- **View Doctors**: Browse all available doctors with their specialties
- **Search and Filter**: Search appointments by doctor, patient, or notes
- **Manage Appointments**: Update appointment dates or delete existing bookings
- **Database Integration**: Full SQL Server integration using ADO.NET

## Database Setup

1. Run the `DatabaseSetup.sql` script in SQL Server Management Studio to create the database and sample data
2. Update the connection string in `App.config` if needed

## Database Schema

### Tables
- **Doctors**: DoctorID, FullName, Specialty, Availability
- **Patients**: PatientID, FullName, Email  
- **Appointments**: AppointmentID, DoctorID, PatientID, AppointmentDate, Notes

## ADO.NET Implementation

### Data Access Components Used
- **SqlConnection**: Database connectivity
- **SqlCommand**: SQL command execution with parameters
- **SqlDataReader**: Data retrieval for binding to controls
- **SqlDataAdapter**: DataSet population and management
- **DataSet**: In-memory data storage and manipulation

### Key Features Implemented
- Parameterized queries for security
- Exception handling with user-friendly messages
- Event-driven programming with proper event handlers
- Data validation before database operations
- Connection management with using statements

## Forms

1. **MainForm**: Landing page with navigation buttons
2. **DoctorListForm**: Displays doctors in DataGridView with search functionality
3. **AppointmentForm**: Appointment booking with validation
4. **ManageAppointmentsForm**: View, update, and delete appointments

## Controls Used

- TextBox, ComboBox, Button, DateTimePicker, DataGridView
- Event handlers for Click, SelectedIndexChanged, TextChanged events
- Partial classes for separation of UI and logic

## Running the Application

1. Ensure SQL Server is running
2. Execute the database setup script
3. Build and run the application
4. Use the navigation buttons to access different features

## Error Handling

- Try-catch blocks around all database operations
- User-friendly error messages using MessageBox.Show
- Proper connection disposal in finally blocks 