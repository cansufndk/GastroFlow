# GastroFlow

### Smart Restaurant Management & Data Structures System

**Universum International College**  
Software Engineering — Academic Year 2026/2027

![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Blazor](https://img.shields.io/badge/Frontend-Blazor-512BD4)
![Storage](https://img.shields.io/badge/Storage-JSON-orange)
![Testing](https://img.shields.io/badge/Testing-xUnit-green)
![Project](https://img.shields.io/badge/Project-Academic-blue)

---

## 1. Project Overview

GastroFlow is a restaurant management application developed
using C# and .NET 10.

The project combines object-oriented programming, restaurant
business operations, data structures, algorithms, performance
analysis and JSON-based data storage in a single application.

It was developed as a final academic project for two courses:

| Course                         | Professor            |
| ------------------------------ | -------------------- |
| Object Oriented Programming    | Besart Prebreza      |
| Algorithms and Data Structures | Dr. Rrezart Prebreza |

The application has two main parts:

- Restaurant Management System
- Engineering Lab

The Restaurant Management System demonstrates practical
object-oriented programming concepts.

The Engineering Lab demonstrates data structures, algorithms,
AVL tree rotations and performance comparisons.

---

## 2. Project Objectives

- Apply object-oriented programming principles.
- Implement a layered software architecture.
- Develop a functional restaurant ordering system.
- Implement reusable design patterns.
- Store and retrieve data using JSON files.
- Implement and compare different data structures.
- Analyze algorithm performance and time complexity.
- Verify application behavior using automated tests.

---

## 3. User Roles

The system identifies two main user roles.

### Admin / Restaurant Manager

- Manage menu categories.
- Create, update and delete menu items.
- Manage product prices and availability.
- View sales reports.
- Monitor restaurant performance.
- View data storage information.

### Waiter

- Browse and search menu items.
- Select a restaurant table.
- Create customer orders.
- Update product quantities.
- Apply discounts.
- Send orders to preparation.
- Complete or cancel orders.

These roles represent different user types in the system.

Authentication and role-based access control are outside
the scope of the current academic version.

---

## 4. Main Features

### Restaurant Management

- Dashboard
- Category management
- Menu item management
- Search and filtering
- Order management
- Table selection
- Quantity management
- Percentage discounts
- Category-based discounts
- Order history
- Sales analytics
- Revenue calculation
- JSON data persistence

### Engineering Lab

- List-based record storage
- Binary Search Tree (BST)
- AVL Tree
- AVL rotation visualization
- Merge Sort
- Data generation
- Performance benchmarking
- Data structure comparison

---

## 5. Technologies

| Technology          | Purpose                           |
| ------------------- | --------------------------------- |
| C#                  | Main programming language         |
| .NET 10             | Application framework             |
| ASP.NET Core Blazor | Web user interface                |
| HTML and CSS        | Interface design                  |
| System.Text.Json    | Serialization and deserialization |
| xUnit               | Automated testing                 |
| Stopwatch           | Performance measurement           |
| Git                 | Version control                   |
| JSON                | Local data storage                |

The application does not require an SQL database,
external API or cloud service.

---

## 6. Project Architecture

GastroFlow uses a layered architecture to separate business
logic, user interface, algorithms and data persistence.

| Project                     | Responsibility                      |
| --------------------------- | ----------------------------------- |
| GastroFlow.Domain           | Domain models and business rules    |
| GastroFlow.Application      | Application services and operations |
| GastroFlow.Persistence      | JSON storage and repositories       |
| GastroFlow.Web              | Blazor user interface               |
| GastroFlow.Algorithms       | Data structures and algorithms      |
| GastroFlow.BenchmarkRunner  | Performance benchmarking            |
| GastroFlow.OOP.Tests        | OOP and persistence tests           |
| GastroFlow.Algorithms.Tests | Algorithm correctness tests         |

### Architecture Flow

```mermaid
flowchart TD
    UI[Blazor Web UI] --> APP[Application Services]
    APP --> DOMAIN[Domain Models]
    APP --> CONTRACTS[Repository Contracts]
    PERSISTENCE[Persistence Layer] --> CONTRACTS
    PERSISTENCE --> JSON[JSON Files]
    UI --> ALGO[Algorithms Module]
    BENCHMARK[Benchmark Runner] --> ALGO
```

The user interface delegates business operations to
application services.

Business rules are implemented in the domain and
application layers, while file operations are handled
by the persistence layer.

---

## 7. Object-Oriented Programming

### Encapsulation

Domain classes protect their internal state through
controlled properties, constructors and methods.

Invalid operations are rejected using validation
and business rules.

### Inheritance

The application uses a common `MenuItem` base class.

Concrete menu item types include:

- Food
- Drink
- Dessert

### Abstraction

Abstract classes and interfaces define common behavior
and responsibilities.

### Polymorphism

Different discount strategies implement a shared
`IDiscountStrategy` contract.

The application can execute different discount behaviors
without changing the main order calculation logic.

### Composition

An `Order` contains a collection of `OrderItem` objects.

This represents a meaningful has-a relationship
between domain entities.

---

## 8. Design Patterns

### Strategy Pattern

The Strategy Pattern is used for discount calculations.

Available strategies include:

- NoDiscount
- PercentageDiscount
- CategoryDiscount

Each strategy provides a different pricing behavior
through a common interface.

### Repository Pattern

The Repository Pattern separates data access from
business logic.

Main components include:

- IRepository
- JsonRepository
- MappedRepository

This allows the storage implementation to be changed
without rewriting the core business logic.

### Dependency Injection

Dependency injection connects application services
with repository implementations and reduces coupling
between components.

---

## 9. Restaurant Business Workflow

The restaurant ordering process follows these states:

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Preparing
    Preparing --> Completed
    Pending --> Cancelled
    Preparing --> Cancelled
    Completed --> [*]
    Cancelled --> [*]
```

### Main Business Rules

- Every record must have a unique identifier.
- Product prices must be valid.
- Product quantities must be positive.
- A valid table must be selected before creating an order.
- Unavailable products cannot be added to an order.
- Discounts cannot exceed the order subtotal.
- Completed and cancelled orders cannot be modified.
- Only completed orders contribute to revenue.

### Mandatory Restaurant Feature

The assigned OOP project scenario is Variant 6:
Restaurant Ordering System.

The mandatory additional feature is calculating
order totals using menu-item categories and discounts.

GastroFlow implements this feature through
polymorphic discount strategies.

---

## 10. JSON Data Persistence

GastroFlow uses local JSON files instead of a database.

The main data files are:

```text
Data/
├── categories.json
├── menu.json
└── orders.json
```

The persistence layer supports:

- Serialization and deserialization
- Automatic data saving
- Loading saved records
- Unique identifier validation
- Relationship validation
- Missing file handling
- Malformed JSON handling
- Temporary files
- Backup files

The default data directory is configured in
`GastroFlow.Web/appsettings.json`.

Saved records remain available after restarting
the application.

### Backup and Recovery

Existing files are backed up before replacement.

If a data file becomes corrupted:

1. Stop the application.
2. Back up the complete data directory.
3. Inspect the JSON and backup files.
4. Restore a known valid and consistent set of records.
5. Restart the application.
6. Verify the restored records and relationships.

Automatic multi-file recovery is not implemented.

---

## 11. Algorithms and Data Structures

The Engineering Lab provides an interactive environment
for comparing different data structures.

Fictional menu records are represented using `MenuRecord`.

The structures use a common `IRecordStore` contract.

### List

A list-based implementation is used as the baseline
for performance comparison.

### Binary Search Tree

The Binary Search Tree organizes records according
to their identifiers.

Supported operations include insertion, searching,
updating, deletion and ordered traversal.

### AVL Tree

The AVL Tree is a self-balancing binary search tree.

The implementation demonstrates four rotation cases:

- LL — Left Left
- RR — Right Right
- LR — Left Right
- RL — Right Left

The Engineering Lab provides visual demonstrations
of AVL insertion and balancing.

### Merge Sort

Merge Sort is implemented manually using the
divide-and-conquer approach.

It divides records into smaller groups, sorts them
and merges them into an ordered result.

---

## 12. Time Complexity

| Operation                        | List | BST Average | BST Worst | AVL      |
| -------------------------------- | ---- | ----------- | --------- | -------- |
| Search by ID                     | O(n) | O(log n)    | O(n)      | O(log n) |
| Insert with unique ID validation | O(n) | O(log n)    | O(n)      | O(log n) |
| Update by ID                     | O(n) | O(log n)    | O(n)      | O(log n) |
| Ordered tree traversal           | N/A  | O(n)        | O(n)      | O(n)     |

### Merge Sort Complexity

| Case            | Complexity |
| --------------- | ---------- |
| Best Case       | O(n log n) |
| Average Case    | O(n log n) |
| Worst Case      | O(n log n) |
| Auxiliary Space | O(n)       |

AVL trees maintain logarithmic height through balancing.

An ordinary BST may become unbalanced depending
on the insertion order.

The Engineering Lab is an educational comparison.
The restaurant JSON repository does not use AVL
trees as its internal storage mechanism.

---

## 13. Performance Benchmarking

The benchmark compares:

- List
- Binary Search Tree
- AVL Tree

### Benchmark Configuration

| Parameter        | Value          |
| ---------------- | -------------- |
| Dataset 1        | 1,000 records  |
| Dataset 2        | 5,000 records  |
| Dataset 3        | 10,000 records |
| Searches per run | 1,000          |
| Repetitions      | 5              |
| Random seed      | 42             |
| Measurement tool | Stopwatch      |
| Measurement unit | Milliseconds   |

The benchmark uses deterministic generated inputs,
warm-up runs and repeated measurements.

Results are exported to:

- BenchmarkResults.csv
- BenchmarkEnvironment.txt

Performance results may vary depending on hardware,
runtime, input order and system activity.

### Run the Benchmark

```bash
dotnet run --project GastroFlow.BenchmarkRunner/GastroFlow.BenchmarkRunner.csproj -c Release -- Docs/Evidence/Algorithms
```

This command generates new benchmark results.
Existing evidence should be archived before running
the benchmark again.

---

## 14. Automated Testing

GastroFlow contains two automated test projects:

- GastroFlow.OOP.Tests
- GastroFlow.Algorithms.Tests

The test suites cover:

- Domain models
- Business rules
- Input validation
- Discount calculations
- Application services
- JSON persistence
- Record insertion and searching
- Record updates and deletion
- Duplicate identifiers
- AVL rotations
- Tree balancing
- Merge Sort
- Benchmark behavior

### Previous Test Results

| Result      | Count |
| ----------- | ----: |
| Total tests |   113 |
| Passed      |   113 |
| Failed      |     0 |

These results represent a previous successful local test run.
The submitted version should be tested again before delivery.

### Run All Tests

```bash
dotnet test GastroFlow.sln
```

### Run OOP Tests

```bash
dotnet test GastroFlow.OOP.Tests/GastroFlow.OOP.Tests.csproj
```

### Run Algorithms Tests

```bash
dotnet test GastroFlow.Algorithms.Tests/GastroFlow.Algorithms.Tests.csproj
```

### Generate Test Evidence

```bash
dotnet test GastroFlow.sln --logger "trx" --results-directory "$PWD/TestResults"
```

---

## 15. Installation and Setup

### Prerequisites

- .NET 10 SDK
- Visual Studio Code or Visual Studio
- Git
- A modern web browser

### Check the .NET Version

```bash
dotnet --version
```

### Restore Dependencies

```bash
dotnet restore GastroFlow.sln
```

### Build the Solution

```bash
dotnet build GastroFlow.sln
```

### Run the Application

```bash
dotnet run --project GastroFlow.Web/GastroFlow.Web.csproj --launch-profile http
```

Open the local address displayed in the terminal.

The configured HTTP address is:

```text
http://localhost:5118
```

To stop the application, press `Ctrl + C`.

### Run with an Isolated Data Directory

For macOS and Linux:

```bash
GastroFlow__DataDirectory="$PWD/DemoData" dotnet run --project GastroFlow.Web/GastroFlow.Web.csproj --launch-profile http
```

This allows demonstrations and testing without modifying
the normal application data.

---

## 16. Project Structure

```text
GastroFlow/
├── GastroFlow.Domain/
├── GastroFlow.Application/
├── GastroFlow.Persistence/
├── GastroFlow.Algorithms/
├── GastroFlow.BenchmarkRunner/
├── GastroFlow.Web/
├── GastroFlow.OOP.Tests/
├── GastroFlow.Algorithms.Tests/
├── Data/
├── Docs/
├── GastroFlow.sln
└── README.md
```

---

## 17. Documentation

- [Project Requirements](Docs/Requirements.md)
- [Business Rules](Docs/BusinessRules.md)
- [Test Strategy](Docs/TestStrategy.md)
- [System Architecture](Docs/UML/Architecture.md)
- [OOP Class Diagram](Docs/UML/OOP-ClassDiagram.md)
- [Algorithms Class Diagram](Docs/UML/Algorithms-ClassDiagram.md)
- [Performance Analysis](Docs/Evidence/Algorithms/AlgorithmsPerformanceAnalysis.md)

---

## 18. Academic Demonstration

### Object Oriented Programming

The demonstration focuses on:

- Domain models
- Encapsulation
- Inheritance
- Abstraction
- Polymorphism
- Composition
- Design patterns
- Restaurant business operations
- Discount calculations
- JSON persistence
- Automated testing

### Algorithms and Data Structures

The demonstration focuses on:

- List implementation
- Binary Search Tree
- AVL Tree
- Tree rotations
- Merge Sort
- Algorithm correctness
- Performance benchmarking
- Time complexity analysis

---

## 19. Limitations and Future Improvements

GastroFlow is an academic prototype designed to
demonstrate software engineering concepts.

Possible future improvements include:

- User authentication
- Role-based access control
- Kitchen Display System
- Advanced table management
- Additional kitchen order dispatch
- Payment integration
- Database integration
- Real-time notifications
- Inventory management
- Multi-user transaction support

These features are outside the scope of the current
academic version and are not implemented.

---

## 20. Academic Integrity and AI Usage

AI-assisted explanations, debugging and documentation
support must be declared in the final project report.

All submitted components must be understood and verified
by the student.

The project uses fictional data and does not require
real customer information or personal records.

Detailed AI usage, individual contributions and
verification evidence are documented separately
in the academic reports.

---

## 21. Developer

**Cansu Findik**

Software Engineering Student  
Universum International College

Academic Year: 2026/2027

---

<p align="center">
  <strong>GastroFlow</strong><br>
  Where Object-Oriented Programming Meets Algorithms.
</p>
