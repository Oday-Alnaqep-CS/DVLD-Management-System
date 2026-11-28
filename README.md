<div align="center">

# 🚘 DVLD Management System

### Driving & Vehicle License Department Management System

A comprehensive desktop application designed to manage driving license services, driver records, applications, and licensing operations through an organized and integrated system.

<br>

<a href="https://learn.microsoft.com/en-us/dotnet/csharp/" target="_blank">
  <img src="https://img.shields.io/badge/C%23-PROGRAMMING%20LANGUAGE-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"/>
</a>
<a href="https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472" target="_blank">
  <img src="https://img.shields.io/badge/.NET%20FRAMEWORK-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.7.2"/>
</a>
<a href="https://www.microsoft.com/en-us/sql-server" target="_blank">
  <img src="https://img.shields.io/badge/SQL%20SERVER-DATABASE-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server"/>
</a>

<br>

<a href="https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/n-tier" target="_blank">
  <img src="https://img.shields.io/badge/ARCHITECTURE-THREE--TIER-0288D1?style=for-the-badge" alt="Three-Tier Architecture"/>
</a>
<a href="https://www.microsoft.com/en-us/windows" target="_blank">
  <img src="https://img.shields.io/badge/PLATFORM-WINDOWS-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows"/>
</a>

<br><br>

<a href="https://github.com/Oday-Alnaqep-CS/DVLD-Management-System">
  <img src="https://img.shields.io/badge/VIEW-REPOSITORY-181717?style=for-the-badge&logo=github&logoColor=white" alt="View Repository"/>
</a>
<a href="https://gitdiagram.com/oday-alnaqep-cs/dvld-management-system">
  <img src="https://img.shields.io/badge/EXPLORE-ARCHITECTURE-8957E5?style=for-the-badge&logo=diagramsdotnet&logoColor=white" alt="Interactive Architecture"/>
</a>

<br>

---

## 📌 Project Overview

The **Driving & Vehicle License Department (DVLD) Management System** is a Windows desktop application developed to simulate the operations of a driving and vehicle licensing authority.

The system provides an integrated environment for managing people, drivers, users, license applications, driving tests, and different types of driving licenses.

It covers the main stages of the licensing process, starting from submitting an application and scheduling the required tests, through issuing licenses and managing their related services.

The application is built using **C#**, **.NET Framework 4.7.2**, and **SQL Server**, following Object-Oriented Programming principles and a Three-Tier Architecture to maintain separation of concerns, modularity, and maintainability.

---

## ✨ Key Features

### 📊 Dashboard
- Centralized dashboard for accessing the system's main modules.
- Organized navigation between application sections.
- Unified entry point for managing licensing operations.

### 👥 People & User Management
- Add, update, delete, and view people.
- Search and filter records.
- Manage system users and their associated personal records.
- Manage user account information and account status.
- Validate user input and prevent duplicate usernames.

### 🚗 Driver Management
- Manage driver records.
- View driver information and related license details.
- Track driver records within the system.

### 🪪 Local Driving License Management
- Manage local driving license applications.
- Support different license classes.
- Schedule and manage driving test appointments.
- Record test results.
- Manage local license issuance.
- Renew driving licenses.
- Replace lost or damaged licenses.

### 🌍 International Driving License Management
- Manage international driving license applications.
- Issue international driving licenses.
- View and manage international license records.
- Link international licenses to their corresponding driver records.

### 🧪 Tests & Application Management
- Manage test types.
- Schedule test appointments.
- Record and track test results.
- Manage application types and their associated fees.
- Manage application-related operations.

### 🔒 License Detention Management
- Manage detained licenses.
- Record license detention information.
- Handle license release operations.

### 🗄️ Database Management
- SQL Server database integration using ADO.NET.
- Automatic database initialization during application startup.
- Database creation when the database does not already exist.
- Execute the database initialization script automatically.
- Organized data access through a dedicated Data Access Layer.

---

## 🖥️ Application Screenshots

### 📊 Dashboard

<div align="center">
  <img src="DVLD%20Project/Screenshots/Dashboard.png" width="95%" alt="DVLD Dashboard"/>
  <br/>
  <em>Main Dashboard — Centralized access to the system modules.</em>
</div>

<br>

### 🪪 Local & International Driving Licenses

<div align="center">
  <table>
    <tr>
      <td align="center" width="50%">
        <img src="DVLD%20Project/Screenshots/LocalLicense.png" width="100%" alt="Local Driving License"/>
        <br/>
        <strong>Local Driving License</strong>
      </td>
      <td align="center" width="50%">
        <img src="DVLD%20Project/Screenshots/InternationalLicense.png" width="100%" alt="International Driving License"/>
        <br/>
        <strong>International Driving License</strong>
      </td>
    </tr>
  </table>
</div>

<br>

<details>
<summary><strong>📸 Explore More Application Screenshots</strong></summary>

<br>

### 👥 People Management

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManagePeople.png" width="90%" alt="People Management"/>
</div>

<br>

### 🔐 User Management

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManageUser.png" width="90%" alt="User Management"/>
</div>

<br>

### 🚗 Drivers Management

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManageDriver.png" width="90%" alt="Drivers Management"/>
</div>

<br>

### ⚙️ Application Types Management

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManageApplicationTypes.png" width="90%" alt="Application Types Management"/>
</div>

<br>

### 🪪 Local Driving License Applications

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManageLocalDrivinglicense.png" width="90%" alt="Local Driving License Applications"/>
</div>

<br>

### 🌍 International License Applications

<div align="center">
  <img src="DVLD%20Project/Screenshots/InternationalLicenseApplication.png" width="90%" alt="International License Applications"/>
</div>

<br>

### 🌐 International License Management

<div align="center">
  <img src="DVLD%20Project/Screenshots/ManageInternationalDrivinglicense.png" width="90%" alt="International License Management"/>
</div>

</details>

---

## 🏗️ System Architecture

The project follows a **Three-Tier Architecture**, separating the application into three independent layers. Each layer has a specific responsibility, improving maintainability, organization, and scalability.

<div align="center">

```mermaid
flowchart TD
    A["🖥️ Presentation Layer<br/>DVLD Project<br/>Windows Forms UI"]
    B["⚙️ Business Logic Layer<br/>DVLD_Buisness<br/>Business Rules & Validation"]
    C["🗄️ Data Access Layer<br/>DVLD_DataAccess<br/>ADO.NET & SQL Operations"]
    D[("SQL Server<br/>DVLD_DBM")]

    A <--> B
    B <--> C
    C <--> D

    style A fill:#1f6feb,color:#fff,stroke:#1158c7
    style B fill:#238636,color:#fff,stroke:#196c2e
    style C fill:#8957e5,color:#fff,stroke:#6e40c9
    style D fill:#d29922,color:#000,stroke:#9e6a03
```

</div>

### 1. Presentation Layer — `DVLD Project`
Responsible for the graphical user interface and user interaction.

- Windows Forms.
- Forms and User Controls.
- Displaying information and collecting user input.
- Communicating with the Business Logic Layer.

### 2. Business Logic Layer — `DVLD_Buisness`
Responsible for implementing application rules and processing business operations.

- Business entities and classes.
- Application and license operations.
- Data validation and business rules.
- Communication between the UI and Data Access Layer.

### 3. Data Access Layer — `DVLD_DataAccess`
Responsible for communicating with the SQL Server database.

- ADO.NET.
- SQL queries and stored data operations.
- Database connection management.
- Retrieving, inserting, updating, and deleting records.
- Database initialization.

---

## 🛠️ Technologies & Tools

| Technology | Purpose |
|:---|:---|
| **C#** | Main Programming Language |
| **.NET Framework 4.7.2** | Application Framework |
| **Windows Forms** | Desktop User Interface |
| **SQL Server** | Relational Database Management |
| **ADO.NET** | Database Connectivity |
| **T-SQL** | Database Queries & Operations |
| **OOP** | Object-Oriented Programming |
| **Three-Tier Architecture** | Application Architecture |
| **Visual Studio** | Development Environment |
| **Git & GitHub** | Version Control & Source Management |

---

## 🗄️ Database Design

The system uses **Microsoft SQL Server** as its relational database management system.

The database is designed to organize and maintain relationships between the main entities involved in the licensing process.

### Main Database Entities

- People
- Users
- Drivers
- Applications
- Application Types
- License Classes
- Local Driving License Applications
- Licenses
- International Licenses
- Test Types
- Test Appointments
- Tests
- Detained Licenses
- Countries

### Database ERD

<div align="center">
  <img src="DVLD%20Project/Screenshots/Sql-ERD.jpg" width="100%" alt="DVLD Database Entity Relationship Diagram"/>
  <br/>
  <em>Database Entity Relationship Diagram — DVLD_DBM.</em>
</div>

---

## 🧩 Interactive Architecture

Explore the project's codebase and its relationships through an interactive architecture diagram.

<div align="center">

### 🔍 Explore DVLD on GitDiagram

**[Open Interactive Project Architecture ↗](https://gitdiagram.com/oday-alnaqep-cs/dvld-management-system)**

Visualize the repository structure, explore source files, and understand the relationships between different project components.

</div>

---

## 📁 Project Structure

```text
DVLD-Management-System/
│
├── DVLD Project/
│   │
│   ├── Applications/
│   │   ├── Local Driving License/
│   │   ├── International License/
│   │   ├── Application Types/
│   │   ├── Renew License/
│   │   ├── Replace Lost Or Damage License/
│   │   └── Release Detain License/
│   │
│   ├── Drivers/
│   ├── People/
│   ├── User/
│   ├── Test/
│   │
│   ├── Screenshots/
│   │
│   ├── DataBaseSql/
│   │   └── DVLD-DataBaseSql.sql
│   │
│   └── Global Classes/
│
├── DVLD_Buisness/
│   └── Business Logic Classes
│
├── DVLD_DataAccess/
│   ├── DatabaseInitializer
│   └── Data Access Classes
│
├── DVLD Project.slnx
└── README.md
```

---

## 🚀 Getting Started

Follow these steps to run the project locally.

### Prerequisites

Make sure the following tools are installed:

- Windows Operating System.
- Visual Studio.
- .NET Framework 4.7.2.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS) — optional, for database inspection.

### Installation

**1. Clone the Repository**

```bash
git clone https://github.com/Oday-Alnaqep-CS/DVLD-Management-System.git
```

**2. Navigate to the Project Directory**

```bash
cd DVLD-Management-System
```

**3. Open the Solution**

Open the solution file:

```text
DVLD Project.slnx
```

using Visual Studio.

**4. Configure the Database Connection**

Configure the SQL Server connection settings according to your local SQL Server instance.

**5. Build the Solution**

Build the solution using Visual Studio.

**6. Run the Application**

Start the application. The database initialization process will check whether the required database exists and create it when necessary.

---

## ⚙️ Database Initialization

The application includes an automatic database initialization mechanism.

Instead of requiring manual database creation before the first run, the system checks for the database and initializes it using the included SQL script when it does not exist.

### Initialization Workflow

<div align="center">

```mermaid
flowchart TD
    A(["🚀 Application Startup"])
    B["Check Database Existence"]
    C{"Database Exists?"}
    D["Continue Application Startup"]
    E["Read Database SQL Script"]
    F["Execute SQL Script"]
    G["Create & Initialize Database"]
    H(["Application Ready"])

    A --> B
    B --> C
    C -->|Yes| D
    C -->|No| E
    E --> F
    F --> G
    G --> D
    D --> H

    style A fill:#1f6feb,color:#fff,stroke:#1158c7
    style C fill:#d29922,color:#000,stroke:#9e6a03
    style G fill:#238636,color:#fff,stroke:#196c2e
    style H fill:#238636,color:#fff,stroke:#196c2e
```

</div>

### Initialization Process

1. The application starts.
2. The database manager checks whether `DVLD_DBM` exists.
3. If the database exists, the application continues its startup process.
4. If the database does not exist, the SQL initialization script is loaded.
5. SQL batches are processed and executed.
6. The database and its initial structure are created.
7. The application continues normally.

**Database Script Location:**

```text
DVLD Project/DataBaseSql/DVLD-DataBaseSql.sql
```

---

## 🧠 Software Engineering Concepts

Throughout the development of this project, several software engineering concepts and programming practices were applied:

- **Object-Oriented Programming (OOP):** Encapsulation, abstraction, inheritance, and polymorphism.
- **Three-Tier Architecture:** Separation of presentation, business logic, and data access responsibilities.
- **Separation of Concerns:** Keeping each component focused on a specific responsibility.
- **Data Access Abstraction:** Isolating database operations from business logic.
- **Reusable Components:** Using reusable classes and User Controls.
- **Validation:** Applying validation rules to maintain data integrity.
- **Database Management:** Designing and managing relational database operations.
- **Clean Code:** Organizing code for readability and maintainability.

---

## 🔮 Future Improvements

Potential areas for future development include:

- Enhancing reporting and statistics.
- Expanding dashboard analytics.
- Improving application performance.
- Adding more advanced search and filtering capabilities.
- Enhancing system security and access control.
- Expanding automated testing and error handling.

---

## 👨‍💻 Author

<div align="center">

### ENG. ODAY AL-NAQEEB

**Computer Science Student | Software Developer**

Taiz University

<br>

[![GitHub](https://img.shields.io/badge/GitHub-Oday--Alnaqep--CS-181717?style=for-the-badge&logo=github)](https://github.com/Oday-Alnaqep-CS)

<br>

*Building practical software solutions through continuous learning, problem-solving, and software engineering.*

</div>

---

<div align="center">

### ⭐ If you find this project interesting, consider giving it a Star!

**Made with C# & .NET Framework**

</div>
