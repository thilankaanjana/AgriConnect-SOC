## API Development – AgriConnect

### Overview

The API layer of AgriConnect was developed using **ASP.NET Core Web API (.NET 10)**. Its main purpose is to allow the frontend application to communicate with the backend services through HTTP requests and responses.

My responsibility in this group project was API development, while other team members handled frontend development, business logic and database development.

### API Services

I worked on four main API services:

**1. FarmerService**
- APIs for farmer registration and login.
- Managing agricultural supply requests.
- Managing crop listings and crop orders.
- Viewing marketplace information and farmer details.

**2. SupplierService**
- APIs for supplier registration and login.
- Managing inventory and stock details.
- Managing quotations and deliveries.
- Accessing supplier information.

**3. OfficerService**
- APIs for agricultural officer authentication.
- Request and quotation verification.
- Managing agricultural recommendations and guidelines.
- Accessing officer-related information.

**4. AdminService**
- APIs for user management.
- Authentication and account management.
- Monitoring system activities.
- Accessing analytics and transaction information.

### Technologies Used

- **ASP.NET Core Web API (.NET 10)** – API development.
- **C#** – Programming language.
- **REST APIs** – Communication between the frontend and backend.
- **Swagger UI / OpenAPI** – API documentation and testing.
- **JWT Authentication** – Securing API access.
- **Role-Based Authorization** – Controlling access based on user roles.
- **DTOs** – Managing request and response data.

### API Methods

The API uses standard HTTP methods:

- **GET** – Get data.
- **POST** – Add new data.
- **PUT** – Change existing data.
- **PATCH** – Update specific information.
- **DELETE** – Remove data.

### API Testing

Swagger UI is available to view and test API endpoints. It allows developers to send HTTP requests, inspect responses and check status codes.

The APIs also use JWT-based authorization to restrict access to protected endpoints.

### API Service URLs

When running locally with the configured HTTPS profiles:

| Service | Swagger URL |
|---|---|
| FarmerService | https://localhost:7231/swagger |
| SupplierService | https://localhost:7232/swagger |
| OfficerService | https://localhost:7233/swagger |
| AdminService | https://localhost:7234/swagger |

### My Contribution

My main contribution was developing API controllers, endpoints, DTOs, authentication configuration and API documentation for the four services.

The API layer supports communication between the user interface and backend components. Business logic and database implementation were handled by other team members as part of the overall system development.
