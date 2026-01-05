# Quản Lý Tài Sản (QLTS) - Asset Management System

This is a VB.NET WinForms application for managing assets, designed with a clean architecture (Model, Repository, View).

## Project Structure

- **Model**: Contains the data entities (`User`, `Asset`, `Department`).
- **Repository**: Contains data access logic. Currently uses `MockRepository` for in-memory data.
- **View**: Contains the UI forms and controls.
  - `MainForm`: The main shell with sidebar navigation.
  - `UserProfileControl`: The user profile management view.
  - `AssetControl`: The asset management view.

## Features

- **Role-Based Access**: 
  - **Admin**: Full access to all modules.
  - **Client**: Limited access (Asset Management, Statistics).
- **Modules**:
  - User Profile (Edit info, change avatar)
  - Asset Management (List assets)
  - Department Management (Placeholder)
  - Statistics (Placeholder)
  - User Management (Admin only)

## How to Run

1. Open the project folder in Visual Studio or VS Code.
2. Ensure you have the .NET SDK installed (targeting .NET 6.0 Windows).
3. Run the project using `dotnet run` or by pressing F5 in Visual Studio.

## Notes

- The project uses a `MockRepository` to simulate a database. Changes are not persisted after the application closes.
- The UI is generated programmatically in the `.vb` files to keep it simple and file-based without complex designer dependencies for this demo.
