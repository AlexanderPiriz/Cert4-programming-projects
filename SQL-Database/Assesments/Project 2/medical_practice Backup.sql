-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 09, 2024 at 01:07 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `medical practice`
--

-- --------------------------------------------------------

--
-- Table structure for table `appointment`
--

CREATE TABLE `appointment` (
  `Practitioner_Ref` int(11) NOT NULL,
  `ApptDate` date NOT NULL,
  `ApptStartTime` time NOT NULL,
  `Patient_ref` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `availability`
--

CREATE TABLE `availability` (
  `WeekDayName_REF` varchar(9) DEFAULT NULL,
  `Practitioner_REF` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `patient`
--

CREATE TABLE `patient` (
  `patient_ID` int(11) DEFAULT NULL,
  `Title` varchar(20) DEFAULT NULL,
  `FirstName` varchar(50) DEFAULT NULL,
  `MiddleInitial` char(1) DEFAULT NULL,
  `LastName` varchar(50) DEFAULT NULL,
  `HouseUnitLotNum` varchar(5) DEFAULT NULL,
  `Street` varchar(50) DEFAULT NULL,
  `Suburb` varchar(50) DEFAULT NULL,
  `State` varchar(3) DEFAULT NULL,
  `PostCode` char(4) DEFAULT NULL,
  `HomePhone` char(10) DEFAULT NULL,
  `MobilePhone` char(10) DEFAULT NULL,
  `MedicareNumber` char(16) DEFAULT NULL,
  `DateOfBirth` date DEFAULT NULL,
  `Gender` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `practitioner`
--

CREATE TABLE `practitioner` (
  `Practioner_ID` int(11) NOT NULL,
  `title` varchar(20) DEFAULT NULL,
  `FirstName` varchar(50) DEFAULT NULL,
  `MiddleInitial` char(1) DEFAULT NULL,
  `LastName` varchar(50) DEFAULT NULL,
  `HouseUnitLotNum` char(50) DEFAULT NULL,
  `Street` char(50) DEFAULT NULL,
  `Suburb` char(50) DEFAULT NULL,
  `State` char(3) DEFAULT NULL,
  `PostCode` char(4) DEFAULT NULL,
  `HomePhone` char(8) DEFAULT NULL,
  `MobilePhone` char(8) DEFAULT NULL,
  `MedicareNumber` char(16) DEFAULT NULL,
  `MedicalRegistrationNumber` char(11) DEFAULT NULL,
  `DateOfBirth` date DEFAULT NULL,
  `Gender` varchar(20) DEFAULT NULL,
  `PractitionerType_REF` char(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `practitionertype`
--

CREATE TABLE `practitionertype` (
  `PractitionerType` varchar(50) NOT NULL,
  `Medical_Practitioner` varchar(6) DEFAULT NULL,
  `Medical_Radiation_Practitioner` varchar(19) DEFAULT NULL,
  `Diagnostic_Radiographer` varchar(22) DEFAULT NULL,
  `Radiation_Therapist` varchar(13) DEFAULT NULL,
  `Nurse` varchar(5) DEFAULT NULL,
  `Registered_Nurse` varchar(16) DEFAULT NULL,
  `Enrolled_Nurse` varchar(13) DEFAULT NULL,
  `Midwife` varchar(7) DEFAULT NULL,
  `Occupational_Therapist` varchar(21) DEFAULT NULL,
  `Optometrist` varchar(11) DEFAULT NULL,
  `Osteopath` varchar(9) DEFAULT NULL,
  `Physiotherapist` varchar(15) DEFAULT NULL,
  `Physical_Therapist` varchar(17) DEFAULT NULL,
  `Podiatrist` varchar(10) DEFAULT NULL,
  `Psychologist` varchar(12) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `practitioner_type`
--

CREATE TABLE `practitioner_type` (
  `PractitionerType` varchar(50) DEFAULT NULL,
  `Medical_Practitioner` varchar(6) DEFAULT NULL,
  `Medical_Radiation_Practitioner` varchar(19) DEFAULT NULL,
  `Diagnostic_Radiographer` varchar(22) DEFAULT NULL,
  `Radiation_Therapist` varchar(13) DEFAULT NULL,
  `Nurse` varchar(5) DEFAULT NULL,
  `Registered_Nurse` varchar(16) DEFAULT NULL,
  `Enrolled_Nurse` varchar(13) DEFAULT NULL,
  `Midwife` varchar(7) DEFAULT NULL,
  `Occupational_Therapist` varchar(21) DEFAULT NULL,
  `Optometrist` varchar(11) DEFAULT NULL,
  `Osteopath` varchar(9) DEFAULT NULL,
  `Physiotherapist` varchar(15) DEFAULT NULL,
  `Physical_Therapist` varchar(17) DEFAULT NULL,
  `Podiatrist` varchar(10) DEFAULT NULL,
  `Psychologist` varchar(12) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `weekdays`
--

CREATE TABLE `weekdays` (
  `WeekDayName` varchar(9) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `appointment`
--
ALTER TABLE `appointment`
  ADD PRIMARY KEY (`ApptDate`,`ApptStartTime`);

--
-- Indexes for table `practitioner`
--
ALTER TABLE `practitioner`
  ADD PRIMARY KEY (`Practioner_ID`);

--
-- Indexes for table `practitionertype`
--
ALTER TABLE `practitionertype`
  ADD PRIMARY KEY (`PractitionerType`);

--
-- Indexes for table `weekdays`
--
ALTER TABLE `weekdays`
  ADD PRIMARY KEY (`WeekDayName`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
