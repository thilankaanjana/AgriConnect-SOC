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
-- Database: `supplier_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `delivery`
--

DROP TABLE IF EXISTS `delivery`;
CREATE TABLE IF NOT EXISTS `delivery` (
  `DeliveryID` int NOT NULL AUTO_INCREMENT,
  `QuotationID` int NOT NULL,
  `OrderID` int NOT NULL,
  `DeliveryStatus` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Processing',
  `DispatchedDate` datetime DEFAULT NULL,
  `DeliveredDate` datetime DEFAULT NULL,
  `Remarks` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `UpdatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`DeliveryID`),
  UNIQUE KEY `uq_delivery_quotation` (`QuotationID`),
  UNIQUE KEY `uq_delivery_order` (`OrderID`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `delivery`
--

INSERT INTO `delivery` (`DeliveryID`, `QuotationID`, `OrderID`, `DeliveryStatus`, `DispatchedDate`, `DeliveredDate`, `Remarks`, `UpdatedAt`) VALUES
(1, 2, 2, 'Processing', NULL, NULL, NULL, '2026-12-12 23:20:41');

-- --------------------------------------------------------

--
-- Table structure for table `inventory`
--

DROP TABLE IF EXISTS `inventory`;
CREATE TABLE IF NOT EXISTS `inventory` (
  `ItemID` int NOT NULL AUTO_INCREMENT,
  `SupplierID` int NOT NULL,
  `ItemCategory` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'General',
  `ItemName` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ItemImage` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `QtyInStock` decimal(10,2) NOT NULL DEFAULT '0.00',
  `Unit` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'kg',
  `UnitPrice` decimal(10,2) NOT NULL,
  `ExpiryDate` date DEFAULT NULL,
  `UpdatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`ItemID`),
  KEY `idx_inventory_supplier` (`SupplierID`),
  KEY `idx_inventory_category` (`ItemCategory`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `inventory`
--

INSERT INTO `inventory` (`ItemID`, `SupplierID`, `ItemCategory`, `ItemName`, `ItemImage`, `QtyInStock`, `Unit`, `UnitPrice`, `ExpiryDate`, `UpdatedAt`) VALUES
(1, 9, 'General', 'Urea Fertilizer', NULL, 200.00, 'bags', 8500.00, NULL, '2026-12-11 01:43:53'),
(2, 9, 'General', 'TSP Phosphate Fertilizer', NULL, 350.00, 'kg', 240.00, NULL, '2026-12-11 01:44:21'),
(3, 9, 'General', 'MOP Potash Fertilizer', NULL, 300.00, 'kg', 220.00, NULL, '2026-12-11 01:45:02'),
(4, 4, 'General', 'Bg 352 Certified Seed Paddy', NULL, 500.00, 'kg', 190.00, NULL, '2026-12-11 01:46:51'),
(5, 4, 'General', 'Organic Compost Fertilizer', NULL, 1000.00, 'kg', 45.00, NULL, '2026-12-11 01:47:17'),
(6, 4, 'General', 'Hybrid Carrot Seeds (New Kuroda)', NULL, 40.00, 'kg', 4200.00, NULL, '2026-12-11 01:48:03'),
(7, 5, 'General', 'Urea Fertilizer 50kg', NULL, 150.00, 'bags', 8500.00, NULL, '2026-12-12 01:21:51'),
(8, 10, 'General', 'Neem Oil Organic Bio-Pesticide (1L)', NULL, 60.00, 'litres', 2200.00, NULL, '2026-12-12 21:33:13'),
(9, 10, 'General', 'Green Chili Seeds (MI-2 - 50g)', NULL, 60.00, 'bags', 620.00, NULL, '2026-12-12 21:51:34'),
(10, 10, 'General', 'Trichoderma Bio-Fungicide (500g)', NULL, 80.00, 'bags', 1150.00, NULL, '2026-12-12 21:52:32'),
(11, 10, 'General', 'Copper Oxychloride Fungicide (500g)', NULL, 55.00, 'bags', 1950.00, NULL, '2026-12-12 21:53:30');

-- --------------------------------------------------------

--
-- Table structure for table `inventory_stock_history`
--

DROP TABLE IF EXISTS `inventory_stock_history`;
CREATE TABLE IF NOT EXISTS `inventory_stock_history` (
  `HistoryID` int NOT NULL AUTO_INCREMENT,
  `ItemID` int NOT NULL,
  `OrderID` int DEFAULT NULL,
  `ChangeType` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Adjustment',
  `QuantityChange` decimal(10,2) NOT NULL,
  `PreviousQty` decimal(10,2) NOT NULL,
  `NewQty` decimal(10,2) NOT NULL,
  `Remarks` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ChangedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`HistoryID`),
  KEY `idx_stockhistory_item` (`ItemID`),
  KEY `idx_stockhistory_order` (`OrderID`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `inventory_stock_history`
--

INSERT INTO `inventory_stock_history` (`HistoryID`, `ItemID`, `OrderID`, `ChangeType`, `QuantityChange`, `PreviousQty`, `NewQty`, `Remarks`, `ChangedAt`) VALUES
(1, 1, NULL, 'Initial Stock', 200.00, 0.00, 200.00, 'Initial inventory item added', '2026-12-10 20:13:53'),
(2, 2, NULL, 'Initial Stock', 350.00, 0.00, 350.00, 'Initial inventory item added', '2026-12-10 20:14:21'),
(3, 3, NULL, 'Initial Stock', 300.00, 0.00, 300.00, 'Initial inventory item added', '2026-12-10 20:15:02'),
(4, 4, NULL, 'Initial Stock', 500.00, 0.00, 500.00, 'Initial inventory item added', '2026-12-10 20:16:52'),
(5, 5, NULL, 'Initial Stock', 1000.00, 0.00, 1000.00, 'Initial inventory item added', '2026-12-10 20:17:18'),
(6, 6, NULL, 'Initial Stock', 40.00, 0.00, 40.00, 'Initial inventory item added', '2026-12-10 20:18:04'),
(7, 7, NULL, 'Initial Stock', 150.00, 0.00, 150.00, 'Initial inventory item added', '2026-12-11 19:51:52'),
(8, 8, NULL, 'Initial Stock', 60.00, 0.00, 60.00, 'Initial inventory item added', '2026-12-12 16:03:13'),
(9, 9, NULL, 'Initial Stock', 60.00, 0.00, 60.00, 'Initial inventory item added', '2026-12-12 16:21:35'),
(10, 10, NULL, 'Initial Stock', 80.00, 0.00, 80.00, 'Initial inventory item added', '2026-12-12 16:22:33'),
(11, 11, NULL, 'Initial Stock', 55.00, 0.00, 55.00, 'Initial inventory item added', '2026-12-12 16:23:31');

-- --------------------------------------------------------

--
-- Table structure for table `quotation`
--

DROP TABLE IF EXISTS `quotation`;
CREATE TABLE IF NOT EXISTS `quotation` (
  `QuotationID` int NOT NULL AUTO_INCREMENT,
  `SupplierID` int NOT NULL,
  `ItemID` int DEFAULT NULL,
  `RequestID` int NOT NULL,
  `FarmerID` int DEFAULT NULL,
  `QuotedPrice` decimal(12,2) NOT NULL,
  `AvailableStock` decimal(10,2) NOT NULL DEFAULT '0.00',
  `DeliveryEstimate` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `EstimatedDeliveryDate` date DEFAULT NULL,
  `Status` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending Verification',
  `ReviewNote` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`QuotationID`),
  UNIQUE KEY `uq_quotation_supplier_request` (`SupplierID`,`RequestID`),
  KEY `idx_quotation_supplier` (`SupplierID`),
  KEY `idx_quotation_item` (`ItemID`),
  KEY `idx_quotation_request` (`RequestID`),
  KEY `idx_quotation_farmer` (`FarmerID`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `quotation`
--

INSERT INTO `quotation` (`QuotationID`, `SupplierID`, `ItemID`, `RequestID`, `FarmerID`, `QuotedPrice`, `AvailableStock`, `DeliveryEstimate`, `EstimatedDeliveryDate`, `Status`, `ReviewNote`, `CreatedAt`) VALUES
(1, 5, 7, 7, 2, 1800.00, 10.00, '7', NULL, 'Pending Verification', NULL, '2026-12-11 19:58:40'),
(2, 5, NULL, 4, 2, 12500.00, 250.00, '5', NULL, 'Order Confirmed', NULL, '2026-12-11 20:00:18'),
(3, 5, 7, 9, 6, 4000.00, 5.00, '7', NULL, 'Approved', NULL, '2026-12-12 18:11:12');

-- --------------------------------------------------------

--
-- Table structure for table `supplier`
--

DROP TABLE IF EXISTS `supplier`;
CREATE TABLE IF NOT EXISTS `supplier` (
  `SupplierID` int NOT NULL AUTO_INCREMENT,
  `CompanyName` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `FirstName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `LastName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ContactNo` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Password` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProfilePic` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AccountStatus` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `AddressLine1` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `AddressLine2` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AddressLine3` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `District` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`SupplierID`),
  UNIQUE KEY `uq_supplier_contact` (`ContactNo`),
  UNIQUE KEY `uq_supplier_email` (`Email`),
  KEY `idx_supplier_district` (`District`)
) ENGINE=InnoDB AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `supplier`
--

INSERT INTO `supplier` (`SupplierID`, `CompanyName`, `FirstName`, `LastName`, `ContactNo`, `Email`, `Password`, `ProfilePic`, `AccountStatus`, `AddressLine1`, `AddressLine2`, `AddressLine3`, `District`, `CreatedAt`) VALUES
(1, 'Green Agro Supplies', NULL, NULL, '0712345678', 'supplier@example.com', 'AQAAAAIAAYagAAAAEJAoWZ0YR6Jduu2EO9a+1tKtrjLyZ81hdfTmOtmlvEd2gh5FvOLSdpWI6o+Xs88Xog==', NULL, 'Active', 'No 88, Kandy Road, Kurunegala', NULL, NULL, 'Kurunegala', '2026-12-06 06:22:04'),
(4, 'Rajarata Traders', NULL, NULL, '0712345901', 'rajarata.traders@gmail.com', 'AQAAAAIAAYagAAAAEKngD2rcA9TxduqZe5L0TU9ZlwTPffww1GYT9bUJYJcV1SrGX0Gckuui0Y3/YhvuwA==', NULL, 'Active', '22, Maithripala Senanayake Mawatha, Anuradhapura', NULL, NULL, 'Anuradhapura', '2026-12-10 15:24:43'),
(5, 'Wayamba Farms', NULL, NULL, '0763456012', 'wayamba.farms@gmail.com', 'AQAAAAIAAYagAAAAEOWKKJjboxOb22zg6QEPiNlrn3CmErkCDZpH5FO9iLknEOj1cVFfOQN2xxH4pjkr/w==', NULL, 'Active', 'No. 78, Colombo Road, Kurunegala', NULL, NULL, 'Kurunegala', '2026-12-10 16:04:07'),
(8, 'Uva Harvest', NULL, NULL, '0704567123', 'uva.harvest@gmail.com', 'AQAAAAIAAYagAAAAEI8LPBKU6aTUsjwpBVfEmG2MVXIEmFnCKB87JsNk8QrjNqJ6ztoXnbHkq7BAkLoOrQ==', NULL, 'Active', '14/A, King Street, Badulla', NULL, NULL, 'Badulla', '2026-12-10 16:27:55'),
(9, 'Lanka Agro', NULL, NULL, '0771234890', 'lanka.agro@gmail.com', 'AQAAAAIAAYagAAAAELaRNMnvfRixbJ+Fi6AqONCXhzFPaWKyygosVBbgr0aopUocEElU1/haB/u9dHzwnQ==', NULL, 'Active', 'No. 145, D.S. Senanayake Mawatha, Colombo 08', NULL, NULL, 'Colombo', '2026-12-10 16:30:09'),
(10, 'Kandyan Greens', NULL, NULL, '0755678234', 'kandyan.greens@gmail.com', 'AQAAAAIAAYagAAAAEMwhyym4W9z5VbMrluVpfe3Y+Vq+uij8FTkWm1w9NVz9e3gn7qyR90x/EIZpqr7eMQ==', NULL, 'Active', '310, Katugastota Road, Kandy', NULL, NULL, 'Kandy', '2026-12-10 16:35:32'),
(11, 'Sabaragamuwa Seeds', NULL, NULL, '0786789345', 'sabaragamuwa.seeds@gmail.com', 'AQAAAAIAAYagAAAAEON7F8Ihq4Xcv5G8k6yuMoMsbamYmDHATXrGd1bD4Sk1GUwjzaibLFYLaY7SZNsK1Q==', NULL, 'Pending', 'No. 55, Main Street, Ratnapura', NULL, NULL, 'Ratnapura', '2026-12-12 17:35:50'),
(12, 'Ruhuna Crops', NULL, NULL, '0760123789', 'eastern.organics@gmail.com', 'AQAAAAIAAYagAAAAEM4XxLNDkk/0ZiIEHdOnJIHTU7hSQI7a9o3EYIrkueFiv/A09mjYQOcvYGk+xceWMw==', NULL, 'Pending', 'No. 27, D.S. Senanayake Street, Ampara', NULL, NULL, 'Ampara', '2026-12-12 17:37:10'),
(13, 'Dambulla Wholesale', NULL, NULL, '0778901567', 'dambulla.wholesale@gmail.com', 'AQAAAAIAAYagAAAAEOBSYrs1dcm5JBf1td1U8tgFpTP2M3j5L9uaXEhqz8DGd2PZ5ItVdNJfU40Ll3RbJQ==', NULL, 'Pending', 'No. 10, Kandy Road, Dambulla', NULL, NULL, 'Matale', '2026-12-12 17:39:24'),
(14, 'Ceylon Fertilizers', NULL, NULL, '0719012678', 'ceylon.fertilizers@gmail.com', 'AQAAAAIAAYagAAAAEEnyszuqi+uJIbZ1THlGKdQ9ClSS3vXre2ppSxMs5Dw3oynHdI6O2Um0ElGxuQoUEg==', NULL, 'Pending', '44, Lawson Street, Nuwara Eliya', NULL, NULL, 'Nuwara Eliya', '2026-12-12 17:40:33');

-- --------------------------------------------------------

--
-- Table structure for table `supplier_notification`
--

DROP TABLE IF EXISTS `supplier_notification`;
CREATE TABLE IF NOT EXISTS `supplier_notification` (
  `NotificationID` int NOT NULL AUTO_INCREMENT,
  `SupplierID` int NOT NULL,
  `Title` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Notification',
  `Message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Link` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceType` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ReferenceID` int DEFAULT NULL,
  `IsRead` tinyint(1) NOT NULL DEFAULT '0',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`NotificationID`),
  KEY `idx_supplier_notif_supplier` (`SupplierID`),
  KEY `idx_supplier_notif_read` (`IsRead`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `supplier_notification`
--

INSERT INTO `supplier_notification` (`NotificationID`, `SupplierID`, `Title`, `Message`, `Link`, `ReferenceType`, `ReferenceID`, `IsRead`, `CreatedAt`) VALUES
(1, 1, 'New supply request', 'REQ1 (fertilizer, 50 kg) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 1, '2026-12-09 14:52:53'),
(2, 1, 'Quotation Approved', 'Your quotation QUO1 was approved by the officer.', '~/Supplier/MyQuotations.aspx', 'Quotation', 1, 1, '2026-12-09 15:06:03'),
(3, 1, 'Order confirmed', 'A farmer confirmed your quotation QUO1. Please prepare the delivery.', '~/Supplier/Deliveries.aspx', 'Order', 1, 0, '2026-12-09 15:48:37'),
(4, 1, 'New supply request', 'REQ7 (Calcium Ammonium Nitrate, 10 kg) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 0, '2026-12-11 19:55:53'),
(5, 5, 'New supply request', 'REQ7 (Calcium Ammonium Nitrate, 10 kg) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 1, '2026-12-11 19:55:53'),
(6, 1, 'New supply request', 'REQ4 (Organic Compost Fertilizer, 250 kg) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 0, '2026-12-11 19:56:10'),
(7, 5, 'New supply request', 'REQ4 (Organic Compost Fertilizer, 250 kg) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 1, '2026-12-11 19:56:10'),
(8, 5, 'Quotation Approved', 'Your quotation QUO2 was approved by the officer.', '~/Supplier/MyQuotations.aspx', 'Quotation', 2, 1, '2026-12-12 15:25:32'),
(9, 5, 'Order confirmed', 'A farmer confirmed your quotation QUO2. Please prepare the delivery.', '~/Supplier/Deliveries.aspx', 'Order', 2, 1, '2026-12-12 17:50:41'),
(10, 1, 'New supply request', 'REQ9 (Urea Fertilizer 50kg, 10 bags) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 0, '2026-12-12 18:07:06'),
(11, 5, 'New supply request', 'REQ9 (Urea Fertilizer 50kg, 10 bags) in Kurunegala is approved. You can send a quotation.', '~/Supplier/SupplyRequests.aspx', 'SupplyRequest', NULL, 1, '2026-12-12 18:07:06'),
(12, 5, 'Quotation Approved', 'Your quotation QUO3 was approved by the officer.', '~/Supplier/MyQuotations.aspx', 'Quotation', 3, 1, '2026-12-12 18:13:45');

--
-- Constraints for dumped tables
--

--
-- Constraints for table `inventory_stock_history`
--
ALTER TABLE `inventory_stock_history`
  ADD CONSTRAINT `fk_stockhistory_item` FOREIGN KEY (`ItemID`) REFERENCES `inventory` (`ItemID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `supplier_notification`
--
ALTER TABLE `supplier_notification`
  ADD CONSTRAINT `fk_supplier_notif_supplier` FOREIGN KEY (`SupplierID`) REFERENCES `supplier` (`SupplierID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
