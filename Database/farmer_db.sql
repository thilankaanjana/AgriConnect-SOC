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
-- Database: `farmer_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `croplisting`
--

DROP TABLE IF EXISTS `croplisting`;
CREATE TABLE IF NOT EXISTS `croplisting` (
  `CropID` int NOT NULL AUTO_INCREMENT,
  `FarmerID` int NOT NULL,
  `CropName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Variety` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `QualityLabel` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `AvailableQty` decimal(10,2) NOT NULL DEFAULT '0.00',
  `Unit` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'kg',
  `QtyText` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `Location` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ContactNo` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CropImage` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `HarvestDate` date DEFAULT NULL,
  `ExpiryDate` date DEFAULT NULL,
  `Status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Available',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`CropID`),
  KEY `idx_croplisting_farmer` (`FarmerID`),
  KEY `idx_croplisting_status` (`Status`)
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `croplisting`
--

INSERT INTO `croplisting` (`CropID`, `FarmerID`, `CropName`, `Variety`, `QualityLabel`, `AvailableQty`, `Unit`, `QtyText`, `UnitPrice`, `Location`, `ContactNo`, `CropImage`, `HarvestDate`, `ExpiryDate`, `Status`, `CreatedAt`) VALUES
(1, 1, 'tomato', NULL, 'Pesticide-free', 40.00, 'kg', '40 kg', 100.00, 'No 45, Lake Road, Kurunegala', '0771234567', '~/Uploads/crops/651f19b805da447aa776464b4a6c8dc8.jpg', NULL, NULL, 'Available', '2026-12-09 15:40:59'),
(2, 3, 'cabbage', NULL, 'Pesticide-free', 60.00, 'kg', '60 kg', 80.00, '15/B, Mihintale Road, Anuradhapura', '0718923451', '~/Uploads/crops/77c83bbd86444427a35dd25869e8a20a.jpg', NULL, NULL, 'Available', '2026-12-10 17:23:56'),
(3, 1, 'pinapple', NULL, 'Pesticide-free', 30.00, 'kg', '30 kg', 300.00, 'No 45, Lake Road, Kurunegala', '0771234567', '~/Uploads/crops/01dfd44e8aa44f48bfe74acaa6720072.jpg', NULL, NULL, 'Available', '2026-12-10 17:39:09'),
(4, 6, 'chickpeas', NULL, 'Organic', 28.00, 'kg', '28 kg', 400.00, '104, Trincomalee Street, Matale', '0752348901', '~/Uploads/crops/09fb48b2f9ac4913b95e36f09e9180d9.jpg', NULL, NULL, 'Available', '2026-12-10 17:43:13'),
(5, 6, 'Karthakolomban mango', NULL, 'Organic', 70.00, 'kg', '70 kg', 280.00, '104, Trincomalee Street, Matale', '0752348901', '~/Uploads/crops/7f5bb87e303c40d68884b6972d3a8612.jpg', NULL, NULL, 'Available', '2026-12-10 17:47:25'),
(6, 6, 'vilad mango', NULL, 'Organic', 30.00, 'kg', '30 kg', 200.00, '104, Trincomalee Street, Matale', '0752348901', '~/Uploads/crops/2e4c44b08e0a4f5dadb4ee189de85fb0.jpg', NULL, NULL, 'Available', '2026-12-10 17:51:40'),
(7, 5, 'carrot', NULL, 'Pesticide-free', 100.00, 'kg', '100 kg', 190.00, 'No. 12, Kaduruwela Town, Polonnaruwa', '0705671234', '~/Uploads/crops/040f9b8a382d46a2a84756eadbb3fa51.jpg', NULL, NULL, 'Available', '2026-12-10 17:57:19'),
(8, 7, 'eggplant', NULL, 'Organic', 100.00, 'kg', '100 kg', 350.00, 'No. 7, Wellawaya Road, Monaragala', '0789012345', '~/Uploads/crops/667e5e46d71b4c2ba8bd8912bd11ac71.jpg', NULL, NULL, 'Available', '2026-12-10 18:45:17'),
(9, 7, 'potato', NULL, 'None', 120.00, 'kg', '120 kg', 220.00, 'No. 7, Wellawaya Road, Monaragala', '0789012345', '~/Uploads/crops/6bb1418b86d844979b131e6010844893.jpg', NULL, NULL, 'Available', '2026-12-10 18:49:23'),
(10, 7, 'corn', NULL, 'Pesticide-free', 150.00, 'kg', '150 kg', 1200.00, 'No. 7, Wellawaya Road, Monaragala', '0789012345', '~/Uploads/crops/4489dab99ed14c6e8afe94a36b8626fd.jpg', NULL, NULL, 'Available', '2026-12-10 18:52:49'),
(11, 7, 'avocado', NULL, 'Organic', 50.00, 'kg', '50 kg', 380.00, 'No. 7, Wellawaya Road, Monaragala', '0789012345', '~/Uploads/crops/1480f1953a9046ad984b4051f6fc4ef3.jpg', NULL, NULL, 'Available', '2026-12-10 18:54:55'),
(12, 7, 'pumpkin', NULL, 'Pesticide-free', 200.00, 'kg', '200 kg', 90.00, 'No. 7, Wellawaya Road, Monaragala', '0789012345', '~/Uploads/crops/3beade0535b04b00b1dfccfe9fa4eb14.jpg', NULL, NULL, 'Available', '2026-12-10 19:05:14'),
(13, 10, 'beetroot', NULL, 'Pesticide-free', 80.00, 'kg', '80 kg', 450.00, 'No. 56, Bandarawela Road, Badulla', '0778904561', '~/Uploads/crops/ab009d25321143f08d72fba017ec05eb.jpg', NULL, NULL, 'Available', '2026-12-10 19:10:50'),
(14, 10, 'leek', NULL, 'None', 70.00, 'kg', '70 kg', 320.00, 'No. 56, Bandarawela Road, Badulla', '0778904561', '~/Uploads/crops/e5de46fbb805423a9edc94c1d9e4998c.jpg', NULL, NULL, 'Available', '2026-12-10 19:13:05'),
(15, 10, 'strawberry', NULL, 'Pesticide-free', 20.00, 'kg', '20 kg', 3500.00, 'No. 56, Bandarawela Road, Badulla', '0778904561', '~/Uploads/crops/89be70ef125448c89b2132ebfc6ba96a.jpg', NULL, NULL, 'Available', '2026-12-10 19:14:38'),
(16, 5, 'okra', NULL, 'Pesticide-free', 120.00, 'kg', '120 kg', 330.00, 'No. 12, Kaduruwela Town, Polonnaruwa', '0705671234', '~/Uploads/crops/dd318440908346d3bd694e76cb538389.jpg', NULL, NULL, 'Available', '2026-12-10 19:17:17'),
(17, 5, 'watermelon', NULL, 'Pesticide-free', 200.00, 'kg', '200 kg', 180.00, 'No. 12, Kaduruwela Town, Polonnaruwa', '0705671234', '~/Uploads/crops/4a3a327a4d4c415e976beb870c443e82.jpg', NULL, NULL, 'Available', '2026-12-10 19:18:51'),
(18, 5, 'mung bean', NULL, 'Pesticide-free', 100.00, 'kg', '100 kg', 950.00, 'No. 12, Kaduruwela Town, Polonnaruwa', '0705671234', '~/Uploads/crops/74832a4947ad4fa7a32608f0efb7402b.jpg', NULL, NULL, 'Available', '2026-12-10 19:20:29'),
(19, 4, 'White Radish', 'Vegetables', 'Pesticide-free', 190.00, 'kg', '190 kg', 140.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/ab48c4d72b0f446fbc25256f770969dc.jpg', NULL, NULL, 'Available', '2026-12-12 16:49:31'),
(20, 4, 'Green Beans', 'Vegetables', 'Pesticide-free', 110.00, 'kg', '110 kg', 360.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/8e9fbec20c664a11bef13b7ab25e2d5d.jpg', NULL, NULL, 'Available', '2026-12-12 16:51:18'),
(21, 4, 'Cowpea (Kawupi)', 'Grains', 'Organic', 140.00, 'kg', '140 kg', 640.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/2d44f2d8badf44d18e04f931b019bf7a.jpg', NULL, NULL, 'Available', '2026-12-12 16:55:42'),
(22, 4, 'Red Onions (Shallots)', 'Vegetables', 'Pesticide-free', 220.00, 'kg', '220 kg', 340.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/6e5a488cf1654e71bd1be16200ac5fff.jpg', NULL, NULL, 'Available', '2026-12-12 16:59:06'),
(23, 4, 'Green Chilies', 'Vegetables', 'Pesticide-free', 85.00, 'kg', '85 kg', 420.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/45410a5552cb447db83fd65dcbd9e79f.jpg', NULL, NULL, 'Available', '2026-12-12 17:01:55'),
(24, 4, 'Mangosteen', 'Vegetables', 'Organic', 90.00, 'kg', '90 kg', 780.00, '88, Badulla Road, Nuwara Eliya', '0763409812', '~/Uploads/crops/2267790231c64ce0a283707ff42f0886.jpg', NULL, NULL, 'Available', '2026-12-12 17:09:11');

-- --------------------------------------------------------

--
-- Table structure for table `crop_order`
--

DROP TABLE IF EXISTS `crop_order`;
CREATE TABLE IF NOT EXISTS `crop_order` (
  `CropOrderID` int NOT NULL AUTO_INCREMENT,
  `CropID` int NOT NULL,
  `BuyerUserID` int DEFAULT NULL,
  `BuyerName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `BuyerRole` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Buyer',
  `BuyerContact` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `BuyerEmail` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `OrderedQty` decimal(10,2) NOT NULL,
  `UnitPriceAtOrder` decimal(10,2) NOT NULL,
  `TotalAmount` decimal(12,2) NOT NULL DEFAULT '0.00',
  `DeliveryAddressLine1` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DeliveryAddressLine2` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DeliveryAddressLine3` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DeliveryDistrict` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `BuyerNote` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `OrderStatus` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `OrderDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`CropOrderID`),
  KEY `idx_croporder_crop` (`CropID`),
  KEY `idx_croporder_buyer` (`BuyerUserID`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `crop_order`
--

INSERT INTO `crop_order` (`CropOrderID`, `CropID`, `BuyerUserID`, `BuyerName`, `BuyerRole`, `BuyerContact`, `BuyerEmail`, `OrderedQty`, `UnitPriceAtOrder`, `TotalAmount`, `DeliveryAddressLine1`, `DeliveryAddressLine2`, `DeliveryAddressLine3`, `DeliveryDistrict`, `BuyerNote`, `OrderStatus`, `OrderDate`) VALUES
(1, 1, NULL, 'sunil fernando', 'Buyer', '0777250579', NULL, 10.00, 100.00, 1000.00, 'no.52 colombo road,kurunegala', NULL, NULL, NULL, 'fresh as possible', 'Accepted', '2026-12-09 15:43:59'),
(2, 14, NULL, 'punchi banda', 'Buyer', '0726767652', NULL, 10.00, 320.00, 3200.00, 'no.175 bandarawela road,badulla', NULL, NULL, NULL, 'i need them as fresh as possible', 'Pending', '2026-12-11 20:04:16');

-- --------------------------------------------------------

--
-- Table structure for table `farmer`
--

DROP TABLE IF EXISTS `farmer`;
CREATE TABLE IF NOT EXISTS `farmer` (
  `FarmerID` int NOT NULL AUTO_INCREMENT,
  `FirstName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `LastName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ContactNo` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Password` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProfilePic` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AccountStatus` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `AddressLine1` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `AddressLine2` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AddressLine3` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `District` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`FarmerID`),
  UNIQUE KEY `uq_farmer_contact` (`ContactNo`),
  UNIQUE KEY `uq_farmer_email` (`Email`),
  KEY `idx_farmer_district` (`District`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `farmer`
--

INSERT INTO `farmer` (`FarmerID`, `FirstName`, `LastName`, `ContactNo`, `Email`, `Password`, `ProfilePic`, `AccountStatus`, `AddressLine1`, `AddressLine2`, `AddressLine3`, `District`, `CreatedAt`) VALUES
(1, 'Kamal', 'Perera', '0771234567', 'kamal@example.com', 'AQAAAAIAAYagAAAAEHrmbBRhpAUQcD04tCShGRkU3ZR04GU7KDF8d+MxVJEwGfNrBSpGtcikVNWlLRKB5A==', NULL, 'Active', 'No 45, Lake Road, Kurunegala', NULL, NULL, 'Kurunegala', '2026-12-06 05:37:32'),
(2, 'Nimal', 'Perera', '0774512890', 'nimal.perera@gmail.com', 'AQAAAAIAAYagAAAAEKazQ5LUCCpmaIr1KdcR2xe22qYmbhlQP9iyZv8gJ4K8c7xDOGxoNwdemvQsjV1HNQ==', NULL, 'Active', 'No. 42, Kandy Road, Kurunegala', NULL, NULL, 'Kurunegala', '2026-12-10 14:25:29'),
(3, 'Sunethra', 'Bandara', '0718923451', 'sunethra.b@gmail.com', 'AQAAAAIAAYagAAAAEO9dbHAMcEzUfY9hJxW6bSnUBUgtV22PIpO6pemmjCWQ7343J6rlV+oR9g2bmwJDqQ==', NULL, 'Active', '15/B, Mihintale Road, Anuradhapura', NULL, NULL, 'Anuradhapura', '2026-12-10 14:28:44'),
(4, 'Ruwan', 'Jayasinghe', '0763409812', 'ruwan.jaya@gmail.com', 'AQAAAAIAAYagAAAAEDcNwsa0YBacNd4FD3B2k+/DUmMnfG4cLlUPqE7DnhkEEEcN5LE+8zEZydai+MLvUA==', NULL, 'Active', '88, Badulla Road, Nuwara Eliya', NULL, NULL, 'Nuwara Eliya', '2026-12-10 16:02:10'),
(5, 'Chaminda', 'Wickramasinghe', '0705671234', 'chaminda.w@gmail.com', 'AQAAAAIAAYagAAAAEFyAsNW3WHraSCgNXUyYL4WCaO/xfKfHCoDD7TGHhRtMpN3dPQAkia6Y96er74tI5Q==', NULL, 'Active', 'No. 12, Kaduruwela Town, Polonnaruwa', NULL, NULL, 'Polonnaruwa', '2026-12-10 16:14:36'),
(6, 'Kusuma', 'Rathnayake', '0752348901', 'kusuma.rathna@gmail.com', 'AQAAAAIAAYagAAAAEOxSYWeNR9ZqfKL8tqp0Ok7ZO/hceaWQdVNdKbch0vghox+FXhoiiEtCWS7c+KJUlQ==', NULL, 'Active', '104, Trincomalee Street, Matale', NULL, NULL, 'Matale', '2026-12-10 16:16:17'),
(7, 'Tharindu', 'Dissanayake', '0789012345', 'tharindu.dissa@gmail.com', 'AQAAAAIAAYagAAAAEELh/5BVvNnXlfoKDZ+uB9mX7BRyMjo8jQH2ZR7mSF3lyZp8Kld4SzYLOiULy7ftWg==', NULL, 'Active', 'No. 7, Wellawaya Road, Monaragala', NULL, NULL, 'Monaragala', '2026-12-10 16:18:43'),
(9, 'Malini', 'Senanayake', '0726789012', 'malini.sena@gmail.com', 'AQAAAAIAAYagAAAAENNCB68Ikg6FiWGfBJLBfIcCoXZ1a/pqyYcjzFJBF/SnkPjO7jcyfnsYrw7US2DHxA==', NULL, 'Active', '33, Tissa Road, Tissamaharama', NULL, NULL, 'Hambantota', '2026-12-10 16:51:47'),
(10, 'Pradeep', 'Karunaratne', '0778904561', 'pradeep.k@gmail.com', 'AQAAAAIAAYagAAAAELh1O6xBLWedqFfhwz0R/srDSiaYqX5BVUek71mt9wPZejsa5ptlQV4Pd1uJpE7yzg==', NULL, 'Active', 'No. 56, Bandarawela Road, Badulla', NULL, NULL, 'Badulla', '2026-12-10 16:53:48'),
(11, 'Sanduni', 'Ekanayake', '0714567892', 'sanduni.eka@gmail.com', 'AQAAAAIAAYagAAAAEHMTpUINXd6alLLGrIfiCt7edJfG7v8BKoh2wSe9Owa7VwkmKj/yCu48dFhvoXCpuA==', NULL, 'Pending', '210, Peradeniya Road, Kandy', NULL, NULL, 'Kandy', '2026-12-12 17:26:38'),
(12, 'Gamini', 'Herath', '0761239874', 'gamini.herath@gmail.com', 'AQAAAAIAAYagAAAAEOfwDC1e7PwjZ8aVZP6VCEJO0BVMRbk6jia1DCdpnOjrXP4MZTGizhGabG3OlFuXZA==', NULL, 'Pending', '210, Peradeniya Road, Kandy', NULL, NULL, 'Puttalam', '2026-12-12 17:29:19');

-- --------------------------------------------------------

--
-- Table structure for table `farmer_notification`
--

DROP TABLE IF EXISTS `farmer_notification`;
CREATE TABLE IF NOT EXISTS `farmer_notification` (
  `NotificationID` int NOT NULL AUTO_INCREMENT,
  `FarmerID` int NOT NULL,
  `Title` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Notification',
  `Message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Link` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceType` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceID` int DEFAULT NULL,
  `IsRead` tinyint(1) NOT NULL DEFAULT '0',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`NotificationID`),
  KEY `idx_farmer_notif_farmer` (`FarmerID`),
  KEY `idx_farmer_notif_read` (`IsRead`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `farmer_notification`
--

INSERT INTO `farmer_notification` (`NotificationID`, `FarmerID`, `Title`, `Message`, `Link`, `ReferenceType`, `ReferenceID`, `IsRead`, `CreatedAt`) VALUES
(1, 1, 'Request Approved', 'Your supply request REQ1 was approved by the officer.', '~/Farmer/SupplyRequest.aspx', 'SupplyRequest', 1, 1, '2026-12-09 14:52:53'),
(2, 1, 'New buyer order', 'New order from sunil fernando: 10 kg of tomato.', '~/Farmer/CropOrders.aspx', 'CropOrder', NULL, 1, '2026-12-09 15:43:59'),
(3, 5, 'Request Approved', 'Your supply request REQ2 was approved by the officer.', '~/Farmer/SupplyRequest.aspx', 'SupplyRequest', 2, 0, '2026-12-10 20:22:36'),
(4, 2, 'Request Approved', 'Your supply request REQ7 was approved by the officer.', '~/Farmer/SupplyRequest.aspx', 'SupplyRequest', 7, 1, '2026-12-11 19:55:53'),
(5, 2, 'Request Approved', 'Your supply request REQ4 was approved by the officer.', '~/Farmer/SupplyRequest.aspx', 'SupplyRequest', 4, 1, '2026-12-11 19:56:10'),
(6, 10, 'New buyer order', 'New order from punchi banda: 10 kg of leek.', '~/Farmer/CropOrders.aspx', 'CropOrder', NULL, 0, '2026-12-11 20:04:16'),
(7, 6, 'Request Approved', 'Your supply request REQ9 was approved by the officer.', '~/Farmer/SupplyRequest.aspx', 'SupplyRequest', 9, 0, '2026-12-12 18:07:06');

-- --------------------------------------------------------

--
-- Table structure for table `order_info`
--

DROP TABLE IF EXISTS `order_info`;
CREATE TABLE IF NOT EXISTS `order_info` (
  `OrderID` int NOT NULL AUTO_INCREMENT,
  `RequestID` int NOT NULL,
  `QuotationID` int NOT NULL,
  `SupplierID` int NOT NULL,
  `TotalAmount` decimal(12,2) NOT NULL,
  `OrderStatus` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Processing',
  `OrderDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`OrderID`),
  UNIQUE KEY `uq_order_request` (`RequestID`),
  UNIQUE KEY `uq_order_quotation` (`QuotationID`),
  KEY `idx_order_supplier` (`SupplierID`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `order_info`
--

INSERT INTO `order_info` (`OrderID`, `RequestID`, `QuotationID`, `SupplierID`, `TotalAmount`, `OrderStatus`, `OrderDate`) VALUES
(1, 1, 1, 1, 50000.00, 'Processing', '2026-12-09 15:48:37'),
(2, 4, 2, 5, 12500.00, 'Processing', '2026-12-12 17:50:41');

-- --------------------------------------------------------

--
-- Table structure for table `supplyrequest`
--

DROP TABLE IF EXISTS `supplyrequest`;
CREATE TABLE IF NOT EXISTS `supplyrequest` (
  `RequestID` int NOT NULL AUTO_INCREMENT,
  `FarmerID` int NOT NULL,
  `AssignedOfficerID` int DEFAULT NULL,
  `ItemCategory` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'General',
  `ItemName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `RequiredQty` decimal(10,2) NOT NULL,
  `Unit` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'kg',
  `ExpectedDate` date NOT NULL,
  `DeliveryAddressLine1` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `DeliveryAddressLine2` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DeliveryAddressLine3` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DeliveryDistrict` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Status` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending Verification',
  `ReviewNote` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`RequestID`),
  KEY `idx_supplyrequest_farmer` (`FarmerID`),
  KEY `idx_supplyrequest_officer` (`AssignedOfficerID`),
  KEY `idx_supplyrequest_district` (`DeliveryDistrict`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `supplyrequest`
--

INSERT INTO `supplyrequest` (`RequestID`, `FarmerID`, `AssignedOfficerID`, `ItemCategory`, `ItemName`, `RequiredQty`, `Unit`, `ExpectedDate`, `DeliveryAddressLine1`, `DeliveryAddressLine2`, `DeliveryAddressLine3`, `DeliveryDistrict`, `Status`, `ReviewNote`, `CreatedAt`) VALUES
(1, 1, 1, 'General', 'fertilizer', 50.00, 'kg', '2026-12-16', 'No 45, Lake Road, Kurunegala', NULL, NULL, 'Kurunegala', 'Order Confirmed', '', '2026-12-09 14:37:15'),
(2, 5, 5, 'General', 'Urea Fertilizer', 150.00, 'kg', '2026-12-18', 'No. 12, Kaduruwela Town, Polonnaruwa', NULL, NULL, 'Polonnaruwa', 'Approved', '', '2026-12-10 20:03:54'),
(3, 5, NULL, 'General', 'Bg 352 Certified Seed Paddy', 80.00, 'bags', '2026-12-20', 'No. 12, Kaduruwela Town, Polonnaruwa', NULL, NULL, 'Polonnaruwa', 'Pending Verification', NULL, '2026-12-10 20:04:31'),
(4, 2, 3, 'General', 'Organic Compost Fertilizer', 250.00, 'kg', '2026-12-22', 'No. 42, Kandy Road, Kurunegala', NULL, NULL, 'Kurunegala', 'Order Confirmed', '', '2026-12-10 20:06:40'),
(5, 3, NULL, 'General', 'Pre-emergent Paddy Weedicide', 10.00, 'litres', '2026-12-24', '15/B, Mihintale Road, Anuradhapura', NULL, NULL, 'Anuradhapura', 'Pending Verification', NULL, '2026-12-10 20:08:27'),
(6, 4, NULL, 'General', 'Hybrid Carrot Seeds (New Kuroda)', 5.00, 'kg', '2026-12-27', '88, Badulla Road, Nuwara Eliya', NULL, NULL, 'Nuwara Eliya', 'Pending Verification', NULL, '2026-12-10 20:09:46'),
(7, 2, 3, 'General', 'Calcium Ammonium Nitrate', 10.00, 'kg', '2026-12-20', 'No. 42, Kandy Road, Kurunegala', NULL, NULL, 'Kurunegala', 'Approved', '', '2026-12-11 19:54:57'),
(8, 6, NULL, 'General', 'Urea Fertilizer', 10.00, 'bags', '2026-12-15', '104, Trincomalee Street, Matale', NULL, NULL, 'Colombo', 'Pending Verification', NULL, '2026-12-12 15:40:51'),
(9, 6, 3, 'General', 'Urea Fertilizer 50kg', 10.00, 'bags', '2026-12-15', '104, Trincomalee Street, Matale', NULL, NULL, 'Kurunegala', 'Approved', '', '2026-12-12 15:41:38'),
(10, 2, NULL, 'General', 'Green Chili Seeds (MI-2 - 50g)', 10.00, 'bags', '2026-12-15', 'No. 42, Kandy Road, Kurunegala', NULL, NULL, 'Kandy', 'Pending Verification', NULL, '2026-12-12 17:52:41');

--
-- Constraints for dumped tables
--

--
-- Constraints for table `farmer_notification`
--
ALTER TABLE `farmer_notification`
  ADD CONSTRAINT `fk_farmer_notif_farmer` FOREIGN KEY (`FarmerID`) REFERENCES `farmer` (`FarmerID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
