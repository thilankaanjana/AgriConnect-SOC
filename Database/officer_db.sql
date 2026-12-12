-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Dec 12, 2026 at 06:39 PM
-- Server version: 8.4.7
-- PHP Version: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `officer_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `advisory`
--

DROP TABLE IF EXISTS `advisory`;
CREATE TABLE IF NOT EXISTS `advisory` (
  `AdvisoryID` int NOT NULL AUTO_INCREMENT,
  `OfficerID` int NOT NULL,
  `RequestID` int DEFAULT NULL,
  `AdvisoryType` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'PublicGuideline',
  `TargetCrop` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'General',
  `Topic` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Officer Recommendation',
  `Message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `AttachmentImage` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `SeverityLevel` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Medium',
  `PublishedDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`AdvisoryID`),
  KEY `idx_advisory_officer` (`OfficerID`),
  KEY `idx_advisory_request` (`RequestID`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `advisory`
--

INSERT INTO `advisory` (`AdvisoryID`, `OfficerID`, `RequestID`, `AdvisoryType`, `TargetCrop`, `Topic`, `Message`, `AttachmentImage`, `SeverityLevel`, `PublishedDate`) VALUES
(1, 5, 2, 'Recommendation', 'Urea Fertilizer', 'Recommendation for REQ2', 'Apply Urea in three split doses rather than all at once: apply 30% at 2 weeks after sowing, 40% at 4 weeks (active tillering stage), and the remaining 30% at 6 weeks (panicle initiation). Ensure the paddy field has shallow standing water (2–3 cm) during application to prevent nitrogen loss, and avoid applying just before heavy rainfall.', NULL, 'Medium', '2026-12-10 20:24:35'),
(2, 5, NULL, 'PublicGuideline', 'General', 'Post-Harvest Handling and Grading Standards for Fresh Vegetables', 'Harvest vegetables early in the morning to preserve moisture and shelf life. Clean produce of soil, sort out damaged or pest-infested items, and pack crops in ventilated plastic crates instead of tightly stuffed polythene sacks to minimize bruising during transport to buyers.', NULL, 'Medium', '2026-12-10 20:25:19'),
(3, 3, NULL, 'PublicGuideline', 'General', 'Water Management & Drainage for Maha Season Paddy Cultivation', 'Clear all field bunds and drainage canals before heavy inter-monsoonal rains begin to prevent waterlogging and root rot. Maintain a shallow water level of 2–3 cm during the tillering stage to encourage healthy root development, and drain fields completely 10–14 days prior to harvesting for uniform grain ripening.', NULL, 'Medium', '2026-12-12 15:27:47'),
(4, 3, 7, 'Recommendation', 'Calcium Ammonium Nitrate', 'Recommendation for REQ7', 'Apply Calcium Ammonium Nitrate (CAN) as a top dressing during the active vegetative growth stage, roughly 3 to 4 weeks after planting. Ensure the soil is moist before application—ideally right after light rain or irrigation—to prevent nitrogen volatilization and root burn. Split the total recommended dosage into two applications two weeks apart for optimal nutrient uptake, and avoid applying during heavy monsoon rains to prevent nutrient leaching.', NULL, 'Medium', '2026-12-12 15:28:13'),
(5, 3, 4, 'Recommendation', 'Organic Compost Fertilizer', 'Recommendation for REQ4', 'ncorporate the organic compost fertilizer into the topsoil 10 to 14 days prior to planting or transplanting to allow full microbial integration. Apply at a rate of 5 to 10 metric tons per hectare depending on existing soil fertility, and mix thoroughly to a depth of 15 cm. Ensure adequate soil moisture immediately after application to activate beneficial soil microorganisms and improve nutrient availability for early root establishment.', NULL, 'Medium', '2026-12-12 15:29:31'),
(6, 3, NULL, 'PublicGuideline', 'General', 'Improving Soil Organic Matter Before Vegetable Planting', '• Incorporate 10–15 tons per hectare of well-decomposed compost or poultry manure into the soil at least two weeks before transplanting vegetable seedlings. Conducting a basic soil pH test prior to basal fertilizer application helps prevent nutrient lockup and reduces unnecessary chemical fertilizer costs.', NULL, 'Medium', '2026-12-12 15:29:43'),
(7, 3, NULL, 'PublicGuideline', 'General', 'Preventing Fungal Blight in Upcountry & Lowcountry Vegetables', '• Maintain proper plant spacing to improve air circulation and reduce leaf wetness during humid weather. Avoid overhead irrigation late in the evening, remove infected lower leaves immediately, and apply recommended copper-based or biological fungicides preventatively at the first sign of leaf spotting.', NULL, 'Medium', '2026-12-12 15:30:30');

-- --------------------------------------------------------

--
-- Table structure for table `approval`
--

DROP TABLE IF EXISTS `approval`;
CREATE TABLE IF NOT EXISTS `approval` (
  `ApprovalID` int NOT NULL AUTO_INCREMENT,
  `OfficerID` int NOT NULL,
  `RequestID` int NOT NULL,
  `QuotationID` int DEFAULT NULL,
  `SupplierID` int DEFAULT NULL,
  `VerificationType` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ComplianceStatus` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `Status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `PassedChecks` int NOT NULL DEFAULT '0',
  `TotalChecks` int NOT NULL DEFAULT '3',
  `Remarks` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `ActionDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ApprovalID`),
  KEY `idx_approval_officer` (`OfficerID`),
  KEY `idx_approval_request` (`RequestID`),
  KEY `idx_approval_quotation` (`QuotationID`),
  KEY `idx_approval_supplier` (`SupplierID`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `approval`
--

INSERT INTO `approval` (`ApprovalID`, `OfficerID`, `RequestID`, `QuotationID`, `SupplierID`, `VerificationType`, `ComplianceStatus`, `Status`, `PassedChecks`, `TotalChecks`, `Remarks`, `ActionDate`) VALUES
(2, 1, 1, 1, NULL, 'Quotation', 'Compliant', 'Approved', 3, 3, NULL, '2026-12-09 15:06:03'),
(3, 3, 7, NULL, NULL, 'SupplyRequest', 'Compliant', 'Approved', 3, 3, NULL, '2026-12-11 19:55:53'),
(4, 3, 4, NULL, NULL, 'SupplyRequest', 'Compliant', 'Approved', 3, 3, NULL, '2026-12-11 19:56:10'),
(5, 3, 4, 2, NULL, 'Quotation', 'Compliant', 'Approved', 3, 3, 'try to deliver on time', '2026-12-12 15:25:32'),
(6, 3, 9, NULL, NULL, 'SupplyRequest', 'Compliant', 'Approved', 3, 3, NULL, '2026-12-12 18:07:06'),
(7, 1, 9, 3, NULL, 'Quotation', 'Compliant', 'Approved', 3, 3, NULL, '2026-12-12 18:13:45');

-- --------------------------------------------------------

--
-- Table structure for table `officer`
--

DROP TABLE IF EXISTS `officer`;
CREATE TABLE IF NOT EXISTS `officer` (
  `OfficerID` int NOT NULL AUTO_INCREMENT,
  `EmployeeID` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `FirstName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `LastName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ContactNo` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Password` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProfilePic` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AccountStatus` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Active',
  `AddressLine1` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AddressLine2` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AddressLine3` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `District` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`OfficerID`),
  UNIQUE KEY `uq_officer_contact` (`ContactNo`),
  UNIQUE KEY `uq_officer_email` (`Email`),
  UNIQUE KEY `uq_officer_employee` (`EmployeeID`),
  KEY `idx_officer_district` (`District`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `officer`
--

INSERT INTO `officer` (`OfficerID`, `EmployeeID`, `FirstName`, `LastName`, `ContactNo`, `Email`, `Password`, `ProfilePic`, `AccountStatus`, `AddressLine1`, `AddressLine2`, `AddressLine3`, `District`, `CreatedAt`) VALUES
(1, NULL, 'Nimal', 'Silva', '0751234567', 'nimal.officer@example.com', 'AQAAAAIAAYagAAAAEOXleke5z4Iy6DW6lcJWa6KvdWe83JytxsvDrorMJwrPESlG6IVmOjICVa41g1ah3w==', NULL, 'Active', NULL, NULL, NULL, 'Kurunegala', '2026-12-06 08:20:34'),
(2, NULL, 'Saman', 'Kumara', '0714523890', 'saman.kumara@gmail.com', 'AQAAAAIAAYagAAAAEIQveBkE1+uSxyzPNN3DfEPDogr4lg1mxqBxqa8CLZzUhDVVIYW1N75DR1vDI8NG3g==', NULL, 'Active', NULL, NULL, NULL, 'Ampara', '2026-12-10 15:27:09'),
(3, NULL, 'Chandrika', 'Pathirana', '0778912345', 'chandrika.p@gmail.com', 'AQAAAAIAAYagAAAAEDyMV8Eq+6frNkEpJyRf5HOKB+KSYOViWDIjqtIeCMKrCa5wZIUdtYdhkt9y9Qf6+g==', NULL, 'Active', NULL, NULL, NULL, 'Kurunegala', '2026-12-10 16:00:21'),
(4, NULL, 'Lalith', 'Wijesekara', '0762345678', 'lalith.wije@gmail.com', 'AQAAAAIAAYagAAAAEFBBkmhIQCFwM1vLkCJYGADaLHXQmyTtJLIQ6nyIiP73FUl4M3QwDw9FaoM8C36omg==', NULL, 'Active', NULL, NULL, NULL, 'Anuradhapura', '2026-12-10 16:08:48'),
(5, NULL, 'Anoma', 'Rajapaksha', '0703456789', 'anoma.raja@gmail.com', 'AQAAAAIAAYagAAAAENJ4c1TTp3y1FAdvym93PBVNdjcHzrYsSWzSTlVakLKVVsu0dwirh4fMDyVgGfM1nA==', NULL, 'Active', NULL, NULL, NULL, 'Polonnaruwa', '2026-12-10 16:10:00'),
(6, NULL, 'Ranjith', 'Amarasinghe', '0754567890', 'ranjith.amara@gmail.com', 'AQAAAAIAAYagAAAAEI+Wopj719KoiIe2ZztWmRIuz97FUl2Ks/CTpJB8IxGZaFdh1PpDaYzeV0Jaa/M3ng==', NULL, 'Active', NULL, NULL, NULL, 'Kandy', '2026-12-10 16:10:44'),
(7, NULL, 'Kumudini', 'Silva', '0785678901', 'kumudini.silva@gmail.com', 'AQAAAAIAAYagAAAAEEJmIzGKV6OhL0k4VkUyhSCc7YJ+QcoV9hR9+PnPgW9NgkunTAl4u32jPZp/QciNzQ==', NULL, 'Active', NULL, NULL, NULL, 'Matale', '2026-12-10 16:11:18'),
(8, NULL, 'Jagath', 'Tennakoon', '0726789012', 'jagath.tenna@gmail.com', 'AQAAAAIAAYagAAAAEN26Dn3SIH6CsHg6N10rjV//bSMWhSALqEnXjc/h4LBqF8We6LL/WsORh3esLLMF3w==', NULL, 'Active', NULL, NULL, NULL, 'Nuwara Eliya', '2026-12-10 16:40:28'),
(9, NULL, 'Nirmala', 'Bandara', '0777890123', 'nirmala.bandara@gmail.com', 'AQAAAAIAAYagAAAAELrv1fQ+DKYHWb6tlP/2FiQUls0zRVA9608m9mJgYWZdiaMJdwZvoN0BdJMloRqcJg==', NULL, 'Active', NULL, NULL, NULL, 'Badulla', '2026-12-10 16:41:35');

-- --------------------------------------------------------

--
-- Table structure for table `officer_notification`
--

DROP TABLE IF EXISTS `officer_notification`;
CREATE TABLE IF NOT EXISTS `officer_notification` (
  `NotificationID` int NOT NULL AUTO_INCREMENT,
  `OfficerID` int NOT NULL,
  `Title` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Notification',
  `Message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Link` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceType` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceID` int DEFAULT NULL,
  `IsRead` tinyint(1) NOT NULL DEFAULT '0',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`NotificationID`),
  KEY `idx_officer_notif_officer` (`OfficerID`),
  KEY `idx_officer_notif_read` (`IsRead`)
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `officer_notification`
--

INSERT INTO `officer_notification` (`NotificationID`, `OfficerID`, `Title`, `Message`, `Link`, `ReferenceType`, `ReferenceID`, `IsRead`, `CreatedAt`) VALUES
(1, 1, 'New supply request', 'Kamal Perera requested 50 kg of fertilizer in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-09 14:37:15'),
(2, 1, 'New quotation', 'Green Agro Supplies submitted a quotation for REQ1.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-09 15:02:39'),
(3, 5, 'New supply request', 'Chaminda Wickramasinghe requested 150 kg of Urea Fertilizer in Polonnaruwa.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-10 20:03:54'),
(4, 5, 'New supply request', 'Chaminda Wickramasinghe requested 80 bags of Bg 352 Certified Seed Paddy in Polonnaruwa.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-10 20:04:31'),
(5, 1, 'New supply request', 'Nimal Perera requested 250 kg of Organic Compost Fertilizer in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-10 20:06:40'),
(6, 3, 'New supply request', 'Nimal Perera requested 250 kg of Organic Compost Fertilizer in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-10 20:06:40'),
(7, 4, 'New supply request', 'Sunethra Bandara requested 10 litres of Pre-emergent Paddy Weedicide in Anuradhapura.', '~/Officer/Verifications.aspx', 'Verification', NULL, 0, '2026-12-10 20:08:27'),
(8, 8, 'New supply request', 'Ruwan Jayasinghe requested 5 kg of Hybrid Carrot Seeds (New Kuroda) in Nuwara Eliya.', '~/Officer/Verifications.aspx', 'Verification', NULL, 0, '2026-12-10 20:09:46'),
(9, 1, 'New supply request', 'Nimal Perera requested 10 kg of Calcium Ammonium Nitrate in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 19:54:57'),
(10, 3, 'New supply request', 'Nimal Perera requested 10 kg of Calcium Ammonium Nitrate in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 19:54:57'),
(11, 1, 'New quotation', 'Wayamba Farms submitted a quotation for REQ7.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 19:58:40'),
(12, 3, 'New quotation', 'Wayamba Farms submitted a quotation for REQ7.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 19:58:40'),
(13, 1, 'New quotation', 'Wayamba Farms submitted a quotation for REQ4.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 20:00:18'),
(14, 3, 'New quotation', 'Wayamba Farms submitted a quotation for REQ4.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-11 20:00:18'),
(15, 1, 'New supply request', 'Kusuma Rathnayake requested 10 bags of Urea Fertilizer 50kg in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-12 15:41:38'),
(16, 3, 'New supply request', 'Kusuma Rathnayake requested 10 bags of Urea Fertilizer 50kg in Kurunegala.', '~/Officer/Verifications.aspx', 'Verification', NULL, 0, '2026-12-12 15:41:38'),
(17, 6, 'New supply request', 'Nimal Perera requested 10 bags of Green Chili Seeds (MI-2 - 50g) in Kandy.', '~/Officer/Verifications.aspx', 'Verification', NULL, 0, '2026-12-12 17:52:41'),
(18, 1, 'New quotation', 'Wayamba Farms submitted a quotation for REQ9.', '~/Officer/Verifications.aspx', 'Verification', NULL, 1, '2026-12-12 18:11:12'),
(19, 3, 'New quotation', 'Wayamba Farms submitted a quotation for REQ9.', '~/Officer/Verifications.aspx', 'Verification', NULL, 0, '2026-12-12 18:11:12');

--
-- Constraints for dumped tables
--

--
-- Constraints for table `officer_notification`
--
ALTER TABLE `officer_notification`
  ADD CONSTRAINT `fk_officer_notif_officer` FOREIGN KEY (`OfficerID`) REFERENCES `officer` (`OfficerID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
