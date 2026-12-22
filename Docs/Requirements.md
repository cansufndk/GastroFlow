# GastroFlow – System Requirements

## 1. Project Information

- Project Name: GastroFlow
- Institution: Universum International College
- Program: Software Engineering
- Academic Year: 2026/2027
- Project Type: Academic Final Project

### Courses

- Object-Oriented Programming
- Algorithms and Data Structures

The project combines the requirements of both courses
within a single application with professor approval.

---

## 2. Project Objective

Develop a restaurant ordering system that demonstrates
Object-Oriented Programming and Algorithms and Data
Structures concepts within a single application.

The system consists of two main modules:

- Restaurant Management System
- Engineering Lab

The Restaurant Management System demonstrates practical
business operations and object-oriented programming.

The Engineering Lab demonstrates data structures,
sorting algorithms, AVL rotations and performance analysis.

---

## 3. User Types

### 3.1 Admin / Restaurant Manager

- Manage categories.
- Manage menu items.
- Update product prices and availability.
- View sales reports.
- Monitor restaurant performance.
- View data storage status.
- Access the Engineering Lab.

### 3.2 Waiter

- Browse and search menu items.
- Filter products by category.
- Select restaurant tables.
- Create customer orders.
- Add and remove products.
- Update product quantities.
- Apply discounts.
- Manage order status.
- Complete or cancel orders.

### User Scenario

The restaurant manager creates menu categories and products.

The waiter selects a table, creates an order, adds products
and applies an appropriate discount.

The order is sent to preparation and completed when
the service is finished.

The manager can view completed orders and sales reports.

Admin and Waiter represent different user workflows,
not enforced security permissions.

---

## 4. Functional Requirements

| ID   | Requirement                                 |
| ---- | ------------------------------------------- |
| FR01 | Create, read, update and delete categories  |
| FR02 | Create, read, update and delete menu items  |
| FR03 | Search products by ID and name              |
| FR04 | Filter products by category                 |
| FR05 | Sort products by price                      |
| FR06 | Create restaurant orders                    |
| FR07 | Add, remove and update order items          |
| FR08 | Calculate order subtotals and totals        |
| FR09 | Apply percentage and category discounts     |
| FR10 | Manage order status                         |
| FR11 | Generate sales reports                      |
| FR12 | Save and load JSON data                     |
| FR13 | Create data backups                         |
| FR14 | Validate data integrity                     |
| FR15 | Compare data structure performance          |
| FR16 | Demonstrate AVL rotations                   |
| FR17 | Search and filter restaurant orders         |
| FR18 | Select a restaurant table                   |
| FR19 | Generate algorithm test datasets            |
| FR20 | Execute and compare performance benchmarks  |
| FR21 | Display ordered algorithm records           |
| FR22 | Demonstrate manually implemented Merge Sort |

---

## 5. Business Requirements

| ID   | Business Rule                                  |
| ---- | ---------------------------------------------- |
| BR01 | Every entity must have a unique identifier     |
| BR02 | Product prices must be valid                   |
| BR03 | Order quantities must be positive              |
| BR04 | Menu items must belong to valid categories     |
| BR05 | Unavailable products cannot be added to orders |
| BR06 | A valid table is required to create an order   |
| BR07 | An empty order cannot be sent to preparation   |
| BR08 | Discounts cannot exceed the order subtotal     |
| BR09 | Completed orders cannot be modified            |
| BR10 | Cancelled orders cannot be modified            |
| BR11 | Only completed orders contribute to revenue    |
| BR12 | Invalid operations must not change saved data  |

Additional business rules are documented in
BusinessRules.md.

---

## 6. Object-Oriented Programming Requirements

| ID    | Requirement                         |
| ----- | ----------------------------------- |
| OOP01 | Encapsulation                       |
| OOP02 | Abstraction                         |
| OOP03 | Inheritance                         |
| OOP04 | Polymorphism                        |
| OOP05 | Composition                         |
| OOP06 | Interfaces                          |
| OOP07 | Abstract classes                    |
| OOP08 | Generic collections                 |
| OOP09 | Strategy Pattern                    |
| OOP10 | Repository Pattern                  |
| OOP11 | Dependency injection                |
| OOP12 | Exception handling                  |
| OOP13 | Constructor and property validation |
| OOP14 | Layered architecture                |
| OOP15 | UML class diagrams                  |
| OOP16 | Automated unit testing              |
| OOP17 | JSON persistence testing            |
| OOP18 | Separation of responsibilities      |

### Mandatory Scenario Feature

Assigned Variant 6: Restaurant Ordering System.

The application must calculate order totals using
menu-item categories and discounts.

Different discount strategies must demonstrate
polymorphic business behavior.

The application must support valid discount operations
and reject invalid discount operations.

---

## 7. Algorithms and Data Structures Requirements

| ID    | Requirement                           |
| ----- | ------------------------------------- |
| ALG01 | List-based record storage             |
| ALG02 | Node-based Binary Search Tree         |
| ALG03 | Self-balancing AVL Tree               |
| ALG04 | LL rotation                           |
| ALG05 | RR rotation                           |
| ALG06 | LR rotation                           |
| ALG07 | RL rotation                           |
| ALG08 | Manual Merge Sort implementation      |
| ALG09 | Record insertion                      |
| ALG10 | Record searching                      |
| ALG11 | Record updating                       |
| ALG12 | Record deletion                       |
| ALG13 | Ordered record listing                |
| ALG14 | Duplicate identifier validation       |
| ALG15 | Missing record handling               |
| ALG16 | Generated test datasets               |
| ALG17 | Performance benchmarking              |
| ALG18 | Big-O complexity analysis             |
| ALG19 | Algorithm pseudocode                  |
| ALG20 | AVL rotation visualization            |
| ALG21 | Automated algorithm correctness tests |

### Data Model

The Engineering Lab uses fictional menu records
represented by MenuRecord.

The restaurant scenario provides a practical context
for demonstrating record-based data structures.

### Performance Requirements

- Use at least three increasing dataset sizes.
- Use reproducible generated input data.
- Compare List, BST and AVL implementations.
- Use equivalent workloads for each data structure.
- Repeat benchmark measurements.
- Measure insertion and searching performance.
- Record the execution environment.
- Export benchmark results.
- Compare theoretical and measured performance.
- Explain performance limitations.

---

## 8. Data Persistence Requirements

| ID   | Requirement                                   |
| ---- | --------------------------------------------- |
| DP01 | Use System.Text.Json                          |
| DP02 | Store data in local JSON files                |
| DP03 | Support a configurable data directory         |
| DP04 | Load existing records at application startup  |
| DP05 | Save successful data modifications            |
| DP06 | Preserve record identifiers                   |
| DP07 | Preserve relationships between records        |
| DP08 | Preserve concrete menu item types             |
| DP09 | Reject duplicate identifiers                  |
| DP10 | Reject invalid record relationships           |
| DP11 | Handle missing data files                     |
| DP12 | Handle malformed JSON files                   |
| DP13 | Handle inaccessible storage locations         |
| DP14 | Protect existing valid data during saving     |
| DP15 | Support backup and recovery procedures        |
| DP16 | Separate persistence from domain and UI logic |

Corrupted data must not be silently replaced
with empty data.

Recovery procedures must protect existing valid records.

---

## 9. Non-Functional Requirements

| ID    | Requirement                          |
| ----- | ------------------------------------ |
| NFR01 | Maintainable layered architecture    |
| NFR02 | Clear English user interface         |
| NFR03 | Meaningful validation messages       |
| NFR04 | Configurable local data storage      |
| NFR05 | Reproducible benchmark measurements  |
| NFR06 | Data integrity protection            |
| NFR07 | Cross-platform .NET compatibility    |
| NFR08 | Separation of responsibilities       |
| NFR09 | Consistent naming conventions        |
| NFR10 | Reusable application components      |
| NFR11 | Readable source code                 |
| NFR12 | Documented installation instructions |
| NFR13 | Fictional demonstration data         |
| NFR14 | Testable business logic              |

---

## 10. Testing Requirements

### OOP Testing

- At least 10 automated tests.
- Domain model validation.
- Business rule validation.
- Successful and unsuccessful operations.
- Discount calculation tests.
- Polymorphic behavior tests.
- Application service tests.

### Persistence Testing

- At least three isolated persistence tests.
- JSON save and load round-trip.
- Missing file handling.
- Malformed JSON handling.
- Unavailable storage location handling.
- Data integrity validation.

### Algorithms Testing

- At least 10 named automated tests.
- Empty data structures.
- Duplicate identifiers.
- Missing identifiers.
- Record insertion and searching.
- Record updating and deletion.
- Sorted input.
- Reverse-sorted input.
- LL rotation.
- RR rotation.
- LR rotation.
- RL rotation.
- Sorting correctness.

### Integration Testing

- Category management through the user interface.
- Menu item management through the user interface.
- Restaurant order lifecycle.
- Discount calculation.
- Sales report calculation.
- Data persistence after application restart.
- Engineering Lab operations.
- Benchmark execution.

Test results must be verified against the final
submitted version.

---

## 11. Technical Constraints

- C# programming language.
- .NET 10 SDK.
- ASP.NET Core Blazor.
- System.Text.Json.
- Local JSON storage.
- xUnit automated testing.
- No external API dependency.
- No database server requirement.
- No mandatory internet connection for core operations.
- Fictional academic demonstration data.

---

## 12. Project Scope

### In Scope

- Restaurant dashboard.
- Category management.
- Menu item management.
- Table selection.
- Order management.
- Discount calculations.
- Sales reports.
- JSON persistence.
- Backup and data integrity protection.
- Engineering Lab.
- Data structure comparison.
- AVL rotation visualization.
- Performance benchmarking.
- Automated testing.

### Out of Scope

- Production authentication.
- Role-based access control.
- Kitchen Display System.
- Advanced table management.
- Additional kitchen order dispatch.
- Online payments.
- Inventory management.
- Cloud deployment.
- Distributed database systems.
- Production-level multi-user transaction management.

These features may be considered in a future
commercial version of GastroFlow.

---

## 13. Academic Deliverables

### Shared Project Deliverables

- Complete source code.
- Git repository.
- README documentation.
- System requirements.
- Business rules.
- UML diagrams.
- Automated test projects.
- Sample JSON data.
- Test evidence.

### Object-Oriented Programming Deliverables

- OOP project report.
- UML class diagram.
- Business workflow explanation.
- Design pattern explanation.
- Persistence and recovery documentation.
- AI usage declaration.
- Contribution log.
- Presentation.
- Live demonstration.

### Algorithms and Data Structures Deliverables

- Algorithms project report.
- Data structure explanations.
- Algorithm pseudocode.
- AVL rotation diagrams.
- Big-O complexity analysis.
- Benchmark results.
- Benchmark environment information.
- Automated test evidence.
- AI usage declaration.
- Presentation.
- Live demonstration.

---

## 14. Implementation Status

The restaurant management user interface, backend
services, domain models, data structures, persistence
layer and benchmark functionality are implemented.

The application includes two integrated modules:

- Restaurant Management System
- Engineering Lab

A previous automated test execution produced
113 successful tests and zero failed tests.

Final academic documentation, requirement verification,
updated test evidence and demonstration preparation
are in progress.

Admin and Waiter represent user workflows,
not enforced security permissions.

---

## 15. Acceptance Criteria

The project is ready for academic submission when:

- Both course requirement sets are verified.
- Required business operations work correctly.
- Invalid operations are rejected safely.
- JSON data survives application restart.
- Required automated tests pass.
- AVL rotations are demonstrated correctly.
- Benchmark results are reproducible.
- Documentation matches the source code.
- Both academic reports are completed.
- Both presentations are completed.
- Live demonstrations are prepared.
- AI usage is accurately declared.

---

## 16. Related Documentation

- README.md
- BusinessRules.md
- TestStrategy.md
- UML diagrams
- BenchmarkResults.csv
- BenchmarkEnvironment.txt
- AlgorithmsPerformanceAnalysis.md

---

**GastroFlow – Academic Edition**

Universum International College
Academic Year 2026/2027
