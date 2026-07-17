````markdown
# 🚗 DVLD – Driving License Management System

A complete desktop application built with **C# Windows Forms**, **.NET Framework**, **SQL Server**, and **ADO.NET** for managing the workflow of a Driving & Vehicle License Department (DVLD).

This project simulates a real-world driving license management system and demonstrates the practical application of Object-Oriented Programming, 3-Tier Architecture, SQL Server, authentication, and business rule implementation.

---

# 📌 Overview

DVLD is a comprehensive management system that automates the complete driving license process, from registering people and processing applications to issuing, renewing, replacing, detaining, and releasing licenses.

The project is designed using a **3-Tier Architecture**, separating the user interface, business logic, and data access layers to improve maintainability, scalability, and code organization.

---

# ✨ Features

## 👥 People Management
- Add new people
- Update existing records
- Delete people
- Search by National Number or Person ID
- View complete person information

## 👤 Users Management
- Create user accounts
- Edit user information
- Enable or disable users
- Manage user permissions
- Change passwords

## 🔐 Authentication
- Secure login system
- Permission-based authorization
- User account management

## 📄 License Applications
- New Local Driving License
- New International Driving License
- License Renewal
- Replacement for Lost License
- Replacement for Damaged License

## 🚘 Driving Licenses
- Issue first-time licenses
- Renew expired licenses
- Replace damaged or lost licenses
- Display license information
- View license history

## 🌍 International Licenses
- Issue international licenses
- Search international licenses
- View issued international licenses

## 🚔 Detain & Release
- Detain licenses
- Release detained licenses
- View detention history

## 📝 Test Management
- Vision Test
- Written Test
- Street Test
- Schedule test appointments
- Retake failed tests

## ⚙️ Administration
- Manage Application Types
- Manage Test Types
- Account Settings

## 📊 Reports & History
- License History
- Application History
- Driver Records
- Workflow Tracking

---

# 🏗 Architecture

The project follows the **3-Tier Architecture**.

```
Presentation Layer (Windows Forms)
            │
            ▼
Business Layer
            │
            ▼
Data Layer (ADO.NET)
            │
            ▼
SQL Server Database
```

This architecture separates responsibilities and makes the application easier to maintain, test, and extend.

---

# 🛠 Technologies Used

- C#
- Windows Forms
- .NET Framework
- SQL Server
- ADO.NET
- Object-Oriented Programming (OOP)
- Three-Tier Architecture
- SQL
- Visual Studio

---

# 🧩 OOP Concepts Applied

- Encapsulation
- Abstraction
- Inheritance
- Polymorphism
- Separation of Concerns
- Layered Architecture
- Business Rules Validation

---

# 📂 Project Structure

```
DVLD
│
└── Project
    │
    ├── Data Layer
    │   ├── Database Connection
    │   ├── SQL Queries
    │   ├── CRUD Operations
    │   └── Data Access Classes
    │
    ├── Business Layer
    │   ├── Business Logic
    │   ├── Validation
    │   ├── Licensing Rules
    │   └── Workflow Management
    │
    └── DVLD_Project
        ├── Forms
        ├── User Controls
        ├── Resources
        └── Pics
```

### Folder Description

**DVLD_Project**
- Windows Forms Presentation Layer.
- Contains all forms, controls, resources, and application UI.

**Business Layer**
- Implements the application's business logic, validations, and workflow rules.

**Data Layer**
- Handles SQL Server communication using ADO.NET.
- Performs CRUD operations and manages all database interactions.

---

# 🚀 Requirements

Before running the application, make sure you have the following installed:

- Visual Studio
- .NET Framework
- SQL Server
- SQL Server Management Studio (SSMS)

## Database

The SQL Server database backup is included in the **Database** folder.

To run the application:

1. Restore the database using **SQL Server Management Studio (SSMS)**.
2. Make sure the connection string in the **ContactsDataAccessLayer** class located in the **Data Layer** folder is configured for your SQL Server instance before running the application.

---

# 🎯 Learning Objectives

This project demonstrates practical implementation of:

- Object-Oriented Programming (OOP)
- Layered Architecture
- SQL Server Database Design
- ADO.NET
- Authentication & Authorization
- Business Logic Separation
- Desktop Application Development
- Real-world License Management Workflow

---

# 📖 Main Modules

- People
- Drivers
- Users
- Local Driving Licenses
- International Licenses
- Applications
- Test Appointments
- Vision Tests
- Written Tests
- Street Tests
- License Classes
- License Renewal
- Replacement Licenses
- Detained Licenses
- Application Types
- Test Types
- User Settings

---

# 📄 License

This project was developed for educational purposes to practice software engineering concepts, database programming, Object-Oriented Programming, and desktop application development using C# and SQL Server.
````
