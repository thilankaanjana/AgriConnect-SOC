# AgriConnect - Frontend (Web UI)

This folder contains the ASP.NET Web Forms user interface for the AgriConnect project (CSE5203 - Service Oriented Computing). The UI has no database of its own. It calls the four ASP.NET Core API services in the `Backend` folder.

## Technology

- **Framework** - ASP.NET Web Forms (.NET Framework 4.7.2)
- **IDE** - Visual Studio 2026 (IIS Express)
- **Communication** - HTTPS and JSON calls to the microservices with JWT authentication

## User Roles and Pages

- **Public Buyer** - Marketplace (`Default.aspx`), place crop orders without logging in.
- **Farmer** - Dashboard, crop listings (category and photo), supply requests, supplier stock, quotations, buyer orders.
- **Supplier** - Stock management, supply requests, quotations.
- **Agriculture Officer** - Farmer and crop monitoring, advisory.
- **Admin** - User management, notifications, system monitor (service health checks).

## Backend Services Used

- **FarmerService** - `https://localhost:7231` - database `farmer_db`
- **SupplierService** - `https://localhost:7232` - database `supplier_db`
- **OfficerService** - `https://localhost:7233` - database `officer_db`
- **AdminService** - `https://localhost:7234` - database `admin_db`

## How to Run

1. Start XAMPP (MySQL) and import the four SQL files from the `Database` folder.
2. Open `Backend/AgriConnect.API.slnx` in Visual Studio, set **Multiple startup projects** (all four services), and press **F5**. Keep this window open.
3. Open a **second** Visual Studio window with `Frontend/AgriConnect.Web.slnx`.
4. Restore NuGet packages and run **Build > Rebuild Solution**.
5. Run the UI. The Marketplace opens at `https://localhost:44332/`.

> **Note:** Run the API and the UI in two separate Visual Studio windows. If the API solution is closed, the UI login shows "Unable to connect to backend microservices".

## Configuration

In `Web.config` (`appSettings`), `Data:Mode` can be `Api` (use the microservices) or `Local` (demo data only).

## Crop Photos

Crop photos are resized to a maximum of 700 px and stored in the database (`croplisting.CropImage`, MEDIUMTEXT). Use JPG or PNG images. If your column is still VARCHAR, run `Database/alter_croplisting_image.sql` once.

## Team

- **UI development** - Sanduni
- **Backend services and databases** - Team members (see commit history)
