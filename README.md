# Library Management System using Entity Framework Core

A complete **Library Management System** developed using **ASP.NET Core Web API** and **Entity Framework Core (EF Core)**.
This project demonstrates both:

* Code First Approach
* Database First Approach

The application manages:

* Books
* Authors
* Genres

with proper database relationships and CRUD operations.

---

# Features

## Code First Approach

* Entity creation using C# classes
* Database generation using EF Core migrations
* CRUD operations using EF Core
* One-to-Many relationship
* Many-to-Many relationship

## Database First Approach

* Database and tables created manually in SQL Server
* Reverse engineering using Scaffold-DbContext
* Auto-generated models and DbContext
* CRUD operations using generated entities

## Additional Features

* SQL Server integration
* Eager loading using Include()
* Circular reference handling
* Entity relationships using navigation properties

---

# Project Structure

```text id="2m0u5w"
LibraryManagementSystem
│
├── LibraryCodeFirst
│   ├── Controllers
│   ├── Models
│   ├── Data
│   ├── Migrations
│   ├── Program.cs
│   └── appsettings.json
│
└── LibraryDatabaseFirst
    ├── Controllers
    ├── Models
    ├── Program.cs
    └── appsettings.json
```

---

# Database Relationships

## One-to-Many Relationship

* One Author can have multiple Books.

## Many-to-Many Relationship

* One Book can belong to multiple Genres.
* One Genre can contain multiple Books.

---

# Entity Models

## Author

* AuthorID
* Name
* Bio

## Book

* BookID
* Title
* AuthorID

## Genre

* GenreID
* GenreName

---

# Entity Framework Core Concepts Used

* DbContext
* DbSet
* Migrations
* Scaffold-DbContext
* Navigation Properties
* Fluent API
* Dependency Injection
* CRUD Operations
* SQL Server Provider

---

# Code First Workflow

1. Create Models
2. Configure DbContext
3. Configure Connection String
4. Create Migration
5. Update Database
6. Create Controllers

---

# Database First Workflow

1. Create Database manually in SQL Server
2. Create Tables using SQL Queries
3. Install EF Core Packages
4. Run Scaffold-DbContext command
5. Generate Models and DbContext
6. Create Controllers

---

# SQL Tables Used

* Authors
* Books
* Genres
* BookGenres

---

# Conclusion

This project successfully demonstrates the implementation of a Library Management System using Entity Framework Core with both Code First and Database First approaches. The project includes CRUD operations, database relationships, reverse engineering, migrations.
