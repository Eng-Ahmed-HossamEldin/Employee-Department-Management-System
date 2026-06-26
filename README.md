# Employee & Department Management System

This is a comprehensive ASP.NET Core MVC application designed to manage company employees and departments. The project is structured using an N-Tier Architecture, separating concerns into distinct layers for maintainability and scalability.

## 🏛 Architecture (N-Tier)
The solution (`Company.DAL.sln`) is divided into three main projects:
1.  **Company.DAL (Data Access Layer)**: Contains the Entity Framework Core data context (`DbContext`), entity models (like `Employee` and `Department`), and database migrations.
2.  **Company.BLL (Business Logic Layer)**: Contains the Repositories (`EmployeeRepository`, `DepartmentRepository`) and interfaces that abstract data operations from the presentation layer.
3.  **Company.PL (Presentation Layer)**: The ASP.NET Core MVC web application containing the Controllers, Views (Razor), and ViewModels.

## 🚀 Features
*   **Department Management**: Create, Read, Update, and Delete (CRUD) operations for departments.
*   **Employee Management**: Full CRUD operations for employees, including assigning employees to specific departments.
*   **Repository Pattern**: Uses interfaces to decouple business logic from the Data Access Layer.
*   **Entity Framework Core**: Code-First approach to manage the SQL database schema.

## 🛠 Technologies
*   **C# / .NET Core**
*   **ASP.NET Core MVC**
*   **Entity Framework Core**
*   **HTML/CSS/Bootstrap** (Views)
