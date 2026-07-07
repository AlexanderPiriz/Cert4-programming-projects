-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 20, 2025 at 11:18 AM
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
-- Database: `medicalpractice`
--

-- --------------------------------------------------------

--
-- Table structure for table `appointment`
--

CREATE TABLE `appointment` (
  `Practitioner_ref` int(11) NOT NULL,
  `AppDate` date NOT NULL,
  `AppStartTime` time NOT NULL,
  `Patient_ref` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `appointment`
--

INSERT INTO `appointment` (`Practitioner_ref`, `AppDate`, `AppStartTime`, `Patient_ref`) VALUES
(10005, '0000-00-00', '00:00:00', 10000);

-- --------------------------------------------------------

--
-- Table structure for table `availability`
--

CREATE TABLE `availability` (
  `WeekDayName` varchar(9) NOT NULL,
  `Practitioner` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `patient`
--

CREATE TABLE `patient` (
  `Patient_ID` int(11) NOT NULL,
  `Title` varchar(3) NOT NULL,
  `First Name` varchar(10) NOT NULL,
  `Middle Initial` varchar(1) NOT NULL,
  `Last Name` varchar(50) NOT NULL,
  `HouseUnitLotNumber` varchar(5) NOT NULL,
  `Street` varchar(50) NOT NULL,
  `Suburb` varchar(50) NOT NULL,
  `State` varchar(3) NOT NULL,
  `PostCode` char(4) NOT NULL,
  `HomePhone` char(10) NOT NULL,
  `MobilePhone` char(10) NOT NULL,
  `MedicareNumber` char(16) NOT NULL,
  `DateOfBirth` date NOT NULL,
  `Gender` char(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `patient`
--

INSERT INTO `patient` (`Patient_ID`, `Title`, `First Name`, `Middle Initial`, `Last Name`, `HouseUnitLotNumber`, `Street`, `Suburb`, `State`, `PostCode`, `HomePhone`, `MobilePhone`, `MedicareNumber`, `DateOfBirth`, `Gender`) VALUES
(10000, ' \'M', ' \'Mackenzi', ' ', ' \'Fleetwood\'', ' \'233', ' \'Dreaming Street\'', ' \'Roseville\'', ' \'N', ' \'20', ' \'02986547', ' \'04653754', ' \'72534183564782', '0000-00-00', ' \'male\''),
(10001, ' \'M', ' \'Jane\'', ' ', ' \'Killingsworth\'', ' \'34\'', ' \'Southern Road\'', ' \'Yarramundi\'', ' \'N', ' \'27', ' \'02346543', ' \'03421346', ' \'93652436401836', '0000-00-00', ' \'female\''),
(10002, ' \'M', ' \'Peter\'', ' ', ' \'Leons\'', ' \'21\'', ' \'Constitution Drive\'', ' \'West Hoxton\'', ' \'N', ' \'21', ' \'02765391', ' \'01253649', ' \'18736529455789', '0000-00-00', ' \'male\''),
(10003, ' \'M', ' \'Phill\'', ' ', ' \'Greggan\'', ' \'42\'', ' \'Donn Lane\'', ' \'Killara\'', ' \'N', ' \'20', ' \'02765487', ' \'12343267', ' \'64736457823456', '0000-00-00', ' \'male\''),
(10004, ' \'D', ' \'John\'', ' ', ' \'Ward\'', ' \'332', ' \'Tomorrow Road\'', ' \'Chatswood\'', ' \'N', ' \'24', ' \'48473838', ' \'48383827', ' \'47382948484848', '0000-00-00', ' \'male\''),
(10005, ' \'M', ' \'Mary\'', ' ', ' \'Brown\'', ' \'Lot', ' \'Johnston Road\'', ' \'Warwick Farm\'', ' \'N', ' \'21', ' \'02974652', ' \'04173352', ' \'93562733211765', '0000-00-00', ' \'female\''),
(10006, ' \'M', ' \'Terrence', ' ', ' \'Hill\'', ' \'43\'', ' \'Somerland Road\'', ' \'La Perouse\'', ' \'N', ' \'29', ' \'02666454', ' \'03652435', ' \'63635253535353', '0000-00-00', ' \'male\''),
(10007, ' \'M', ' \'Adrian\'', ' ', ' \'Tamerkand\'', ' \'44\'', ' \'The Hill Road\'', ' \'Macquarie Fields\'', ' \'N', ' \'27', ' \'02765467', ' \'48484737', ' \'98636525276373', '0000-00-00', ' \'male\''),
(10008, ' \'M', ' \'Joan\'', ' ', ' \'Wothers\'', ' \'32\'', ' \'Slapping Street\'', ' \'Mount Lewis\'', ' \'N', ' \'23', ' \'12948487', ' \'84847373', ' \'94847461253647', '0000-00-00', ' \'female\''),
(10009, ' \'M', ' \'Caroline', ' ', ' \'Barrette\'', ' \'44\'', ' \'Biggramham Road\'', ' \'St Kilda\'', ' \'V', ' \'43', ' \'03847362', ' \'93838273', ' \'12345657254637', '0000-00-00', ' \'female\''),
(10010, ' \'M', ' \'Wendy\'', ' ', ' \'Pilington\'', ' \'182', ' \'Parramatta Road\'', ' \'Lidcombe\'', ' \'N', ' \'23', ' \'48373838', ' \'84738383', ' \'84837276162738', '0000-00-00', ' \'female\'');

-- --------------------------------------------------------

--
-- Table structure for table `practitioner`
--

CREATE TABLE `practitioner` (
  `Practitioner_ID` int(6) NOT NULL,
  `MedicalRegistrationNumber` char(11) NOT NULL,
  `Title` varchar(20) NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `MiddleInitial` char(1) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `HomeUnitLotNum` varchar(5) NOT NULL,
  `Street` varchar(50) NOT NULL,
  `Suburb` varchar(50) NOT NULL,
  `State` varchar(3) NOT NULL,
  `PostCode` char(4) NOT NULL,
  `HomePhone` char(8) NOT NULL,
  `MobilePhone` char(8) NOT NULL,
  `MedicareNumber` char(16) NOT NULL,
  `DateOfBirth` date NOT NULL,
  `PractitionerType_Ref` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `practitionertype`
--

CREATE TABLE `practitionertype` (
  `PractitionerType` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci COMMENT='PractitionerType';

--
-- Dumping data for table `practitionertype`
--

INSERT INTO `practitionertype` (`PractitionerType`) VALUES
('\'Diagnostic radiographer\''),
('\'Enrolled nurse\''),
('\'Medical Practitioner (Doctor or GP)\''),
('\'Medical radiation practitioner\''),
('\'Midwife\''),
('\'Nurse\''),
('\'Occupational therapist\''),
('\'Optometrist\''),
('\'Osteopath\''),
('\'Physical therapist\''),
('\'Physiotherapist\''),
('\'Podiatrist\''),
('\'Psychologist\''),
('\'Radiation therapist\''),
('\'Registered nurse\'');

-- --------------------------------------------------------

--
-- Table structure for table `weekdays`
--

CREATE TABLE `weekdays` (
  `WeekDayName` varchar(9) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `weekdays`
--

INSERT INTO `weekdays` (`WeekDayName`) VALUES
('\'Friday\''),
('\'Monday\''),
('\'Thursday'),
('\'Tuesday\''),
('\'Wednesda');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `appointment`
--
ALTER TABLE `appointment`
  ADD PRIMARY KEY (`AppDate`),
  ADD UNIQUE KEY `AppDate` (`AppDate`),
  ADD UNIQUE KEY `AppStartTime` (`AppStartTime`),
  ADD UNIQUE KEY `Patient_ref` (`Patient_ref`),
  ADD KEY `Patient` (`Patient_ref`);

--
-- Indexes for table `availability`
--
ALTER TABLE `availability`
  ADD KEY `Practitioner` (`Practitioner`);

--
-- Indexes for table `patient`
--
ALTER TABLE `patient`
  ADD PRIMARY KEY (`Patient_ID`),
  ADD KEY `Patient_ID` (`Patient_ID`);

--
-- Indexes for table `practitioner`
--
ALTER TABLE `practitioner`
  ADD PRIMARY KEY (`Practitioner_ID`),
  ADD UNIQUE KEY `MedicalRegistrationNumber` (`MedicalRegistrationNumber`),
  ADD KEY `Practitioner_ID` (`Practitioner_ID`),
  ADD KEY `Practitioner_ID_2` (`Practitioner_ID`),
  ADD KEY `Practitioner_ID_3` (`Practitioner_ID`);

--
-- Indexes for table `practitionertype`
--
ALTER TABLE `practitionertype`
  ADD PRIMARY KEY (`PractitionerType`);

--
-- Indexes for table `weekdays`
--
ALTER TABLE `weekdays`
  ADD PRIMARY KEY (`WeekDayName`),
  ADD KEY `WeekDayName` (`WeekDayName`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `practitioner`
--
ALTER TABLE `practitioner`
  MODIFY `Practitioner_ID` int(6) NOT NULL AUTO_INCREMENT;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `appointment`
--
ALTER TABLE `appointment`
  ADD CONSTRAINT `appointment_ibfk_1` FOREIGN KEY (`Patient_ref`) REFERENCES `appointment` (`Patient_ref`);

--
-- Constraints for table `availability`
--
ALTER TABLE `availability`
  ADD CONSTRAINT `availability_ibfk_1` FOREIGN KEY (`Practitioner`) REFERENCES `practitioner` (`Practitioner_ID`);

--
-- Constraints for table `patient`
--
ALTER TABLE `patient`
  ADD CONSTRAINT `patient_ibfk_1` FOREIGN KEY (`Patient_ID`) REFERENCES `patient` (`Patient_ID`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
