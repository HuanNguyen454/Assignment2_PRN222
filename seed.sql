USE HealthcareDB;
GO

IF NOT EXISTS(SELECT * FROM Users WHERE Email = 'admin@clinic.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Role, CreatedAt)
    VALUES ('Admin User', 'admin@clinic.com', 'admin123', 'Admin', GETDATE());
END

IF NOT EXISTS(SELECT * FROM Users WHERE Email = 'patient@clinic.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Role, CreatedAt)
    VALUES ('Patient User', 'patient@clinic.com', 'patient123', 'Patient', GETDATE());
END

-- Seed Doctors into Users table
IF NOT EXISTS(SELECT * FROM Users WHERE Email = 'doctor1@clinic.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Role, CreatedAt)
    VALUES ('Dr. John Smith', 'doctor1@clinic.com', 'doctor123', 'Doctor', GETDATE());
END

IF NOT EXISTS(SELECT * FROM Users WHERE Email = 'doctor2@clinic.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Role, CreatedAt)
    VALUES ('Dr. Sarah Connor', 'doctor2@clinic.com', 'doctor123', 'Doctor', GETDATE());
END

IF NOT EXISTS(SELECT * FROM Users WHERE Email = 'doctor3@clinic.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Role, CreatedAt)
    VALUES ('Dr. Emily Chen', 'doctor3@clinic.com', 'doctor123', 'Doctor', GETDATE());
END

-- Seed Doctors into Doctors table
IF NOT EXISTS(SELECT * FROM Doctors WHERE LicenseNumber = 'LIC-001')
BEGIN
    INSERT INTO Doctors (DoctorName, Specialty, LicenseNumber, MaxPatients, Active)
    VALUES ('Dr. John Smith', 'Cardiology', 'LIC-001', 10, 1);
END

IF NOT EXISTS(SELECT * FROM Doctors WHERE LicenseNumber = 'LIC-002')
BEGIN
    INSERT INTO Doctors (DoctorName, Specialty, LicenseNumber, MaxPatients, Active)
    VALUES ('Dr. Sarah Connor', 'Neurology', 'LIC-002', 8, 1);
END

IF NOT EXISTS(SELECT * FROM Doctors WHERE LicenseNumber = 'LIC-003')
BEGIN
    INSERT INTO Doctors (DoctorName, Specialty, LicenseNumber, MaxPatients, Active)
    VALUES ('Dr. Emily Chen', 'Pediatrics', 'LIC-003', 15, 1);
END
GO
