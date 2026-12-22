# GastroFlow – Use Case Diagram

## 1. Overview

This diagram represents the main interactions between
the users and the GastroFlow system.

## 2. Actors

- Admin / Restaurant Manager
- Waiter

## 3. Use Case Diagram

```mermaid
flowchart LR
    Admin["👤 Admin"]
    Waiter["👤 Waiter"]

    subgraph GastroFlow["GastroFlow System"]
        UC01([Manage Categories])
        UC02([Manage Menu Items])
        UC03([View Sales Reports])
        UC04([View Data Status])
        UC05([Use Engineering Lab])
        UC06([Run Benchmarks])
        UC07([Visualize AVL Rotations])
        UC08([Search Menu Items])
        UC09([Select Table])
        UC10([Create Order])
        UC11([Manage Order Items])
        UC12([Apply Discount])
        UC13([Calculate Order Total])
        UC14([Send to Preparation])
        UC15([Complete Order])
        UC16([Cancel Order])
    end

    Admin --- UC01
    Admin --- UC02
    Admin --- UC03
    Admin --- UC04
    Admin --- UC05

    UC05 -.-> UC06
    UC05 -.-> UC07

    Waiter --- UC08
    Waiter --- UC09
    Waiter --- UC10
    Waiter --- UC11
    Waiter --- UC12
    Waiter --- UC14
    Waiter --- UC15
    Waiter --- UC16

    UC11 -.-> UC13
    UC12 -.-> UC13
```

## 4. Use Case Descriptions

| ID   | Use Case                | Actor  |
| ---- | ----------------------- | ------ |
| UC01 | Manage categories       | Admin  |
| UC02 | Manage menu items       | Admin  |
| UC03 | View sales reports      | Admin  |
| UC04 | View data status        | Admin  |
| UC05 | Use Engineering Lab     | Admin  |
| UC06 | Run benchmarks          | Admin  |
| UC07 | Visualize AVL rotations | Admin  |
| UC08 | Search menu items       | Waiter |
| UC09 | Select table            | Waiter |
| UC10 | Create order            | Waiter |
| UC11 | Manage order items      | Waiter |
| UC12 | Apply discount          | Waiter |
| UC13 | Calculate order total   | System |
| UC14 | Send to preparation     | Waiter |
| UC15 | Complete order          | Waiter |
| UC16 | Cancel order            | Waiter |

## 5. Main Success Scenario

1. The Admin creates a category.
2. The Admin adds menu items.
3. The Waiter selects a table.
4. The Waiter creates an order.
5. The Waiter adds products.
6. The Waiter applies a discount if needed.
7. The system calculates the total.
8. The Waiter sends the order to preparation.
9. The Waiter completes the order.
10. The system saves the order.
11. The Admin views the sales report.

## 6. Alternative Scenarios

- Invalid product information is rejected.
- Unavailable products cannot be ordered.
- Invalid quantities are rejected.
- Invalid discounts are rejected.
- Empty orders cannot be sent to preparation.
- Completed orders cannot be modified.
- Cancelled orders do not contribute to revenue.

## 7. Scope Note

Admin and Waiter represent logical user types.

Authentication and role-based access control are
outside the current academic project scope.

---

GastroFlow – Academic Edition
Universum International College
2026/2027
