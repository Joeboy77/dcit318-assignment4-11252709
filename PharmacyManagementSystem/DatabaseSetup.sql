-- Create PharmacyDB Database
CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- Create Medicines Table
CREATE TABLE Medicines (
    MedicineID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
);

-- Create Sales Table
CREATE TABLE Sales (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT NOT NULL,
    QuantitySold INT NOT NULL,
    SaleDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MedicineID) REFERENCES Medicines(MedicineID)
);

-- Create Stored Procedures

-- AddMedicine Stored Procedure
CREATE PROCEDURE AddMedicine
    @Name VARCHAR(100),
    @Category VARCHAR(50),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    INSERT INTO Medicines (Name, Category, Price, Quantity)
    VALUES (@Name, @Category, @Price, @Quantity)
END
GO

-- SearchMedicine Stored Procedure
CREATE PROCEDURE SearchMedicine
    @SearchTerm VARCHAR(100)
AS
BEGIN
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM Medicines
    WHERE Name LIKE '%' + @SearchTerm + '%' OR Category LIKE '%' + @SearchTerm + '%'
    ORDER BY Name
END
GO

-- UpdateStock Stored Procedure
CREATE PROCEDURE UpdateStock
    @MedicineID INT,
    @Quantity INT
AS
BEGIN
    UPDATE Medicines
    SET Quantity = @Quantity
    WHERE MedicineID = @MedicineID
END
GO

-- RecordSale Stored Procedure
CREATE PROCEDURE RecordSale
    @MedicineID INT,
    @QuantitySold INT
AS
BEGIN
    BEGIN TRANSACTION
    
    -- Insert sale record
    INSERT INTO Sales (MedicineID, QuantitySold, SaleDate)
    VALUES (@MedicineID, @QuantitySold, GETDATE())
    
    -- Update medicine quantity
    UPDATE Medicines
    SET Quantity = Quantity - @QuantitySold
    WHERE MedicineID = @MedicineID
    
    COMMIT TRANSACTION
END
GO

-- GetAllMedicines Stored Procedure
CREATE PROCEDURE GetAllMedicines
AS
BEGIN
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM Medicines
    ORDER BY Name
END
GO

-- Insert Sample Data
INSERT INTO Medicines (Name, Category, Price, Quantity) VALUES
('Paracetamol 500mg', 'Pain Relief', 5.99, 100),
('Amoxicillin 250mg', 'Antibiotics', 12.50, 50),
('Omeprazole 20mg', 'Gastric', 8.75, 75),
('Cetirizine 10mg', 'Allergy', 6.25, 60),
('Ibuprofen 400mg', 'Pain Relief', 4.99, 80),
('Vitamin C 1000mg', 'Vitamins', 15.00, 40),
('Metformin 500mg', 'Diabetes', 9.99, 30),
('Lisinopril 10mg', 'Blood Pressure', 11.25, 45);

-- Insert Sample Sales
INSERT INTO Sales (MedicineID, QuantitySold, SaleDate) VALUES
(1, 5, '2024-01-15 10:30:00'),
(2, 2, '2024-01-15 14:20:00'),
(3, 1, '2024-01-16 09:15:00'),
(1, 3, '2024-01-16 16:45:00'),
(4, 2, '2024-01-17 11:30:00'); 