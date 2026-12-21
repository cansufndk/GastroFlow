flowchart TD

    U["Admin / Waiter"]
    UI["Blazor Server UI"]

    subgraph Application["Application Layer"]
        CS["Category Service"]
        MS["Menu Service"]
        OS["Order Service"]
        RS["Report Service"]
        PS["Pricing Service"]
        DI["Data Integrity Service"]
    end

    subgraph Domain["Domain Layer"]
        M["Menu Items"]
        C["Categories"]
        O["Orders"]
        S["Discount Strategies"]
        I["Repository Interface"]
    end

    subgraph Persistence["Persistence Layer"]
        MR["Mapped Repository"]
        JR["JSON Repository"]
        DTO["Data Transfer Objects"]
    end

    subgraph Storage["Local Storage"]
        J["JSON Files"]
        B["Backup Files"]
    end

    subgraph Algorithms["Algorithms Module"]
        L["List"]
        BST["Binary Search Tree"]
        AVL["AVL Tree"]
        SORT["Merge Sort"]
        BENCH["Benchmark Service"]
    end

    U --> UI
    UI --> Application
    UI -.-> Algorithms
    Application --> Domain
    PS --> S
    Application --> I
    MR -.-> I
    JR -.-> I
    MR --> JR
    MR --> DTO
    JR --> J
    JR --> B
    BENCH --> L
    BENCH --> BST
    BENCH --> AVL
    L --> SORT
