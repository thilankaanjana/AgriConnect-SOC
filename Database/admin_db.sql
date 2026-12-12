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
-- Database: `admin_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `admin`
--

DROP TABLE IF EXISTS `admin`;
CREATE TABLE IF NOT EXISTS `admin` (
  `AdminID` int NOT NULL AUTO_INCREMENT,
  `FirstName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `LastName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ContactNo` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Password` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProfilePic` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Address` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `District` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AccountStatus` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Active',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`AdminID`),
  UNIQUE KEY `uq_admin_contact` (`ContactNo`),
  UNIQUE KEY `uq_admin_email` (`Email`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `admin`
--

INSERT INTO `admin` (`AdminID`, `FirstName`, `LastName`, `ContactNo`, `Email`, `Password`, `ProfilePic`, `Address`, `District`, `AccountStatus`, `CreatedAt`) VALUES
(1, 'System', 'Administrator', '0701234567', 'admin@agriconnect.lk', 'AQAAAAIAAYagAAAAEL8ub3tiMD5lOvC8KBl1wO9XsulBoGwjjjGDLqgjAVUvXMZRQ1ZA1JWSP9oFpGD3vg==', NULL, 'Colombo 07', 'Kurunegala', 'Active', '2026-12-06 07:58:31');

-- --------------------------------------------------------

--
-- Table structure for table `admin_notification`
--

DROP TABLE IF EXISTS `admin_notification`;
CREATE TABLE IF NOT EXISTS `admin_notification` (
  `NotificationID` int NOT NULL AUTO_INCREMENT,
  `AdminID` int NOT NULL,
  `Title` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Notification',
  `Message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Link` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceType` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceID` int DEFAULT NULL,
  `IsRead` tinyint(1) NOT NULL DEFAULT '0',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`NotificationID`),
  KEY `idx_admin_notif_admin` (`AdminID`),
  KEY `idx_admin_notif_read` (`IsRead`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `admin_notification`
--

INSERT INTO `admin_notification` (`NotificationID`, `AdminID`, `Title`, `Message`, `Link`, `ReferenceType`, `ReferenceID`, `IsRead`, `CreatedAt`) VALUES
(1, 1, 'New Farmer registration', 'Sanduni Ekanayake registered as a Farmer and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:26:38'),
(2, 1, 'New Farmer registration', 'Gamini Herath registered as a Farmer and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:29:19'),
(4, 1, 'New Supplier registration', 'Sabaragamuwa Seeds registered as a Supplier and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:35:51'),
(5, 1, 'New Supplier registration', 'Ruhuna Crops registered as a Supplier and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:37:10'),
(6, 1, 'New Supplier registration', 'Dambulla Wholesale registered as a Supplier and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:39:24'),
(7, 1, 'New Supplier registration', 'Ceylon Fertilizers registered as a Supplier and is waiting for approval.', '~/Admin/Users.aspx', 'User', NULL, 1, '2026-12-12 17:40:33');

-- --------------------------------------------------------

--
-- Table structure for table `auditlog`
--

DROP TABLE IF EXISTS `auditlog`;
CREATE TABLE IF NOT EXISTS `auditlog` (
  `LogID` int NOT NULL AUTO_INCREMENT,
  `AdminID` int DEFAULT NULL,
  `UserID` int NOT NULL,
  `ActorName` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `UserRole` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ActionType` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Details` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  `Timestamp` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`LogID`),
  KEY `idx_auditlog_admin` (`AdminID`),
  KEY `idx_auditlog_role` (`UserRole`),
  KEY `idx_auditlog_time` (`Timestamp`)
) ENGINE=InnoDB AUTO_INCREMENT=49 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `auditlog`
--

INSERT INTO `auditlog` (`LogID`, `AdminID`, `UserID`, `ActorName`, `UserRole`, `ActionType`, `Details`, `Timestamp`) VALUES
(1, NULL, 1, 'System Administrator', 'Admin', 'Created Officer Account', 'Created Agriculture Officer account for Nimal Silva (Kurunegala)', '2026-12-06 08:20:35'),
(2, NULL, 1, 'System Administrator', 'Admin', 'Profile Updated', 'Administrator updated personal profile details', '2026-12-06 16:48:16'),
(3, NULL, 1, 'Kamal Perera', 'Farmer', 'Submitted supply request for fertilizer', NULL, '2026-12-09 14:37:15'),
(4, NULL, 1, 'Nimal Silva', 'Officer', 'Approved supply request 1', NULL, '2026-12-09 14:52:53'),
(5, NULL, 1, 'Green Agro Supplies', 'Supplier', 'Submitted quotation for request 1', NULL, '2026-12-09 15:02:39'),
(6, NULL, 1, 'Kamal Perera', 'Farmer', 'Published crop listing: tomato', NULL, '2026-12-09 15:40:59'),
(7, NULL, 1, 'Kamal Perera', 'Farmer', 'Accepted buyer order BUY1', NULL, '2026-12-09 15:45:47'),
(8, NULL, 1, 'Kamal Perera', 'Farmer', 'Confirmed order for quotation 1', NULL, '2026-12-09 15:48:37'),
(9, NULL, 3, 'Sunethra Bandara', 'Farmer', 'Published crop listing: cabbage', NULL, '2026-12-10 17:23:56'),
(10, NULL, 1, 'Kamal Perera', 'Farmer', 'Published crop listing: pinapple', NULL, '2026-12-10 17:39:09'),
(11, NULL, 6, 'Kusuma Rathnayake', 'Farmer', 'Published crop listing: chickpeas', NULL, '2026-12-10 17:43:13'),
(12, NULL, 6, 'Kusuma Rathnayake', 'Farmer', 'Published crop listing: Karthakolomban mango', NULL, '2026-12-10 17:47:25'),
(13, NULL, 6, 'Kusuma Rathnayake', 'Farmer', 'Published crop listing: vilad mango', NULL, '2026-12-10 17:51:40'),
(14, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Published crop listing: carrot', NULL, '2026-12-10 17:57:19'),
(15, NULL, 7, 'Tharindu Dissanayake', 'Farmer', 'Published crop listing: eggplant', NULL, '2026-12-10 18:45:17'),
(16, NULL, 7, 'Tharindu Dissanayake', 'Farmer', 'Published crop listing: potato', NULL, '2026-12-10 18:49:23'),
(17, NULL, 7, 'Tharindu Dissanayake', 'Farmer', 'Published crop listing: corn', NULL, '2026-12-10 18:52:49'),
(18, NULL, 7, 'Tharindu Dissanayake', 'Farmer', 'Published crop listing: avocado', NULL, '2026-12-10 18:54:55'),
(19, NULL, 7, 'Tharindu Dissanayake', 'Farmer', 'Published crop listing: pumpkin', NULL, '2026-12-10 19:05:14'),
(20, NULL, 10, 'Pradeep Karunaratne', 'Farmer', 'Published crop listing: beetroot', NULL, '2026-12-10 19:10:50'),
(21, NULL, 10, 'Pradeep Karunaratne', 'Farmer', 'Published crop listing: leek', NULL, '2026-12-10 19:13:06'),
(22, NULL, 10, 'Pradeep Karunaratne', 'Farmer', 'Published crop listing: strawberry', NULL, '2026-12-10 19:14:38'),
(23, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Published crop listing: okra', NULL, '2026-12-10 19:17:17'),
(24, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Published crop listing: watermelon', NULL, '2026-12-10 19:18:51'),
(25, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Published crop listing: mung bean', NULL, '2026-12-10 19:20:29'),
(26, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Submitted supply request for Urea Fertilizer', NULL, '2026-12-10 20:03:54'),
(27, NULL, 5, 'Chaminda Wickramasinghe', 'Farmer', 'Submitted supply request for Bg 352 Certified Seed Paddy', NULL, '2026-12-10 20:04:31'),
(28, NULL, 2, 'Nimal Perera', 'Farmer', 'Submitted supply request for Organic Compost Fertilizer', NULL, '2026-12-10 20:06:40'),
(29, NULL, 3, 'Sunethra Bandara', 'Farmer', 'Submitted supply request for Pre-emergent Paddy Weedicide', NULL, '2026-12-10 20:08:27'),
(30, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Submitted supply request for Hybrid Carrot Seeds (New Kuroda)', NULL, '2026-12-10 20:09:46'),
(31, NULL, 5, 'Anoma Rajapaksha', 'Officer', 'Approved supply request 2', NULL, '2026-12-10 20:22:36'),
(32, NULL, 2, 'Nimal Perera', 'Farmer', 'Submitted supply request for Calcium Ammonium Nitrate', NULL, '2026-12-11 19:54:57'),
(33, NULL, 3, 'Chandrika Pathirana', 'Officer', 'Approved supply request 7', NULL, '2026-12-11 19:55:53'),
(34, NULL, 3, 'Chandrika Pathirana', 'Officer', 'Approved supply request 4', NULL, '2026-12-11 19:56:10'),
(35, NULL, 5, 'Wayamba Farms', 'Supplier', 'Submitted quotation for request 7', NULL, '2026-12-11 19:58:40'),
(36, NULL, 5, 'Wayamba Farms', 'Supplier', 'Submitted quotation for request 4', NULL, '2026-12-11 20:00:18'),
(37, NULL, 6, 'Kusuma Rathnayake', 'Farmer', 'Submitted supply request for Urea Fertilizer', NULL, '2026-12-12 15:40:51'),
(38, NULL, 6, 'Kusuma Rathnayake', 'Farmer', 'Submitted supply request for Urea Fertilizer 50kg', NULL, '2026-12-12 15:41:38'),
(39, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: White Radish', NULL, '2026-12-12 16:49:31'),
(40, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: Green Beans', NULL, '2026-12-12 16:51:18'),
(41, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: Cowpea (Kawupi)', NULL, '2026-12-12 16:55:42'),
(42, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: Red Onions (Shallots)', NULL, '2026-12-12 16:59:06'),
(43, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: Green Chilies', NULL, '2026-12-12 17:01:55'),
(44, NULL, 4, 'Ruwan Jayasinghe', 'Farmer', 'Published crop listing: Mangosteen', NULL, '2026-12-12 17:09:12'),
(45, NULL, 2, 'Nimal Perera', 'Farmer', 'Confirmed order for quotation 2', NULL, '2026-12-12 17:50:41'),
(46, NULL, 2, 'Nimal Perera', 'Farmer', 'Submitted supply request for Green Chili Seeds (MI-2 - 50g)', NULL, '2026-12-12 17:52:41'),
(47, NULL, 3, 'Chandrika Pathirana', 'Officer', 'Approved supply request 9', NULL, '2026-12-12 18:07:06'),
(48, NULL, 5, 'Wayamba Farms', 'Supplier', 'Submitted quotation for request 9', NULL, '2026-12-12 18:11:12');

-- --------------------------------------------------------

--
-- Table structure for table `service_health_log`
--

DROP TABLE IF EXISTS `service_health_log`;
CREATE TABLE IF NOT EXISTS `service_health_log` (
  `HealthLogID` int NOT NULL AUTO_INCREMENT,
  `ServiceID` int NOT NULL,
  `Status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ResponseTimeMs` int DEFAULT NULL,
  `HttpStatusCode` int DEFAULT NULL,
  `ErrorMessage` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CheckedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`HealthLogID`),
  KEY `idx_healthlog_service` (`ServiceID`),
  KEY `idx_healthlog_checked` (`CheckedAt`)
) ENGINE=InnoDB AUTO_INCREMENT=97 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `service_health_log`
--

INSERT INTO `service_health_log` (`HealthLogID`, `ServiceID`, `Status`, `ResponseTimeMs`, `HttpStatusCode`, `ErrorMessage`, `CheckedAt`) VALUES
(1, 1, 'Online', 6, 200, NULL, '2026-12-12 15:21:26'),
(2, 2, 'Online', 9, 200, NULL, '2026-12-12 15:21:26'),
(3, 3, 'Online', 9, 200, NULL, '2026-12-12 15:21:26'),
(4, 4, 'Online', 8, 200, NULL, '2026-12-12 15:21:26'),
(5, 1, 'Online', 0, 200, NULL, '2026-12-12 15:21:34'),
(6, 2, 'Online', 0, 200, NULL, '2026-12-12 15:21:34'),
(7, 3, 'Online', 0, 200, NULL, '2026-12-12 15:21:34'),
(8, 4, 'Online', 0, 200, NULL, '2026-12-12 15:21:34'),
(9, 1, 'Online', 0, 200, NULL, '2026-12-12 15:21:49'),
(10, 2, 'Online', 1, 200, NULL, '2026-12-12 15:21:49'),
(11, 3, 'Online', 1, 200, NULL, '2026-12-12 15:21:49'),
(12, 4, 'Online', 1, 200, NULL, '2026-12-12 15:21:49'),
(13, 1, 'Online', 0, 200, NULL, '2026-12-12 15:21:49'),
(14, 2, 'Online', 0, 200, NULL, '2026-12-12 15:21:49'),
(15, 3, 'Online', 0, 200, NULL, '2026-12-12 15:21:49'),
(16, 4, 'Online', 0, 200, NULL, '2026-12-12 15:21:49'),
(17, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(18, 2, 'Online', 1, 200, NULL, '2026-12-12 15:22:05'),
(19, 3, 'Online', 1, 200, NULL, '2026-12-12 15:22:05'),
(20, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(21, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(22, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(23, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(24, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:05'),
(25, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(26, 2, 'Online', 1, 200, NULL, '2026-12-12 15:22:21'),
(27, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(28, 4, 'Online', 1, 200, NULL, '2026-12-12 15:22:21'),
(29, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(30, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(31, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(32, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:21'),
(33, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(34, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(35, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(36, 4, 'Online', 1, 200, NULL, '2026-12-12 15:22:36'),
(37, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(38, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(39, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(40, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:36'),
(41, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(42, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(43, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(44, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(45, 1, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(46, 2, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(47, 3, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(48, 4, 'Online', 0, 200, NULL, '2026-12-12 15:22:52'),
(49, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(50, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(51, 3, 'Online', 1, 200, NULL, '2026-12-12 15:23:08'),
(52, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(53, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(54, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(55, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(56, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:08'),
(57, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(58, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(59, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(60, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(61, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(62, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(63, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(64, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:24'),
(65, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(66, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(67, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(68, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(69, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(70, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(71, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(72, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:39'),
(73, 1, 'Online', 0, 200, NULL, '2026-12-12 15:23:43'),
(74, 2, 'Online', 0, 200, NULL, '2026-12-12 15:23:43'),
(75, 3, 'Online', 0, 200, NULL, '2026-12-12 15:23:43'),
(76, 4, 'Online', 0, 200, NULL, '2026-12-12 15:23:43'),
(77, 1, 'Online', 2, 200, NULL, '2026-12-12 15:33:14'),
(78, 2, 'Online', 4, 200, NULL, '2026-12-12 15:33:14'),
(79, 3, 'Online', 4, 200, NULL, '2026-12-12 15:33:14'),
(80, 4, 'Online', 4, 200, NULL, '2026-12-12 15:33:14'),
(81, 1, 'Online', 2, 200, NULL, '2026-12-12 15:44:35'),
(82, 2, 'Online', 4, 200, NULL, '2026-12-12 15:44:35'),
(83, 3, 'Online', 4, 200, NULL, '2026-12-12 15:44:35'),
(84, 4, 'Online', 4, 200, NULL, '2026-12-12 15:44:35'),
(85, 1, 'Online', 4, 200, NULL, '2026-12-12 15:46:43'),
(86, 2, 'Online', 4, 200, NULL, '2026-12-12 15:46:43'),
(87, 3, 'Online', 4, 200, NULL, '2026-12-12 15:46:43'),
(88, 4, 'Online', 2, 200, NULL, '2026-12-12 15:46:43'),
(89, 1, 'Online', 1, 200, NULL, '2026-12-12 16:25:59'),
(90, 2, 'Online', 4, 200, NULL, '2026-12-12 16:25:59'),
(91, 3, 'Online', 4, 200, NULL, '2026-12-12 16:25:59'),
(92, 4, 'Online', 3, 200, NULL, '2026-12-12 16:25:59'),
(93, 1, 'Online', 4, 200, NULL, '2026-12-12 17:57:15'),
(94, 2, 'Online', 4, 200, NULL, '2026-12-12 17:57:15'),
(95, 3, 'Online', 4, 200, NULL, '2026-12-12 17:57:15'),
(96, 4, 'Online', 2, 200, NULL, '2026-12-12 17:57:15');

-- --------------------------------------------------------

--
-- Table structure for table `service_registry`
--

DROP TABLE IF EXISTS `service_registry`;
CREATE TABLE IF NOT EXISTS `service_registry` (
  `ServiceID` int NOT NULL AUTO_INCREMENT,
  `ManagedByAdminID` int DEFAULT NULL,
  `ServiceName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `BaseUrl` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `HealthEndpoint` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '/health',
  `IsActive` tinyint(1) NOT NULL DEFAULT '1',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ServiceID`),
  UNIQUE KEY `uq_service_name` (`ServiceName`),
  KEY `idx_service_admin` (`ManagedByAdminID`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `service_registry`
--

INSERT INTO `service_registry` (`ServiceID`, `ManagedByAdminID`, `ServiceName`, `BaseUrl`, `HealthEndpoint`, `IsActive`, `CreatedAt`) VALUES
(1, NULL, 'FarmerService', 'http://localhost:5001', '/health', 1, '2026-11-28 16:14:17'),
(2, NULL, 'SupplierService', 'http://localhost:5002', '/health', 1, '2026-11-28 16:14:17'),
(3, NULL, 'OfficerService', 'http://localhost:5003', '/health', 1, '2026-11-28 16:14:17'),
(4, NULL, 'AdminService', 'http://localhost:5004', '/health', 1, '2026-11-28 16:14:17');

--
-- Constraints for dumped tables
--

--
-- Constraints for table `admin_notification`
--
ALTER TABLE `admin_notification`
  ADD CONSTRAINT `fk_admin_notif_admin` FOREIGN KEY (`AdminID`) REFERENCES `admin` (`AdminID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `auditlog`
--
ALTER TABLE `auditlog`
  ADD CONSTRAINT `fk_auditlog_admin` FOREIGN KEY (`AdminID`) REFERENCES `admin` (`AdminID`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Constraints for table `service_registry`
--
ALTER TABLE `service_registry`
  ADD CONSTRAINT `fk_service_admin` FOREIGN KEY (`ManagedByAdminID`) REFERENCES `admin` (`AdminID`) ON DELETE SET NULL ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
