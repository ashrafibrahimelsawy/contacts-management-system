# Contacts Management System

A contacts manager built in **C# / .NET Framework 4.7.2** with a classic **3-tier architecture** on top of **SQL Server**, using **ADO.NET** for data access. It ships with two front ends that share the same business and data layers: a **Windows Forms** desktop app and a **console** app.

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-WinForms-0078D4?style=flat)

## Features

- **Contacts:** add, view, update and delete contacts (name, email, phone, address, date of birth, country, image path)
- **Countries:** full CRUD for the countries lookup table, plus lookup by ID or name
- **WinForms UI:** contacts grid with a right-click menu to edit or delete, and an add/edit dialog with a country dropdown
- **Console UI:** menu-driven interface for every contacts and countries operation
- Parameterized SQL queries throughout (no string-concatenated SQL)

## Architecture

```
Presentation layer        WindowsFormsApp1 (WinForms)  |  Presntation layer (Console)
        │
Business layer            Buisnies layer for contacts  → ClsContact, ClsCountries
        │                 (Add/Update mode handling, validation, Save())
Data access layer         dataaccess                   → ClsContactDataAccess, CountriesDbAcess
        │                 (ADO.NET: SqlConnection, SqlCommand, SqlDataReader)
SQL Server                ContactsDB                   → Contacts, Countries
```

Each layer only talks to the one directly below it, so either UI can be swapped without touching data access code.

## Getting Started

**Requirements:** Visual Studio 2019/2022 with the *.NET desktop development* workload, and SQL Server (Express or Developer).

1. Clone the repo:
   ```bash
   git clone https://github.com/ashrafibrahimelsawy/contacts-management-system.git
   ```
2. Create the database by running [`Database/ContactsDB.sql`](Database/ContactsDB.sql) in SSMS. This creates the tables and some sample data.
3. If your SQL Server instance isn't the default one, update the connection string in [`dataaccess/DataAccessSettings.cs`](dataaccess/DataAccessSettings.cs) (for example `Server=.\SQLEXPRESS`).
4. Open `Contacts Solution (Console app).sln`, set **WindowsFormsApp1** (desktop) or **Presntation layer** (console) as the startup project, and press **F5**.

## Project Structure

```
├── Database/                          T-SQL script: schema + sample data
├── dataaccess/                        Data access layer (ADO.NET)
├── Contacts Solution (class library)/ Business layer
├── Contacts Solution (Console app)/   Console front end
└── WindowsFormsApp1/                  WinForms front end
```

## What I Practiced

- Separating an application into presentation, business and data access layers
- Writing ADO.NET code by hand: connections, commands, parameters, readers, `DataTable`
- Designing a relational schema with a foreign key in SQL Server
- Building data-bound Windows Forms UIs (`DataGridView`, dialogs, context menus)

## Author

**Ashraf Elsawy**: [LinkedIn](https://www.linkedin.com/in/ashraf--ibrahim) · [GitHub](https://github.com/ashrafibrahimelsawy)
