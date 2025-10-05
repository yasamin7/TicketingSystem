A clean and extensible **ASP.NET Core Web API** built with:
- **Clean Architecture**
- **CQRS (MediatR)**
- **Entity Framework Core (SQLite)**
- **JWT Authentication**
- **Role-based Access Control (Admin & Employee)**
- ## Prerequisites

Before running the project, make sure you have installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [SQLite](https://www.sqlite.org/download.html)
- Visual Studio 2022 or VS Code

- ###  Clone the Repository

```bash
git clone https://github.com/yasamin7/TicketManagementApi.git
cd TicketManagementApi

###  Set Up Database
dotnet ef database update --project src/TicketingSystem.Infrastructure --startup-project src/TicketingSystem.Api

###  Run the Application

dotnet run --project src/TicketingSystem.Api

For using Employee and Admin User Call Service Post /register in Auth Controller
Payload Example:
{
  "email": "y.delavari@yahoo.com",
  "fullName": "Yasamin Delavari",
  "password": "employee123",
  "role": "Employee"
}


