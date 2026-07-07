SELECT FirstName, LastName
FROM Patient
WHERE Gender = 'female'
  AND Suburb IN ('St Kilda', 'Lidcombe');
  
  SELECT FirstName, LastName, State, MedicareNumber
FROM Patient
WHERE State <> 'NSW';

SELECT FirstName, LastName, MedicareNumber, DateOfBirth
FROM Patient
ORDER BY DateOfBirth DESC;

SELECT 
    p.Practitioner_ID,
    p.FirstName,
    p.LastName,
    COUNT(a.WeekDayName_Ref) AS TotalDays,
    COUNT(a.WeekDayName_Ref) * 9 AS TotalHours
FROM Practitioner p
JOIN Availability a ON p.Practitioner_ID = a.Practitioner_Ref
GROUP BY p.Practitioner_ID, p.FirstName, p.LastName;

SELECT pa.FirstName, pa.LastName, ap.AppDate, ap.AppStartTime
FROM Appointment ap
JOIN Patient pa ON ap.Patient_Ref = pa.Patient_ID
JOIN Practitioner pr ON ap.Practitioner_Ref = pr.Practitioner_ID
WHERE ap.AppDate = '2019-09-18'
  AND pr.Title = 'Dr'
  AND pr.FirstName = 'Anne'
  AND pr.LastName = 'Funsworth';
  
  SELECT Patient_ID, DateOfBirth
FROM Patient
WHERE DateOfBirth < '1950-01-01'
  AND Patient_ID NOT IN (
    SELECT DISTINCT Patient_Ref FROM Appointment
);

SELECT pa.Patient_ID, pa.FirstName, pa.LastName, COUNT(*) AS NumAppointments
FROM Appointment ap
JOIN Patient pa ON ap.Patient_Ref = pa.Patient_ID
GROUP BY pa.Patient_ID, pa.FirstName, pa.LastName
HAVING COUNT(*) >= 3
ORDER BY NumAppointments DESC;

SELECT 
    pa.FirstName,
    pa.LastName,
    pa.Gender,
    DATEDIFF(DAY, MAX(ap.AppDate), '2019-09-23') AS DaysSinceLastAppointment
FROM Patient pa
JOIN Appointment ap ON pa.Patient_ID = ap.Patient_Ref
GROUP BY pa.Patient_ID, pa.FirstName, pa.LastName, pa.Gender;

SELECT 
    CONCAT(
        pr.Title, ' ', pr.FirstName, ' ', pr.MiddleInitial, '. ', pr.LastName, '. ',
        pr.HouseUnitLotNum, ' ', pr.Street, ' ',
        UPPER(pr.Suburb), ', ', pr.State, ' ', pr.PostCode
    ) AS FullDetails
FROM Practitioner pr
ORDER BY pr.LastName, pr.FirstName, pr.MiddleInitial;

SELECT Patient_ID, FirstName, LastName, DateOfBirth
FROM Patient
ORDER BY DateOfBirth ASC
OFFSET 4 ROWS FETCH NEXT 1 ROWS ONLY;

SELECT 
    pa.Patient_ID,
    pa.FirstName,
    pa.LastName,
    FORMAT(ap.AppDate, 'dddd dd MMMM, yyyy') AS FormattedDate,
    FORMAT(ap.AppStartTime, 'HH:mm tt') AS FormattedTime
FROM Appointment ap
JOIN Patient pa ON ap.Patient_Ref = pa.Patient_ID
WHERE DATENAME(WEEKDAY, ap.AppDate) = 'Tuesday'
  AND ap.AppStartTime > '10:00:00';
  
  SELECT DISTINCT 
    HouseUnitLotNum,
    Street,
    Suburb,
    State,
    PostCode
FROM (
    SELECT HouseUnitLotNum, Street, Suburb, State, PostCode FROM Patient
    UNION
    SELECT HouseUnitLotNum, Street, Suburb, State, PostCode FROM Practitioner
) AS CombinedAddresses;
