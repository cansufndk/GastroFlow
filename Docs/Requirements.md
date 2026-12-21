# GastroFlow – System Requirements

## Project Objective

Develop a restaurant ordering system that demonstrates
Object-Oriented Programming and Algorithms and Data
Structures concepts within a single application.

## User Types

### Admin

- Manage categories.
- Manage menu items.
- Update product prices and availability.
- View sales reports.
- View data status.

### Waiter

- Search menu items.
- Create orders.
- Add and remove products.
- Apply discounts.
- Manage order status.

## Functional Requirements

| ID   | Requirement                                |
| ---- | ------------------------------------------ |
| FR01 | Create, read, update and delete categories |
| FR02 | Create, read, update and delete menu items |
| FR03 | Search products by ID and name             |
| FR04 | Filter products by category                |
| FR05 | Sort products by price                     |
| FR06 | Create restaurant orders                   |
| FR07 | Add and remove order items                 |
| FR08 | Calculate order totals                     |
| FR09 | Apply percentage and category discounts    |
| FR10 | Manage order status                        |
| FR11 | Generate sales reports                     |
| FR12 | Save and load JSON data                    |
| FR13 | Create data backups                        |
| FR14 | Validate data integrity                    |
| FR15 | Compare data structure performance         |
| FR16 | Demonstrate AVL rotations                  |

## OOP Requirements

- Encapsulation
- Abstraction
- Inheritance
- Polymorphism
- Composition
- Interfaces
- Generic collections
- Strategy Pattern
- Repository Pattern
- Dependency injection
- Exception handling
- Automated testing

## Algorithms Requirements

- List-based storage
- Binary Search Tree
- AVL Tree
- LL, RR, LR and RL rotations
- Manual Merge Sort implementation
- Insert, search, update and delete operations
- Ordered record listing
- Generated test datasets
- Performance benchmarking
- Big-O complexity analysis

## Non-Functional Requirements

- Maintainable layered architecture
- Clear English user interface
- Meaningful validation messages
- Configurable local data storage
- Reproducible benchmark measurements
- Data integrity protection
- Cross-platform .NET compatibility

## Technical Constraints

- C# and .NET 10
- Blazor Server
- System.Text.Json
- Local JSON storage
- No external API dependency
- No database server requirement

## Project Scope

The system is designed for academic demonstration.

Production authentication, online payments, cloud
deployment and distributed database systems are
outside the current project scope.

## Implementation Status

Backend services, data structures, persistence and
benchmark functionality have been implemented.

User interface implementation and final integration
testing are pending.

Admin and Waiter represent planned user workflows,
not enforced security permissions.
