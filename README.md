# 📑 ConferenceMSApp (Conference Management System)

A modern, secure, and robust **Conference Management System** built using ASP.NET Core MVC. This application follows enterprise-level design patterns and a strict 3-Layer Clean Architecture to achieve ultimate maintainability, decoupling, and structural flexibility. It features comprehensive role-based access flows, email notification systems, and real-time synchronization pipelines.

---

## 🚀 Key Features

- **Role-Based Access Control (RBAC):** Native integration with ASP.NET Core Identity managing user lifecycles, authentication cookies, and secure endpoints across custom internal tiers: `Admin`, `Teacher`, `Student`, and `Guest`.
- **Event & Invitation Lifecycle Tracking:** Full multi-tier CRUD actions enabling generation of events linked with transparent location tracking, nested relational object mapping, and specialized visual cards.
- **Automated SMTP Email Notifications:** Integrated background mail server configuration setup capable of broadcasting transaction responses, event updates, and alerts instantly across participant address listings.
- **SignalR Real-Time Chat Workspace:** Live internal workspace chat system driven by scalable `SignalR Hubs`, allowing synchronous message broadcasting across diverse browser clients natively without manual refresh overhead.
- **Architectural Data Separation:** Strict boundary control using specific Data Transfer Objects (DTOs) decoupling database entity domains from frontend workflows.

---

## 🛠️ Tech Stack & Dependencies

### Frameworks & Core Infrastructure
* **Backend Runtime:** .NET 8.0 (C#)
* **Architectural Blueprint:** ASP.NET Core MVC (Model-View-Controller)
* **Real-Time Layer:** Microsoft ASP.NET Core SignalR
* **Notification Layer:** SMTP Mail Server Integration (Google App Password Secured)

### Database & Relational Mapping
* **Database Engine:** Microsoft SQL Server
* **ORM Infrastructure:** Entity Framework Core (EF Core) 
* **Data Mapping Tool:** AutoMapper (Profile-based configuration)

### Security & UI Libraries
* **Identity Management:** ASP.NET Core Identity Framework
* **Frontend Components:** Bootstrap 5, Modern Soft UI Stylesheets, Google Inter Typography Fonts

---

## 📁 Multi-Layer Architectural Blueprint

The codebase strictly utilizes a decoupled layer distribution topology ensuring clear separation of concerns across infrastructure components:

```text
ConferenceMSApp/
├── ConferenceMSApp.DAL/          # Data Access Layer (Infrastructure Core)
│   ├── Data/                     # ConferenceDbContext.cs (EF Database Context)
│   ├── Entities/                 # Domain Entity Models (Event, Invitation, ChatMessage, Location)
│   └── Repository/               # Generic Abstraction & Implementation Blocks
│
├── ConferenceMSApp.BLL/          # Business Logic Layer (Application Core)
│   ├── DTOs/                     # Secure Data Transfer Objects (InvitationDto, LocationDto)
│   ├── Mapper/                   # AutoMapper Rules (CustomProfile.cs mappings)
│   └── Services/                 # Business Operations & Core Application Logic (EmailSender, Events)
│
└── ConferenceMSApp.UI/           # Presentation Layer (Web Client UI)
    ├── Controllers/              # Routing Components (InvitationController, ChatController)
    ├── Hubs/                     # Real-Time Routing Pipelines (ChatHub.cs)
    ├── Views/                    # Razor View Pages (Chat/Index, Invitation/Details)
    └── wwwroot/                  # Client-Side Assets (CSS, JavaScript, Media)
## ⚙️ Getting Started & Installation

SDK: .NET 8.0 SDK or newer installed on your machine.
Database: SQL Server Instance or LocalDB setup.
IDE: Visual Studio 2022 / JetBrains Rider / VS Code.

Step-by-Step Deployment Setup
1. Clone the repository down to your local machine:
https://github.com/seljanzeynalovacode/ConfranceManagmentSystem.git
2.  Configure your Database Connection String:
 ```code 
Open ConfranceeMSApp.UI/appsettings.json and insert your localized database target details:
"ConnectionStrings": {
  "ConfranceSQLServerConnString": "Server=YOUR_SERVER_NAME;Database=ConfranceDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
3. Apply Entity Framework Database Migrations:
Execute the infrastructure initialization commands within the project root directory via terminal to automatically spin up tables and constraints:
```code
dotnet ef database update --project ConfranceeMSApp.DAL --startup-project ConfranceeMSApp.UI
```
4. Restore Packages & Launch Application Server:
```code
dotnet restore
dotnet run --project ConfranceeMSApp.UI
```
For contributation, you can fork, make repostory star and clone this repository ✨
