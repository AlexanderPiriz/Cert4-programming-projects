CREATE VIEW vwNurseDays AS
SELECT 
    p.FirstName,
    p.LastName,
    p.MobilePhone,
    a.WeekDayName_Ref
FROM Practitioner p
JOIN Availability a ON p.Practitioner_ID = a.Practitioner_Ref
WHERE p.PractitionerType_Ref IN ('Registered Nurse', 'Nurse');

SELECT FirstName, LastName, MobilePhone
FROM vwNurseDays
WHERE WeekDayName_Ref = 'Wednesday';

CREATE VIEW vwNSWPatients AS
SELECT *
FROM Patient
WHERE State = 'NSW';

CREATE PROCEDURE spSelect_vwNSWPatients
AS
BEGIN
    SELECT * FROM vwNSWPatients
    ORDER BY PostCode ASC;
END;
GO

-- Execute the procedure
EXEC spSelect_vwNSWPatients;

CREATE PROCEDURE spInsert_vwNSWPatients
    @Patient_ID INT,
    @Title NVARCHAR(20),
    @FirstName NVARCHAR(50),
    @MiddleInitial NCHAR(1),
    @LastName NVARCHAR(50),
    @HouseUnitLotNum NVARCHAR(5),
    @Street NVARCHAR(50),
    @Suburb NVARCHAR(50),
    @State NVARCHAR(3),
    @PostCode NCHAR(4),
    @HomePhone NCHAR(10),
    @MobilePhone NCHAR(10),
    @MedicareNumber NCHAR(16),
    @DateOfBirth DATE,
    @Gender NCHAR(20)
AS
BEGIN
    INSERT INTO Patient VALUES (
        @Patient_ID, @Title, @FirstName, @MiddleInitial, @LastName,
        @HouseUnitLotNum, @Street, @Suburb, @State, @PostCode,
        @HomePhone, @MobilePhone, @MedicareNumber, @DateOfBirth, @Gender
    );
END;
GO

-- Execute the procedure to insert Mickey Mouse
EXEC spInsert_vwNSWPatients
    @Patient_ID = 10010,
    @Title = 'Mr',
    @FirstName = 'Mickey',
    @MiddleInitial = 'M',
    @LastName = 'Mouse',
    @HouseUnitLotNum = '1',
    @Street = 'Smith St',
    @Suburb = 'Smithville',
    @State = 'NSW',
    @PostCode = '2222',
    @HomePhone = NULL,
    @MobilePhone = NULL,
    @MedicareNumber = NULL,
    @DateOfBirth = '1980-01-01',
    @Gender = 'male';

-- Verify insertion
SELECT * FROM Patient WHERE FirstName = 'Mickey' AND LastName = 'Mouse';

CREATE PROCEDURE spModify_PractitionerMobilePhone
    @Practitioner_ID INT,
    @NewMobilePhone NCHAR(8)
AS
BEGIN
    UPDATE Practitioner
    SET MobilePhone = @NewMobilePhone
    WHERE Practitioner_ID = @Practitioner_ID;
END;
GO

-- Execute to update Hilda Brown's mobile
EXEC spModify_PractitionerMobilePhone
    @Practitioner_ID = (
        SELECT Practitioner_ID FROM Practitioner
        WHERE FirstName = 'Hilda' AND LastName = 'Brown'
    ),
    @NewMobilePhone = '0412345678';

-- Verify update
SELECT FirstName, LastName, MobilePhone
FROM Practitioner
WHERE FirstName = 'Hilda' AND LastName = 'Brown';

-- Add column
ALTER TABLE Practitioner
ADD DriversLicenceHash NVARCHAR(256);

-- Update with SHA2 hash
UPDATE Practitioner
SET DriversLicenceHash = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', '1066AD'), 2)
WHERE Practitioner_ID = 10005;

-- View record
SELECT FirstName, LastName, DriversLicenceHash
FROM Practitioner
WHERE Practitioner_ID = 10005;

ALTER TABLE Patient
ADD LastContactDate DATE DEFAULT GETDATE();

CREATE TRIGGER tr_Appointment_AfterInsert
ON Appointment
AFTER INSERT
AS
BEGIN
    UPDATE Patient
    SET LastContactDate = GETDATE()
    WHERE Patient_ID IN (
        SELECT Patient_Ref FROM inserted
    );
END;

DROP VIEW vwNurseDays;