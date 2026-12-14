# AgriConnect SOC - Database Layer

This directory contains the MySQL database schemas and demo data dumps for the **AgriConnect** Service-Oriented Computing (SOC) platform. To maintain loose coupling and data isolation across microservices, the persistence layer is separated into four independent databases.

## Database Files

| File Name | Database Name | Target Microservice | Description |
| :--- | :--- | :--- | :--- |
| `admin_db.sql` | `admin_db` | Admin Service | Stores administrator accounts, user approval statuses, system configurations, and audit logs. |
| `farmer_db.sql` | `farmer_db` | Farmer Service | Manages farmer profiles, crop records, supply requests, and farm location details. |
| `officer_db.sql` | `officer_db` | Officer Service | Handles agricultural officer profiles, regional assignments, advisories, and field inspection records. |
| `supplier_db.sql` | `supplier_db` | Supplier Service | Stores supplier profiles, product/nursery inventories, pricing, and quotation responses. |

## Prerequisites

* **WampServer** (with MySQL service running — green WampServer tray icon)
* **phpMyAdmin** (included with WampServer) or WampServer MySQL Console

## Setup & Import Instructions (WampServer)

### Option 1: Using phpMyAdmin (Recommended)
1. Start **WampServer** and wait until the system tray icon turns **green**.
2. Left-click the green WampServer tray icon and select **phpMyAdmin** (or open `http://localhost/phpmyadmin` in your browser).
3. Log in with your MySQL credentials (default username is `root` with an empty password).
4. Create the four empty databases:
   * Click **New** in the left sidebar, enter `admin_db`, and click **Create**.
   * Repeat this process to create `farmer_db`, `officer_db`, and `supplier_db`.
5. Import each `.sql` dump file:
   * Select `admin_db` from the left sidebar.
   * Click the **Import** tab at the top, click **Choose File**, select `admin_db.sql`, and click **Import** (or **Go**) at the bottom.
   * Repeat this step for `farmer_db.sql`, `officer_db.sql`, and `supplier_db.sql` inside their matching databases.

### Option 2: Using WampServer MySQL Console
1. Left-click the green WampServer tray icon and select **MySQL** > **MySQL console**.
2. Press **Enter** if your `root` user has no password (or enter your password).
3. Create the four databases and exit:
   ```sql
   CREATE DATABASE IF NOT EXISTS admin_db;
   CREATE DATABASE IF NOT EXISTS farmer_db;
   CREATE DATABASE IF NOT EXISTS officer_db;
   CREATE DATABASE IF NOT EXISTS supplier_db;
   EXIT;
